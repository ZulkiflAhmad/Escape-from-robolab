using UnityEngine;

public class GroundTest : MonoBehaviour
{
    CharacterController cc;

    void Start()
    {
        cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        Debug.Log("Grounded: " + cc.isGrounded);
    }
}