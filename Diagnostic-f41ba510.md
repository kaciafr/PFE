# Diagnostic Unity du commit f41ba510

Comparaison avec a59520c8 sur Saverio. Les 16 scripts du changement sont couverts, y compris les deux suppressions. Les dépendances et les références Unity citées ont été consultées pour suivre les comportements. Revue statique, sans exécution dans Unity ni mesure CPU. Les chemins des scripts partent de PFEGames/Assets/Project/Scripts/Core.

## 1. Rétablir la patrouille et sécuriser le premier KO

**HumainBrain.cs, lignes 13 à 25.** La nouvelle surcharge de Start enregistre le garde et court-circuite BrainPnj.Start. La machine existe grâce à Awake, mais Current reste nul jusqu’à une éventuelle réaction. Enlever cette surcharge laisse Unity appeler le Start hérité. Déplacer l'inscription du garde vers OnEnable et sa désinscription vers OnDisable, en conservant les appels à la base pour la vision, l'audition et les alertes. Remplacer aussi OnDestroy si la désinscription est déplacée. Un garde désactivé restera sinon dans PnjRegistry.All.

Le champ findProblem n'est jamais affecté, même si Garde.prefab possède ProblemAttraction. La condition de Think est donc toujours fausse pour cette branche. Exemple de remplacement des méthodes de cycle de vie dans HumainBrain, en conservant le champ findProblem et sans redéfinir Start.

```csharp
protected override void Awake()
{
    base.Awake();
    findProblem = GetAptitude<ProblemAttraction>();
}

protected override void OnEnable()
{
    base.OnEnable();
    PnjRegistry.Register(this);
}

protected override void OnDisable()
{
    PnjRegistry.Unregister(this);
    base.OnDisable();
}
```

**BrainPnj.cs et PatrolState.cs.** Dans ce commit, Start lance déjà une seule fois CreateDefaultState et Update appelle la machine avant le test du loot. Conserver cet ordre. Avant de lancer la patrouille, valider Data, Move, l'agent et chaque point. Garde.prefab contient quatre entrées nulles et aucune Data (lignes 2532 à 2541). Le garde de ProtoSceneLD.unity vers la ligne 272988 reçoit bien sa Data et quatre points dans la scène. Une nouvelle instance brute du prefab risque une exception dès le démarrage. Assigner la Data par défaut sur le prefab, fournir le trajet depuis la scène et prévoir une attente explicite si aucun trajet n'est disponible. Une liste de quatre valeurs nulles passe le test Count == 0.

PatrolState recrée currentStep à zéro à chaque retour. Décider si le garde doit reprendre son trajet. Si oui, conserver l'index sur l'instance du PNJ et le revalider si le trajet change. Tester aussi un point inaccessible et prévoir un délai avant de le sauter ou de signaler le trajet invalide.

**LootPnj.cs supprimé et BrainPnj.cs, lignes 95 à 98.** Le cerveau commun tente maintenant un Instantiate au premier KO pour tout PNJ. Les deux références sont vides sur le prefab. Sur l'instance de ProtoSceneLD, lignes 272980 à 272986, les deux champs désignent le même objet de scène (773611279). Le code clone cet objet puis active l'original. Si l'original était inactif, sa copie peut rester inactive. Choisir entre déposer un objet existant et instancier un prefab distinct. Valider les références avant de marquer le loot comme distribué. Garder looted par garde si le but est un seul butin par vie. Définir sa remise à zéro lors d'une vraie réapparition.

## 2. Fiabiliser les décisions et les déplacements

