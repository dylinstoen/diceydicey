
using UnityEngine;
namespace PDA {
    public abstract class State
    {
        protected readonly PushDownAutomata pda;

        protected State(PushDownAutomata pda) => this.pda = pda;
        public abstract void Tick();
        public abstract void Enter();
        public abstract void Exit();
    }

    public class FirstState : State
    {
        public FirstState(PushDownAutomata pda) : base(pda) { }

        public override void Enter()
        {
            throw new System.NotImplementedException();
        }

        public override void Exit()
        {
            throw new System.NotImplementedException();
        }

        public override void Tick()
        {
            throw new System.NotImplementedException();
        }
    }

}

