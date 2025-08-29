using System.Collections.Generic;
using UnityEngine;

namespace HSM {
    // Mini orchestrator that uses the StateMachine to actually change the state
    public class TransitionSequencer
    {
        public readonly StateMachine Machine;

        public TransitionSequencer(StateMachine machine)
        {
            Machine = machine;
        }

        // request transisition from one state to another
        public void RequestTransition(State from, State to)
        {
            Machine.ChangeState(from, to);
        }

        // computer the lowest common ancestor of two states
        public static State Lca(State a, State b)
        {
            // create a set of all the parents of 'a'
            var ap = new HashSet<State>();
            for (var s = a; s != null; s = s.Parent) ap.Add(s);

            // find the first parent of 'b' that is also a parent of a
            for (var s = b; s != null; s = s.Parent)
                if (ap.Contains(s)) return s;

            // if no common ancestor found, return null
            return null;
        }
    }
}