| Fichier | Comportement observé | Modification proposée |
|---|---|---|
| Data/PnjData.cs | Les réglages de portée et d'humidité sont partagés. Une valeur négative reste possible. | Ajouter Min(0f), documenter mètres et unités par seconde. Préserver les valeurs sérialisées si les champs changent de nom. |
| PnjAptitude/ResolveProblem.cs supprimé | La suppression a transféré deux erreurs de calcul vers BrainPnj. | Garder les réglages dans PnjData et les calculs dans une fonction testable. Comparer sqrMagnitude à range * range. Pour 5 m, le seuil actuel vaut environ 2,24 m. |
| PnjStates/ResolveState.cs | AddHumidity reçoit la quantité entière à chaque Update. Absorbe.Run divise par la résistance et borne le résultat sans corriger le temps. | Appliquer humidityPerSecond * deltaTime une seule fois. À 60 images/s, 25 unités par appel représentent 1 500 unités/s avant résistance et plafonnement. |
| PnjStates/ResolveState.cs | Le test extérieur exige une arrivée à stoppingDistance + 0,5 avant de tester la portée. Avec le garde à 0, une portée de 5 m ne déclenche donc pas l'action à 5 m sur un chemin direct. | Séparer les conditions par phase. Attendre la fin du calcul du chemin pour saisir la source. Pour agir sur le feu, tester la portée réelle et, si nécessaire, la visibilité. Utiliser Move.Stop et Move.MoveTo. NavMeshMove.Update réécrit déjà agent.speed. |
| PnjStates/SearchState.cs, ligne 64 | Le délai vaut le nombre de points augmenté de 1. Avec les valeurs par défaut, le garde attend 4 s au lieu de 1,5 s. | Utiliser Data.SearchWaitPerPoint ici et dans FindAResolveState. Vérifier séparément si le point supplémentaire est voulu. |
| PnjStates/ChaseState.cs, lignes 33 à 53 | La poursuite redemande une destination à chaque image visible. En cas de perte, la sortie dépend du seuil fixe de 0,2 m. | Envoyer la première destination immédiatement, puis limiter les mises à jour. Distinguer trajet en calcul, complet, partiel et invalide. Prévoir une recherche à la dernière position accessible si le garde reste bloqué. |

**À traiter avant d'activer la résolution.** ProblemAttraction accepte Burn et Broke, mais FindAResolveState et ResolveState abandonnent si IsOnFire est faux. Limiter la sélection à Burn jusqu'à la prise en charge de Broke ou transmettre le type jusqu'à la résolution. Sans source disponible, FindAResolveState boucle sur ses points et conserve le verrou global Communication. Prévoir une expiration, un délai avant nouvelle tentative et une libération sur interruption ou désactivation. Au retour, abandonner ou reprendre l'action après avoir repris le verrou.

## 3. Rendre l'alerte et le son cohérents

| Fichier | Diagnostic et action |
|---|---|
| FeedBack/AlertManager.cs | La priorité poursuite puis recherche puis calme fonctionne pour plusieurs gardes. Seuls Chase, Search et Patrol déclarent leur entrée. Un garde passant de Chase à KO peut encore compter comme poursuivant. Déduire l'alerte de chaque transition validée, en une opération par garde. Décider explicitement du cas Throw. À la réactivation, republier l'état courant si conservé. Retirer l'import NUnit.Framework inutilisé. |
| FeedBack/AlertSoundFeedback.cs | L'abonnement est symétrique. Protéger l'appel quand SoundManager est absent ou détruit, car une exception dans le callback synchrone peut interrompre EnterState. Si le son est ponctuel, éviter de le rejouer à chaque réactivation. |
| SoundSystem/SoundEnum.cs | Conserver des types distincts pour le gameplay et le son. Fixer explicitement les valeurs sérialisées actuelles Calm = 0, Searching = 1, Chase = 2 pour éviter de modifier les associations en réordonnant les membres. |
| SoundSystem/SoundItem.cs | AlertState contient un clip et un volume. Le nom AlertSoundItem faciliterait la distinction avec un état de gameplay. Garder les données audio séparées des sources en lecture. |
| SoundSystem/SoundManager.cs, ligne 92 | PlayAlertSFX ignore alert.volume. Les trois volumes de GodManager.prefab sont à zéro. Régler ces valeurs, par exemple à 1 pour préserver le niveau actuel, dans le même changement que la multiplication par alert.volume. Vérifier les surcharges de scène. |
| SoundSystem/SoundManager.cs, musique et dialogues | Deux fondus peuvent écrire en même temps sur musicSource. Conserver une seule coroutine de fondu et gérer une durée nulle immédiatement. Les setters de volume perdent le facteur propre au morceau. Isoler la boucle de dialogue sur sa propre source pour que les pas ne modifient pas son pitch. |
| SoundSystem/SoundUtilities.cs | La création des dictionnaires dans Awake est adaptée. Les doublons conservent la première entrée avec un avertissement. Valider les tableaux et entrées nulles avant keySelector et signaler la banque concernée. |
| CharactersSystem/Player/Component/PlayerFootSteps.cs | L'événement d'animation évite une vérification par image. Si les deux références existent, le joueur gagne toujours. Valider qu'une seule source de vitesse est assignée. Le volume minimal reste audible à vitesse nulle. Ajouter un seuil si des pas se déclenchent sur place. Pour des gardes localisables, utiliser une source 3D à leur position. |

## 4. Séparer Data, Logic, Runtime et Visuel

