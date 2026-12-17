using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class GhostItem : MonoBehaviour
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
