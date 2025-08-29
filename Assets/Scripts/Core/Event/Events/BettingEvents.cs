
public struct BetRequestedEvent : IEvent
{
    public int currentBet;
}

public struct BetRejectedEvent : IEvent
{
    public string reason;
}

public struct BetAcceptedEvent : IEvent
{
    public int currentBet;
    public int bankroll;
}
public struct BankrollChangedEvent : IEvent
{
    public int bankroll;
}
