using System.Collections;
using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    public float stopDuration = 2f;
    public bool triggerOnce = true;

    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggerOnce && hasTriggered) return;

        Car car = other.GetComponentInParent<Car>();
        if (car != null)
        {
            hasTriggered = true;
            StartCoroutine(StopCarRoutine(car));
        }
    }

    private IEnumerator StopCarRoutine(Car car)
    {
        float originalSpeed = car.moveSpeed;
        car.moveSpeed = 0f;

        yield return new WaitForSeconds(stopDuration);

        if (car != null)
        {
            car.moveSpeed = originalSpeed;
        }
    }
}
