public struct DieSubmittedEvent : IEvent
{
    public int dieIndex;
    public int dieValue;
}

public struct DiceResolvedEvent : IEvent
{
    public int diceValue;
}

public struct RequestRollEvent : IEvent { }
public struct RollRejectedEvent : IEvent { public string reason; }

public struct RollAcceptedEvent : IEvent { }