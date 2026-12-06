using System;
using System.Collections.Generic;
using UnityEngine;

namespace Goblfin
{
    public abstract class FacePart<T> : MonoBehaviour where T : struct, Enum
    {
        [SerializeField] private T startExpression;
        public T CurrentExpression {get; private set;}
        private bool isShowingTemporary;
        private int showVersion;
        public bool IsShowingTemporary => isShowingTemporary;


        protected virtual void Start()
        {
            CurrentExpression = startExpression;
            Apply(startExpression);
        }

        public void SetExpression(T expression)
        {
            bool same = EqualityComparer<T>.Default.Equals(expression, CurrentExpression);
            if (same && !isShowingTemporary) return; 
            showVersion++;
            isShowingTemporary = false;
            CurrentExpression = expression;
            Apply(expression);
        }
        
        
        public async void ShowFor(T expression, float duration)
        {
            int version = ++showVersion;
            isShowingTemporary = true;
            Apply(expression);

            await Awaitable.WaitForSecondsAsync(duration);
            if (this == null || version != showVersion) return;

            isShowingTemporary = false;
            Apply(CurrentExpression);
        }
        
        
        protected abstract void Apply(T expression);


        
    }
}