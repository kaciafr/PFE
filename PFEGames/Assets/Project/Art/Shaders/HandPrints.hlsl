#ifndef HANDPRINTS_INCLUDED
#define HANDPRINTS_INCLUDED

// ---------- Utilitaires ----------
float HP_Hash(float2 p)
{
    p = frac(p * float2(123.34, 456.21));
    p += dot(p, p + 45.32);
    return frac(p.x * p.y);
}

// Aléatoire stable par carreau, avec un "sel" pour décorréler chaque valeur (étapes 4 et 6)
float HP_Rand(float2 id, float salt, float minV, float maxV)
{
    return lerp(minV, maxV, HP_Hash(id + salt));
}

// ---------- Coeur : étapes 2 à 7 (une seule projection UV) ----------
float HP_Layer(UnityTexture2D Tex, UnitySamplerState SS, float2 UV,
               float Density, float Coverage, float MinScale, float MaxScale,
               float MaxOffset, float Threshold, float Seed)
{
    // Étape 2 : grille
    float2 p  = UV * Density;
    float2 f  = frac(p);
    // Étape 4 : ID du carreau (le Seed décale l'ID pour varier les résultats)
    float2 id = floor(p) + Seed * 31.17;

    // Étape 5 : carreaux sans main (Step : Coverage >= hasard -> 1)
    float keep = step(HP_Hash(id), Coverage);

    // Étape 6 : décalage, rotation, échelle
    float2 offset = float2(HP_Rand(id, 3.7,  -MaxOffset, MaxOffset),
                           HP_Rand(id, 9.3,  -MaxOffset, MaxOffset));
    float angle   = HP_Rand(id, 7.1, 0.0, 6.2831853);
    float scale   = HP_Rand(id, 11.3, MinScale, MaxScale);

    float2 q = f - 0.5;          // centre à (0,0)
    q -= offset;
    float s, c;
    sincos(angle, s, c);
    q = float2(c * q.x - s * q.y, s * q.x + c * q.y);
    q /= max(scale, 0.0001);     // diviser = main plus petite
    q += 0.5;                    // centre à (0,5 ; 0,5)

    // Étape 7 : ne pas dépasser du carreau
    float inside = step(0.0, q.x) * step(q.x, 1.0) * step(0.0, q.y) * step(q.y, 1.0);

    // Étape 3 : masque noir et blanc (LOD 0 pour éviter les traits aux bords des carreaux)
    float r = SAMPLE_TEXTURE2D_LOD(Tex.tex, SS.samplerstate, saturate(q), 0).r;
    float hand = step(r, Threshold);

    return hand * keep * inside;
}

// ---------- Node 1 : sur UV (Quad / Plane) ----------
void HandPrints_float(UnityTexture2D Tex, UnitySamplerState SS, float2 UV,
                      float Density, float Coverage, float MinScale, float MaxScale,
                      float MaxOffset, float Threshold, float Seed,
                      out float Mask)
{
    Mask = HP_Layer(Tex, SS, UV, Density, Coverage, MinScale, MaxScale,
                    MaxOffset, Threshold, Seed);
}

// ---------- Node 2 : triplanar sans melange (une seule projection par pixel) ----------
// Sharp est conserve pour ne pas changer les entrees du node, mais il n'est plus utilise.
void HandPrintsTriplanar_float(UnityTexture2D Tex, UnitySamplerState SS,
                               float3 Position, float3 Normal, float Sharp,
                               float Density, float Coverage, float MinScale, float MaxScale,
                               float MaxOffset, float Threshold, float Seed,
                               out float Mask)
{
    float3 n = abs(Normal);
    float2 uv;
    float seed;

    if (n.x >= n.y && n.x >= n.z)      { uv = Position.zy; seed = Seed + 1.0; }
    else if (n.y >= n.z)               { uv = Position.xz; seed = Seed + 2.0; }
    else                               { uv = Position.xy; seed = Seed + 3.0; }

    Mask = HP_Layer(Tex, SS, uv, Density, Coverage, MinScale, MaxScale,
                    MaxOffset, Threshold, seed);
}

#endif
