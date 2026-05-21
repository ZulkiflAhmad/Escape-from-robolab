using UnityEngine;

public class PortalGlow : MonoBehaviour
{
    public Light glowLight;
    public float min = 1f;
    public float max = 3f;
    public float speed = 2f;

    void Update()
    {
        if (glowLight != null)
        {
            glowLight.intensity = Mathf.Lerp(min, max, Mathf.PingPong(Time.time * speed, 1));
        }
    }
}