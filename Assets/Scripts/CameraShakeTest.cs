using UnityEngine;
using Unity.Cinemachine;

public class CameraShakeTest : MonoBehaviour
{
    private CinemachineImpulseSource impulse;

    void Start()
    {
        impulse = GetComponent<CinemachineImpulseSource>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            impulse.GenerateImpulse();
        }
    }
}
