using System.Diagnostics;
using System.Threading;

namespace HSM 
{
    public class PlayRoot : State
    {
        public readonly Betting Betting;
        public readonly Rolling Rolling;
        public readonly Resolving Resolving;
        public readonly RollingRuleSet rules;
        readonly GameContext ctx;
        public PlayRoot(StateMachine m, GameContext ctx) : base(m, null)
        {
            this.ctx = ctx;
            Betting = new Betting(m, this, ctx);
            Rolling = new Rolling(m, this, ctx);
            Resolving = new Resolving(m, this, ctx);
        }
        protected override State GetInitialState() => Betting;
    }

    public class Betting : State
    {
        readonly GameContext ctx;

        public Betting(StateMachine m, State parent, GameContext ctx) : base(m, parent)
        {
            this.ctx = ctx;
        }
        protected override void OnEnter()
        {
            ctx.CurrentBet = 0;
            ctx.CurrentRoll = 0;
            ctx.ComeoutRoll = 0;
            ctx.LastResolution = Resolution.None;
            EventBus<PhaseChangedEvent>.Raise(new PhaseChangedEvent { phase = Phase.Betting });
        }

        protected override void OnUpdate(float deltaTime)
        {
            if(ctx.RollRequested)
            {
                ctx.RollRequested = false;
                EventBus<RollRejectedEvent>.Raise(new RollRejectedEvent { reason = "In Betting Phase" });
            }
        }

        protected override State GetTransition() => ctx.CurrentBet == 0 ? null : ((PlayRoot)Parent).Rolling;
    }

    public class Rolling : State
    {
        public readonly ComeOut ComeOut;
        public readonly Point Point;
        readonly RollingRuleSet rules;
        readonly GameContext ctx;
        public Rolling(StateMachine m, State parent, GameContext ctx) : base(m, parent)
        {
            this.ctx = ctx;
            rules = new RollingRuleSet();
            ComeOut = new ComeOut(m, this, ctx, rules);
            Point = new Point(m, this, ctx, rules);
            
        }

        protected override void OnUpdate(float deltaTime)
        {
            if (ctx.RollRequested)
            {
                if (ctx.RollInProgress)
                {
                    ctx.RollRequested = false;
                    EventBus<RollRejectedEvent>.Raise(new RollRejectedEvent { reason = "Roll in Progress" });
                    return;
                }

                ctx.RollRequested = false;
                ctx.RollInProgress = true;
                EventBus<RollAcceptedEvent>.Raise(new RollAcceptedEvent { });
            }
        }

        protected override State GetInitialState() => ComeOut;
    }
    public class ComeOut : State
    {
        readonly GameContext ctx;
        readonly RollingRuleSet rules;

        public ComeOut(StateMachine m, State parent, GameContext ctx, RollingRuleSet rules) : base(m, parent)
        {
            this.ctx = ctx;
            this.rules = rules;
        }

        protected override void OnEnter()
        {
            EventBus<PhaseChangedEvent>.Raise(new PhaseChangedEvent { phase = Phase.ComeOut });
        }

        protected override State GetTransition()
        {
            if (ctx.CurrentRoll == 0) return null;

            var outcome = rules.EvaluateComeOut(ctx.CurrentRoll, out var point);
            switch (outcome)
            {
                case RollOutcome.Win:
                    ctx.LastResolution = Resolution.Win;
                    return ((PlayRoot)((Rolling)Parent).Parent).Resolving;

                case RollOutcome.Lose:
                    ctx.LastResolution = Resolution.Lose;
                    return ((PlayRoot)((Rolling)Parent).Parent).Resolving;

                case RollOutcome.EstablishPoint:
                    ctx.ComeoutRoll = point;
                    EventBus<PointEstablishedEvent>.Raise(new PointEstablishedEvent { point = point });
                    ctx.CurrentRoll = 0;
                    return ((Rolling)Parent).Point;

                default: return null;
            }
        }
        protected override void OnExit()
        {
            ctx.CurrentRoll = 0;
        }
    }
    public class Point : State
    {
        readonly GameContext ctx;
        readonly RollingRuleSet rules;
        public Point(StateMachine m, State parent, GameContext ctx, RollingRuleSet rules) : base(m, parent)
        {
            this.ctx = ctx;
            this.rules = rules;
        }

        protected override void OnEnter()
        {
            EventBus<PhaseChangedEvent>.Raise(new PhaseChangedEvent { phase = Phase.Point });
        }

        protected override State GetTransition()
        {
            if (ctx.CurrentRoll == 0) return null;

            var outcome = rules.EvaluatePoint(ctx.CurrentRoll, ctx.ComeoutRoll);
            switch (outcome)
            {
                case RollOutcome.Win:
                    ctx.LastResolution = Resolution.Win;
                    return ((PlayRoot)((Rolling)Parent).Parent).Resolving;

                case RollOutcome.Lose:
                    ctx.LastResolution = Resolution.Lose;
                    return ((PlayRoot)((Rolling)Parent).Parent).Resolving;

                default:
                    ctx.CurrentRoll = 0; // consume, keep rolling
                    return null;
            }
        }
        protected override void OnExit()
        {
            ctx.ComeoutRoll = 0;
            ctx.CurrentRoll = 0;
        }
    }

    public class Resolving : State
    {
        readonly GameContext ctx;
        
        public Resolving(StateMachine m, State parent, GameContext ctx) : base(m, parent)
        {
            this.ctx = ctx;
        }
        protected override State GetTransition()
        {
            int payout = ctx.LastResolution == Resolution.Win ? ctx.CurrentBet * 2 : 0;
            ctx.Bankroll += payout;

            EventBus<BankrollChangedEvent>.Raise(new BankrollChangedEvent { bankroll = ctx.Bankroll });
            EventBus<BetResolvedEvent>.Raise(new BetResolvedEvent
            {
                outcome = ctx.LastResolution,
                amount = ctx.CurrentBet,
                payout = payout,
                bankroll = ctx.Bankroll
            });

            // reset for next hand
            ctx.CurrentBet = 0;
            ctx.ComeoutRoll = 0;
            ctx.CurrentRoll = 0;
            ctx.LastResolution = Resolution.None;

            return ((PlayRoot)Parent).Betting;
        }
    }
}


