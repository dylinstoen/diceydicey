using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HSM
{
    public abstract class State
    {
        public readonly StateMachine Machine; // so states can ask for a transition
        public readonly State Parent; // lets us walk upward to shared ancenstor
        public State ActiveChild; // child thats currently live under this node
        public State(StateMachine machine, State parent = null)
        {
            Machine = machine;
            Parent = parent;
        }
        protected virtual State GetInitialState() => null; // initial child to enter when the state starts (null = this is the leaf)
        protected virtual State GetTransition() => null; // target state to switch to this frame (null = stay in current state)

        // lifecycle hooks
        protected virtual void OnEnter() { }
        protected virtual void OnExit() { }
        protected virtual void OnUpdate(float deltaTime) { }

        // --------------------------Helper Methods-----------------------------
        // run parents OnEnter before childs
        internal void Enter()
        {
            if (Parent != null) Parent.ActiveChild = this;
            OnEnter();
            State init = GetInitialState();
            if (init != null) init.Enter();
        }

        // run childs OnExit before parent
        internal void Exit()
        {
            if(ActiveChild != null) ActiveChild.Exit();
            ActiveChild = null;
            OnExit();
        }

        // call children update before parents
        internal void Update(float deltaTime) 
        {
            State t = GetTransition();
            if(t != null)
            {
                Machine.Sequencer.RequestTransition(this, t);
                return;
            }
            if (ActiveChild != null) ActiveChild.Update(deltaTime);
            OnUpdate(deltaTime);
        }
        
        // return the deepest currently active descendant state (the leaf of the active child)
        public State Leaf()
        {
            State s = this;
            while(s.ActiveChild != null) s = s.ActiveChild;
            return s;
        }

        // yields this state and then each ancestor up to the root (self->parent->...->root).
        public IEnumerable<State> PathToRoot()
        {
            for(State s = this; s != null; s = s.Parent) yield return s;
        }
    }

}

