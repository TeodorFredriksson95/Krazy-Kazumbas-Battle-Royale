using Unity.Netcode;
using UnityEngine;

public class NetworkTransformTest : NetworkBehaviour
{

    void Update()
    {
        if (IsServer)
        {
            float theta = Time.frameCount / 10.0f;
            transform.position = new Vector2((float)Mathf.Cos(theta), (float)Mathf.Sin(theta));
        }
    }
}
