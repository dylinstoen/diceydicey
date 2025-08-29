using UnityEngine;
using HSM;
using System;
using System.Linq;
using Unity.Collections;
using Sirenix.OdinInspector;
using Sirenix.Serialization;

public enum Resolution { None, Win, Lose }

public class GameStateDriver : MonoBehaviour
{
    public GameContext ctx = new GameContext();
    StateMachine machine;
    State root;
    string lastPath;

    // Events
    public EventBinding<BetRequestedEvent> betRequestedEvent;
    public EventBinding<RequestRollEvent> requestRollEvent;
    public EventBinding<DiceResolvedEvent> diceResolvedEvent;
    public EventBinding<PhaseChangedEvent> phaseChangedEvent;

    private void Awake()
    {
        Application.targetFrameRate = 240;
        QualitySettings.vSyncCount = 0;

        root = new PlayRoot(null, ctx);
        var builder = new StateMachineBuilder(root);
        machine = builder.Build();
    }
    private void Update()
    {
        // main heartbeat of the system
        machine.Tick(Time.deltaTime);
        var path = StatePath(machine.Root.Leaf());
        if(path != lastPath)
        {
            lastPath = path;
        }
    }

    public void OnBetRequestedEvent(BetRequestedEvent e)
    {
        // Validate
        if (ctx.CurrentPhase != Phase.Betting)
        {
            EventBus<BetRejectedEvent>.Raise(new BetRejectedEvent { reason = "Not in betting phase." });
            return;
        }
        if (e.currentBet < 0)
        {
            EventBus<BetRejectedEvent>.Raise(new BetRejectedEvent { reason = "Bet must be positive." });
            return;
        }
        if(e.currentBet > ctx.Bankroll)
        {
            EventBus<BetRejectedEvent>.Raise(new BetRejectedEvent { reason = "Insufficient funds." });
            return;
        }

        // Accepted
        ctx.Bankroll -= e.currentBet;
        ctx.CurrentBet += e.currentBet;

        EventBus<BankrollChangedEvent>.Raise(new BankrollChangedEvent { bankroll = ctx.Bankroll });
        EventBus<BetAcceptedEvent>.Raise(new BetAcceptedEvent {currentBet = ctx.CurrentBet, bankroll = ctx.Bankroll});

    }

    private void OnPhaseChangeEvent(PhaseChangedEvent e)
    {
        ctx.CurrentPhase = e.phase;
    }

    private void OnDiceResolvedEvent(DiceResolvedEvent e)
    {
        ctx.CurrentRoll = e.diceValue;
        ctx.RollInProgress = false;
    }

    public void OnRequestRollEvent(RequestRollEvent e)
    {
        if (ctx.CurrentPhase == Phase.Betting || ctx.CurrentPhase == Phase.Resolving) return;
        ctx.RollRequested = true;
    }

    private void OnEnable()
    {
        betRequestedEvent = new EventBinding<BetRequestedEvent>(OnBetRequestedEvent);
        EventBus<BetRequestedEvent>.Register(betRequestedEvent);
        requestRollEvent = new EventBinding<RequestRollEvent>(OnRequestRollEvent);
        EventBus<RequestRollEvent>.Register(requestRollEvent);
        diceResolvedEvent = new EventBinding<DiceResolvedEvent>(OnDiceResolvedEvent);
        EventBus<DiceResolvedEvent>.Register(diceResolvedEvent);
        phaseChangedEvent = new EventBinding<PhaseChangedEvent>(OnPhaseChangeEvent);
        EventBus<PhaseChangedEvent>.Register(phaseChangedEvent);
    }

    private void OnDisable()
    {
        EventBus<BetRequestedEvent>.Deregister(betRequestedEvent);
        EventBus<RequestRollEvent>.Deregister(requestRollEvent);
        EventBus<DiceResolvedEvent>.Deregister(diceResolvedEvent);
        EventBus<PhaseChangedEvent>.Deregister(phaseChangedEvent);
    }


    // debugging
    static string StatePath(State s)
    {
        return string.Join(">", s.PathToRoot().AsEnumerable<State>().Reverse().Select(n => n.GetType().Name));
    }
}

// TODO: values you need to persist across states goes here
[Serializable]
public class GameContext
{
    public int Bankroll;
    [ShowInInspector, Sirenix.OdinInspector.ReadOnly] public int CurrentBet;

    [ShowInInspector, Sirenix.OdinInspector.ReadOnly] public bool RollRequested;
    [ShowInInspector, Sirenix.OdinInspector.ReadOnly] public bool RollInProgress;
    [ShowInInspector, Sirenix.OdinInspector.ReadOnly] public int CurrentRoll;
    [ShowInInspector, Sirenix.OdinInspector.ReadOnly] public int ComeoutRoll;
    [ShowInInspector, Sirenix.OdinInspector.ReadOnly] public Phase CurrentPhase;

    [ShowInInspector, Sirenix.OdinInspector.ReadOnly] public Resolution LastResolution = Resolution.None;

}

