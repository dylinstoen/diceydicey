using UnityEngine;

namespace PDA {

    public struct Context
    {
    }
    public class PDAController : MonoBehaviour
    {
        PushDownAutomata pda;
        public EventBinding<DiceResolvedEvent> diceResolvedEvent;

        private void Start()
        {
            pda = new PushDownAutomata(new Context { }); // push the inital state (Round 0)
            pda.PushState(new FirstState(pda));
        }

        private void Update()
        {
            pda.Tick();
        }
    }
}


