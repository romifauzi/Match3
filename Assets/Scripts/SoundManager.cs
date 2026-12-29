using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Romi.Match3System
{
    /// <summary>
    /// Simple test sound manager: listens to PuzzleManager.OnTileMoved and
    /// plays one clip per TileMoveType. Clips are loaded from
    /// Resources/Sounds/&lt;TileMoveType&gt;.wav, so no manual wiring is needed.
    /// Attach this component to any GameObject in the scene.
    /// </summary>
    public class SoundManager : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] float volume = 1f;

        AudioSource source;
        readonly Dictionary<TileMoveType, AudioClip> clips = new Dictionary<TileMoveType, AudioClip>();
        List<AudioClip> _currentPlayingClip = new();

        void Awake()
        {
            source = gameObject.AddComponent<AudioSource>();
            source.volume = volume;
            source.playOnAwake = false;

            foreach (TileMoveType type in System.Enum.GetValues(typeof(TileMoveType)))
            {
                AudioClip clip = Resources.Load<AudioClip>("Sounds/" + type);

                if (clip != null)
                    clips[type] = clip;
                else
                    Debug.LogWarning($"SoundManager: no clip found at Resources/Sounds/{type}");
            }
        }

        void OnEnable()
        {
            PuzzleManager.OnTileMoved += Play;
        }

        void OnDisable()
        {
            PuzzleManager.OnTileMoved -= Play;
        }

        void Play(TileMoveType type)
        {
            if (clips.TryGetValue(type, out var clip) && _currentPlayingClip.Contains(clip)) return;
            StartCoroutine(PlayCoroutine(clip));
        }

        IEnumerator PlayCoroutine(AudioClip clip)
        {
            source.PlayOneShot(clip);
            _currentPlayingClip.Add(clip);
            yield return new WaitUntil(() => !source.isPlaying);
            _currentPlayingClip.Remove(clip);
        }
    }
}