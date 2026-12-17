using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(Rigidbody))]
public class ImpactSound : MonoBehaviour
{
    [SerializeField] AudioClip[] clips;
    [SerializeField] AudioMixerGroup soundGroup;
    [SerializeField] float minSpeed = 0.6f;
    [SerializeField] float maxSpeed = 5f;
    [SerializeField] float cooldown = 0.12f;

    float lastTime = -1f;

    void OnCollisionEnter(Collision collision)
    {
        if (clips == null || clips.Length == 0) return;
        float speed = collision.relativeVelocity.magnitude;
        if (speed < minSpeed || Time.time - lastTime < cooldown) return;
        lastTime = Time.time;

        float volume = Mathf.InverseLerp(minSpeed, maxSpeed, speed);
        var clip = clips[Random.Range(0, clips.Length)];
        SoundFX.Play(clip, collision.GetContact(0).point, soundGroup, Mathf.Lerp(0.25f, 1f, volume), Random.Range(0.9f, 1.15f));
    }
}
