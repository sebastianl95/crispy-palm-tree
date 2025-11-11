using UnityEngine;

public class EconomyManager : MonoBehaviour
{
    public float funds = 1000f;
    public float dailyIncome = 200f;
    public float dailyExpenses = 50f;

    public void Initialize()
    {
        Debug.Log("Economy initialized.");
    }

    public void EndOfDay()
    {
        funds += dailyIncome - dailyExpenses;
        Debug.Log($"Funds: {funds}");
    }
}