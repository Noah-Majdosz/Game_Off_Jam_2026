using UnityEngine;

public class FadingAudio : MonoBehaviour
{
    public AudioSource sfx;
    public Transform player;
    public float maxDistance = 5f;
    private float distance;
    private float volume;
    private float maxVolume;
    public float setMaxVolume = 0.15f;
    // Update is called once per frame

    void Start()
    {
        maxVolume = setMaxVolume;
    }
    void Update()
    {
        distance = Vector3.Distance(player.position, transform.position);
        volume = Mathf.Clamp01(1 - (distance/maxDistance));
        if (volume > maxVolume)
        {
            volume = maxVolume;
        }

        sfx.volume = volume;
    }
}
