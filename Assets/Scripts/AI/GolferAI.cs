using UnityEngine;

public class GolferAI : MonoBehaviour
{
    public float skill = 0.7f;
    public Vector3 targetPosition;

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, Time.deltaTime * 2f);
    }
}