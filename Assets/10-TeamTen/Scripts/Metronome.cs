using TeamTen;
using UnityEngine;

namespace TeamTen
{
    public class Metronome : MonoBehaviour
    {
        public Conductor conductor;
        public AudioClip clickSound;
        private AudioSource audioSource;

        [SerializeField] private Judge judge;

        public double lastBeat;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            lastBeat = 0.0f;

            // create audio source
            audioSource =  Managers.AudioManager.CreateAudioSource();
            Debug.Assert(audioSource != null, "Failed to create audioSource!");
            if (audioSource == null) return;

            // link clickSound to audioSource
            audioSource.clip = clickSound;
            audioSource.loop = false;
        }

        // Update is called once per frame
        void Update()
        {
            if (conductor == null || audioSource == null) return;

            // avoid infinute playing
            if (conductor.secPerBeat <= 0) return;

            if (conductor.songPosition >= lastBeat + conductor.secPerBeat)
            {
                // play sound
                audioSource.Play();

                lastBeat += conductor.secPerBeat;

            }


        }
    }
}