Commencer dans PnjSystem avec les classes existantes. Les noms supplémentaires ci-dessous sont des propositions. Une séparation en dossiers suffit pour commencer.

| Couche | Contenu | Limite à respecter |
|---|---|---|
| Data | PnjData, vitesses, durées, portée, paramètres audio dans les banques de sons | Réglages partagés, sans cible, index, chrono ni référence à un point de scène. |
| Logic | Règles de priorité, choix d'action, calcul de portée, quantité d'eau, niveau d'alerte global | Recevoir des valeurs et retourner une décision testable sans scène. |
| Runtime | BrainPnj, HumainBrain, machine et états actuels, NavMeshMove, capteurs, registre, trajet, cible, timers, objet saisi, composant de loot | Une instance par garde pour ses variables. Le registre et l'agrégation des alertes ont une portée collective. Le runtime applique les décisions et publie les transitions. |
| Visuel et audio | Animator, AnimWait, PlayerFootSteps, AlertSoundFeedback, SoundManager, affichage de l'équipement | Écouter les événements. Si une animation conditionne l'action, renvoyer un signal de fin et conserver un délai de secours côté runtime. |

**Premier découpage concret.** Ajouter un événement de transition à PnjStateMachine après une entrée réussie et l'application de la vitesse. Publier l'ancien et le nouvel état. Un composant de loot réagit à l'entrée en KO, un autre synchronise l'alerte du garde. AlertManager n'émet un événement audio que si le niveau collectif change. Éviter de publier Calm entre Chase et Search. Retirer ensuite les appels directs à AlertManager dans les trois états. Conserver les états actuels dans Runtime tant qu'ils manipulent des composants Unity.

**Exemple de logique isolée** à appeler avec les valeurs du garde et le temps fourni par le runtime.

```csharp
public static class ResolutionRules
{
    public static bool InRange(float distanceSquared, float range)
        => range >= 0f && distanceSquared <= range * range;

    public static float Amount(float unitsPerSecond, float deltaTime)
        => unitsPerSecond * deltaTime;
}
```

Tester la frontière à 4,99 m, 5 m et 5,01 m. Pour 25 unités/s, sommer les quantités sur une seconde à 30, 60 et 120 images/s. Le résultat doit rester proche de 25 avant résistance.

## 5. Mesurer les performances dans l'ordre

1. **Recherche des alliés.** HumainBrain parcourt PnjRegistry.All à chaque Think autorisé. À 50 gardes éligibles et 5 décisions/s, jusqu'à 12 250 examens d'autres gardes/s, avec filtrage avant les raycasts. Utiliser la propriété Vision déjà initialisée, répartir le premier Think dans le temps et examiner uniquement les poursuivants actifs. Conserver un ordre déterministe si le premier candidat visible est important.
2. **Navigation et vision.** Compter les appels SetDestination et CanSee. Essayer une actualisation toutes les 0,15 s si la cible a bougé d'au moins 0,25 m, puis mesurer le retard en virage. Conserver une mise à jour immédiate à l'entrée et à la reprise de vue. Ces seuils sont des hypothèses à tester.
3. **Allocations.** SearchState crée une liste aussitôt remplacée à l'entrée. Supprimer cette allocation. Mesurer GC Alloc avant d'introduire un pool d'états. Pour les sons fréquents, remplacer ContainsKey suivi de l'indexeur par TryGetValue. Ces optimisations passent après la navigation et la perception.

Comparer la même scène avec 1, 10 puis 50 gardes, au repos et en poursuite, pendant 30 s après échauffement. Relever le temps CPU principal médian et au 95e percentile, GC Alloc par image, appels de navigation et raycasts. Changer un seul paramètre à la fois et vérifier que les gardes restent réactifs.

## 6. Vérifications avant fusion

- Démarrer le garde de ProtoSceneLD sans stimulus. Vérifier PatrolState dès Start puis le passage au deuxième point. Tester aussi une instance sans trajet.
- Faire poursuivre deux gardes, mettre le premier KO puis faire chercher le second. Attendre poursuite puis recherche, sans son de calme intermédiaire. Désactiver et réactiver le second.
- Déclencher deux KO sur le même garde. Vérifier le nombre de butins actifs et l'absence d'exception sur un garde sans butin.
- Déclencher un feu sans source puis désactiver son intervenant. Vérifier qu'un autre garde peut prendre une nouvelle intervention.
- Modifier uniquement SearchPointCount et vérifier que le temps par point reste identique. Tester un trajet partiel.
- Tester les trois alertes avec un volume individuel nul puis à 1, un dialogue pendant les pas et deux changements rapides de musique.
