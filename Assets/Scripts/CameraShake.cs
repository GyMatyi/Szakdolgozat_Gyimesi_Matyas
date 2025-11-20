using Cinemachine;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    #region Singleton
    public static CameraShake instance;
    [SerializeField] public CinemachineVirtualCamera vCam;
    private float shakeTime;

    private void Awake()
    {
        if (instance == null) {
            instance = this;
        }
        else {
            Destroy(this);
        }
        
    }
    #endregion

    void Update()
    {
        

        if (shakeTime > 0f) {
            shakeTime -= Time.deltaTime;
        }

        if (shakeTime < 0f) {
            CinemachineBasicMultiChannelPerlin perlin = vCam.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
            perlin.m_AmplitudeGain = 0f;
        }
        
    }

    public void Shake(float intensity, float duration) {
        shakeTime = duration;
        CinemachineBasicMultiChannelPerlin perlin = vCam.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
        perlin.m_AmplitudeGain = intensity; 

    }
}
