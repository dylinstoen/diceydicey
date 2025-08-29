using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiceController : MonoBehaviour
{
    // Waits for all dices in the scene to be done rolling then publishes a resolve event with the sum of all the dices rolled
    [Header("Roll Dice In Scene")]
    public Die[] dieInScene;

    [Min(1)] 
    public int RollBatchSize = 1;

    public float popUpForce = 5f;
    public float rollForce = 10f;

    private int _remainingToLand = 0;
    private int _nextRollIndex = 0;

    private EventBinding<DieSubmittedEvent> dieLandedEvent;
    private EventBinding<RollAcceptedEvent> rollAcceptedEvent;

    private int diceValue = 0;

    private void Start()
    {
        _remainingToLand = dieInScene.Length;
        _nextRollIndex = 0;
    }
    public bool StartNewRoll()
    {
        if (_nextRollIndex >= dieInScene.Length)
            return false;
        ProcessRoll();
        return true;
    }

    private void ProcessRoll()
    {
        int remainingToSchedule = dieInScene.Length - _nextRollIndex;
        int batchCount = Mathf.Min(RollBatchSize, remainingToSchedule);

        for(int i = 0; i < batchCount; i++)
        {
            int idx = _nextRollIndex + i;
            dieInScene[idx].RollDice(Vector3.up.normalized, popUpForce, rollForce, idx);
        }

        _nextRollIndex += batchCount;
    }

    private void OnRollAccepted(RollAcceptedEvent e)
    {
        StartNewRoll();
    }

    private void OnEnable()
    {
        dieLandedEvent = new EventBinding<DieSubmittedEvent>(OnDieLanded);
        EventBus<DieSubmittedEvent>.Register(dieLandedEvent);
        rollAcceptedEvent = new EventBinding<RollAcceptedEvent>(OnRollAccepted);
        EventBus<RollAcceptedEvent>.Register(rollAcceptedEvent);
    }
    private void OnDisable()
    {
        EventBus<DieSubmittedEvent>.Deregister(dieLandedEvent);
        EventBus<RollAcceptedEvent>.Deregister(rollAcceptedEvent);
    }

    private void OnDieLanded(DieSubmittedEvent dieLandedEvent)
    {
        _remainingToLand--;
        diceValue += dieLandedEvent.dieValue;
        if (_nextRollIndex >= dieInScene.Length && _remainingToLand == 0)
        {
            _remainingToLand = dieInScene.Length;
            _nextRollIndex = 0;
            int prevDiceValue = diceValue;
            diceValue = 0;
            EventBus<DiceResolvedEvent>.Raise(new DiceResolvedEvent { diceValue = prevDiceValue});

        }        
    }
}
