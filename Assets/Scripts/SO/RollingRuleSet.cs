using System.Linq;
using UnityEngine;

public enum RollOutcome { None, Win, Lose, EstablishPoint }

[CreateAssetMenu(fileName = "RollingRuleSet", menuName = "Scriptable Objects/RollingRuleSet")]
public class RollingRuleSet : ScriptableObject
{
    [Header("Come-Out")]
    public int[] comeOutWins = { 7 };
    public int[] comeOutLoses = { 2, 3, 12 };

    [Header("Point")]
    public int[] pointLoses = { 7 };

    public RollOutcome EvaluateComeOut(int roll, out int point)
    {
        point = 0;
        if (comeOutWins.Contains(roll)) return RollOutcome.Win;
        if (comeOutLoses.Contains(roll)) return RollOutcome.Lose;
        // Anything else establishes the point
        point = roll;
        return RollOutcome.EstablishPoint;
    }

    public RollOutcome EvaluatePoint(int roll, int point)
    {
        if (pointLoses.Contains(roll)) return RollOutcome.Lose;
        if (roll == point) return RollOutcome.Win;
        return RollOutcome.None;
    }
}
