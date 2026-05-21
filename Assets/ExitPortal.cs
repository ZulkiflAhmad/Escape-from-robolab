using UnityEngine;

public class ExitPortal : MonoBehaviour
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
            if (gm.collectedKeys >= gm.totalKeys)
            {
                gm.WinGame();
            }
            else
            {
                gm.FailGame();
            }
        }
    }
}