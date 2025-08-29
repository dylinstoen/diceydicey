using System;
using TMPro;
using UnityEditor;
using UnityEngine;

public class GameUIController : MonoBehaviour
{
    [Header("Persistant Info")]
    [SerializeField] TMP_Text bankRollText;
    [SerializeField] TMP_Text gameStateText;
    [SerializeField] TMP_Text currentBetText;
    [Header("Phases")]
    [SerializeField] GameObject bettingPhase;
    [SerializeField] GameObject rollingPhase;
    [SerializeField] GameObject resolvingPhase;

    [Header("Rolling")]
    [SerializeField] GameObject comeoutPhase;
    [SerializeField] GameObject pointPhase;
    [SerializeField] TMP_Text currentRollText;
    [Header("Point")]
    [SerializeField] TMP_Text winConditionText;

    [Header("Resolving")]
    [SerializeField] GameObject win;
    [SerializeField] GameObject lose;

    EventBinding<BankrollChangedEvent> bankrollChangedEvent;
    EventBinding<BetAcceptedEvent> betAcceptedEvent;
    EventBinding<PhaseChangedEvent> phaseChangedEvent;
    EventBinding<PointEstablishedEvent> pointEstablishedEvent;
    EventBinding<DiceResolvedEvent> diceResolvedEvent;

    public int Bankroll { get; private set; }
    public int CurrentBet { get; private set; }

    public void OnBankrollChangedEvent(BankrollChangedEvent e)
    {
        Bankroll = e.bankroll;
        bankRollText.text = "Bank: " + e.bankroll.ToString();
    }

    public void OnBetAcceptedEvent(BetAcceptedEvent e)
    {
        currentBetText.text = "Bet: " + e.currentBet.ToString();
    }

    public void OnPhaseChangedEvent(PhaseChangedEvent e)
    {
        bettingPhase.SetActive(e.phase == Phase.Betting);
        rollingPhase.SetActive(e.phase == Phase.ComeOut || e.phase == Phase.Point);
        resolvingPhase.SetActive(e.phase == Phase.Resolving);
        comeoutPhase.SetActive(e.phase == Phase.ComeOut);
        pointPhase.SetActive(e.phase == Phase.Point);
        gameStateText.text = e.phase.ToString();
        if (e.phase == Phase.Betting) currentBetText.text = "Bet: " + "0";
    }

    private void OnPointEstablishedEvent(PointEstablishedEvent e)
    {
        winConditionText.text = "win: " + e.point.ToString();
    }

    private void OnDiceResolvedEvent(DiceResolvedEvent e)
    {
        currentRollText.text = e.diceValue.ToString();
    }

    private void OnEnable()
    {
        bankrollChangedEvent = new EventBinding<BankrollChangedEvent>(OnBankrollChangedEvent);
        EventBus<BankrollChangedEvent>.Register(bankrollChangedEvent);
        betAcceptedEvent = new EventBinding<BetAcceptedEvent>(OnBetAcceptedEvent);
        EventBus<BetAcceptedEvent>.Register(betAcceptedEvent);
        phaseChangedEvent = new EventBinding<PhaseChangedEvent>(OnPhaseChangedEvent);
        EventBus<PhaseChangedEvent>.Register(phaseChangedEvent);
        pointEstablishedEvent = new EventBinding<PointEstablishedEvent>(OnPointEstablishedEvent);
        EventBus<PointEstablishedEvent>.Register(pointEstablishedEvent);
        diceResolvedEvent = new EventBinding<DiceResolvedEvent>(OnDiceResolvedEvent);
        EventBus<DiceResolvedEvent>.Register(diceResolvedEvent);
    }

    private void OnDisable()
    {
        EventBus<BankrollChangedEvent>.Deregister(bankrollChangedEvent);
        EventBus<BetAcceptedEvent>.Deregister(betAcceptedEvent);
        EventBus<PhaseChangedEvent>.Deregister(phaseChangedEvent);
        EventBus<PointEstablishedEvent>.Deregister(pointEstablishedEvent);
    }

}
