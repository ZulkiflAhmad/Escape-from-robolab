using UnityEngine;

public class KeyCollect : MonoBehaviour
{
    private GameManager gm;

    void Start()
    {
        gm = FindFirstObjectByType<GameManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gm.CollectKey();
            Destroy(gameObject);
        }
    }
}