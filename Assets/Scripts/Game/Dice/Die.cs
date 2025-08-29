using System;
using System.Collections;
using UnityEngine;

public class Die : MonoBehaviour
{
    [SerializeField] private float tolerance = 0.99f;
    [SerializeField] private float throwDelay = 1.0f;
    Rigidbody rb;
    private bool hasStoppedRolling = false;
    private bool hasThrowDelayFinished = false;
    private int dieIndex = -1;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if(!hasThrowDelayFinished)
            return;
        if(!hasStoppedRolling && rb.linearVelocity.sqrMagnitude == 0)
        {
            hasStoppedRolling = true;
            GetSideUp();
        }
    }
    
    private void GetSideUp()
    {
        Vector3[] sides = new Vector3[]
        {  
            transform.forward.normalized,  // 1
            -transform.right.normalized,   // 2
            -transform.forward.normalized, // 3
            transform.right.normalized,    // 4
            transform.up.normalized,       // 5
            -transform.up.normalized,      // 6 
            
        };
        for (int i = 0; i < sides.Length; i++)
        {
            if (Vector3.Dot(sides[i], Vector3.up) > tolerance)
            {
                EventBus<DieSubmittedEvent>.Raise(new DieSubmittedEvent { dieIndex = this.dieIndex, dieValue = i + 1});
            }
        }
    }
    internal void RollDice(Vector3 _throwDirection, float _force, float _torque, int _dieIndex)
    {
        hasThrowDelayFinished = false;
        hasStoppedRolling = false;
        dieIndex = _dieIndex;
        float randomVarience = UnityEngine.Random.Range(0.8f, 1.2f);
        rb.AddForce(_throwDirection * _force * randomVarience, ForceMode.Impulse);

        float rollX = UnityEngine.Random.Range(0f, 1f);
        float rollY = UnityEngine.Random.Range(0f, 1f);
        float rollZ = UnityEngine.Random.Range(0f, 1f);
        rb.AddTorque(new Vector3(rollX, rollY, rollZ) * (_torque + randomVarience));

        StartCoroutine(ThrowDelay());
    }
    private IEnumerator ThrowDelay()
    {
        yield return new WaitForSeconds(throwDelay);
        hasThrowDelayFinished = true;
    }
}
