using UnityEngine;

namespace Goblfin
{
    public class FaceController : MonoBehaviour
    {
        [SerializeField] private FacePart<EyesExpression> leftEye;
        [SerializeField] private FacePart<EyesExpression> rightEye;
        [SerializeField] private FacePart<MouthExpression> mouthexpression;
        [SerializeField] private float blinkDuration = 0.15f;

        public void SetFace(EyesExpression eyes, MouthExpression mouthExpression)
        {
            SetEyes(eyes, eyes);
            SetMouth(mouthExpression);
        }

        public void SetEyes(EyesExpression left, EyesExpression right)
        {
            leftEye.SetExpression(left);
            rightEye.SetExpression(right);
        }

        public void SetMouth(MouthExpression mouth)
        {
            mouthexpression.SetExpression(mouth);
        }

        public void SetEyesLeft(EyesExpression left)
        {
            leftEye.SetExpression(left);
        }

        public void SetEyesRight(EyesExpression right)
        {
            rightEye.SetExpression(right);
        }

        public void Blink()
        {
            if (leftEye.IsShowingTemporary || rightEye.IsShowingTemporary) return;

            leftEye.ShowFor(EyesExpression.Closed, blinkDuration);
            rightEye.ShowFor(EyesExpression.Closed, blinkDuration);
        }

        public void WinkLeft() => leftEye.ShowFor(EyesExpression.Closed, blinkDuration);


    }
}