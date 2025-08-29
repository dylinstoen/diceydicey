using System.Collections.Generic;

namespace PDA
{
    public class PushDownAutomata
    {
        readonly Stack<State> stateStack = new();
        public State CurrentState => stateStack.Count > 0 ? stateStack.Peek() : null;

        public Context context;

        public PushDownAutomata(Context context)
        {
            this.context = context;
        }

        public void PushState(State newState)
        {
            stateStack.Push(newState);
            newState.Enter();
        }
        public void PopState()
        {
            if (stateStack.Count == 0) return;
            CurrentState.Exit();
            stateStack.Pop();
        }

        public void Tick() => CurrentState?.Tick();

        public void SetContext(Context context)
        {
            this.context = context;
        }
    }
}


