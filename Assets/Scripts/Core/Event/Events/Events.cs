public interface IEvent{}


public enum Phase { Betting, ComeOut, Point, Resolving }

public struct PhaseChangedEvent : IEvent { public Phase phase; }

public struct PointEstablishedEvent : IEvent { public int point; }

public struct BetResolvedEvent  : IEvent { public Resolution outcome; public int amount; public int payout; public int bankroll;  }