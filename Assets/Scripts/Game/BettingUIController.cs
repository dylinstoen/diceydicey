using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BettingUIController : MonoBehaviour
{
    [SerializeField] private TMP_Text pendingText;
    private int pendingBetAmount = 0;
    private int bankroll = 1000;
    EventBinding<BankrollChangedEvent> bankrollChangedEvent;
    EventBinding<BetAcceptedEvent> betAcceptedEvent;
    EventBinding<BetRejectedEvent> betRejectedEvent;

    public void ChangeBet(int delta)
    {
        this.pendingBetAmount += delta;
        if (pendingBetAmount < 0) pendingBetAmount = 0;
        if (pendingBetAmount > bankroll) pendingBetAmount = bankroll;
        pendingText.text = "Pending: " + pendingBetAmount.ToString();
    }

    public void AllIn()
    {
        ChangeBet(bankroll);
    }
    public void ClearBet()
    {
        ChangeBet(-bankroll);
    }

    public void SubmitBet()
    {
        EventBus<BetRequestedEvent>.Raise(new BetRequestedEvent { currentBet = pendingBetAmount });
    }

    public void OnBetAcceptedEvent(BetAcceptedEvent e)
    {
        ChangeBet(-pendingBetAmount);
        pendingBetAmount = 0;
        // TODO: Play anims
    }

    public void OnBetRejectedEvent(BetRejectedEvent e)
    {
        // TODO: Play anims
    }
    public void OnBankrollChangedEvent(BankrollChangedEvent e)
    {
        Debug.Log(bankroll);
        bankroll = e.bankroll;
    }

    private void OnEnable()
    {
        bankrollChangedEvent = new EventBinding<BankrollChangedEvent>(OnBankrollChangedEvent);
        EventBus<BankrollChangedEvent>.Register(bankrollChangedEvent);
        betAcceptedEvent = new EventBinding<BetAcceptedEvent>(OnBetAcceptedEvent);
        EventBus<BetAcceptedEvent>.Register(betAcceptedEvent);
        betRejectedEvent = new EventBinding<BetRejectedEvent>(OnBetRejectedEvent);
        EventBus<BetRejectedEvent>.Register(betRejectedEvent);
    }

    private void OnDisable()
    {
        EventBus<BankrollChangedEvent>.Deregister(bankrollChangedEvent);
        EventBus<BetAcceptedEvent>.Deregister(betAcceptedEvent);
        EventBus<BetRejectedEvent>.Deregister(betRejectedEvent);
    }
}
