using UnityEngine;

public class FadingAudio : MonoBehaviour
{
    public AudioSource sfx;
    public Transform player;
    public float maxDistance = 5f;
    private float distance;
    private float volume;
    // Update is called once per frame
    void Update()
    {
        distance = Vector3.Distance(player.position, transform.position);
        volume = Mathf.Clamp01(1 - (distance/maxDistance));

        sfx.volume = volume;
    }
}
