using UnityEngine;
using UnityEngine.Audio;

public class RandomAmbientSound : MonoBehaviour
{
    [SerializeField] AudioClip[] clips;
    [SerializeField] AudioMixerGroup soundGroup;
    [SerializeField, Range(0f, 1f)] float volume = 0.7f;
    [SerializeField] float minDelay = 8f;
    [SerializeField] float maxDelay = 20f;
    [Tooltip("Il suono parte da un punto a caso entro questo raggio.")]
    [SerializeField] float radius = 15f;

    float nextTime;

    void Start() => nextTime = Time.time + Random.Range(minDelay, maxDelay);

    void Update()
    {
        if (Time.time < nextTime || clips == null || clips.Length == 0) return;
        nextTime = Time.time + Random.Range(minDelay, maxDelay);
        Vector2 r = Random.insideUnitCircle * radius;
        Vector3 pos = transform.position + new Vector3(r.x, 0f, r.y);
        SoundFX.Play(clips[Random.Range(0, clips.Length)], pos, soundGroup, volume, Random.Range(0.95f, 1.05f));
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.5f, 0.8f, 1f, 0.4f);
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
