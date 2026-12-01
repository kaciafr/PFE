using UnityEngine;

namespace Goblfin.PnjSystem
{
    /// <summary>Attend la fin d'une animation lancée par un trigger, ou un simple délai, sans coroutine.</summary>
    public sealed class AnimWait
    {
       private Animator animator;
       private int layer;
       private int hashBefore;
       private float elapsed;
       private float timeout;
       private bool started;
       private bool delayOnly;

       public bool IsRunning { get; private set; }

       public void Begin(Animator animator, int triggerHash, float timeout, int layer = 0)
       {
          this.animator = animator;
          this.layer = layer;
          this.timeout = timeout;
          delayOnly = false;// une instance peut servir aux deux modes

          animator.ResetTrigger(triggerHash);
          hashBefore = animator.GetCurrentAnimatorStateInfo(layer).shortNameHash;
          animator.SetTrigger(triggerHash);

          elapsed = 0f;
          started = false;
          IsRunning = true;
       }

       public void BeginDelay(float seconds)
       {
          animator = null;
          delayOnly = true;
          timeout = seconds;
          elapsed = 0f;
          started = true;
          IsRunning = true;
       }

       public static bool HasTrigger(Animator animator, int hash)
       {
          foreach (AnimatorControllerParameter p in animator.parameters)
             if (p.nameHash == hash && p.type == AnimatorControllerParameterType.Trigger)
                return true;
          return false;
       }

       // À appeler une fois par frame. Renvoie true quand l'attente est terminée.
       public bool Tick(float deltaTime)
       {
          if (!IsRunning) return true;

          elapsed += deltaTime;

          // simple délai : pas d'Animator à interroger
          if (delayOnly)
          {
             if (elapsed < timeout) return false;
             IsRunning = false;
             return true;
          }

          // sécurité : un trigger sans transition ne bloque jamais le garde
          if (animator == null || elapsed >= timeout)
          {
             if (!started)
                Debug.LogWarning("AnimWait : l'animation n'a jamais démarré (le trigger n'a pas de transition ?)");
             IsRunning = false;
             return true;
          }

          // pendant une transition, c'est l'état d'arrivée qui compte
          AnimatorStateInfo info = animator.IsInTransition(layer)
             ? animator.GetNextAnimatorStateInfo(layer)
             : animator.GetCurrentAnimatorStateInfo(layer);

          if (!started)
          {
             started = info.shortNameHash != hashBefore;     // on est entré dans l'animation
             return false;
          }

          bool backToBefore = info.shortNameHash == hashBefore;
          bool clipFinished = !info.loop && info.normalizedTime >= 1f;

          if (!backToBefore && !clipFinished) return false;

          IsRunning = false;
          return true;
       }

       public void Cancel(int triggerHash)
       {
          if (animator != null && !delayOnly) animator.ResetTrigger(triggerHash);
          IsRunning = false;
       }
    }
}