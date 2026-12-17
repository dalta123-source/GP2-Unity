using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class InvisibleItem : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    public void Collect()
    {
        Destroy(gameObject);
    }
}
