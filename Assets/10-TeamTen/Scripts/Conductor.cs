using UnityEngine;
using UnityEngine.Audio;

namespace TeamTen
{
    // conductor always runs first
    [DefaultExecutionOrder(-100)]
    public class Conductor : MonoBehaviour
    {
        public float bpm = 100f;
        public float offset = 0f; // seconds of silence before first beat
        public float inputOffset = 0f; // latency compensation for judging
        public double secPerBeat { get; private set; } // determined from bpm
        public double songPosition { get; private set; } // the song position, set directly from corresponding variable on Audio object.

        double startDsp; // the time when the song start
        bool running; // has song begin?

        [Header("Audio")]
        [SerializeField] private AudioClip songAC;
        private AudioSource songAS;

        public void Awake()
        {
            // Setup for song playback
            songAS = Managers.AudioManager.CreateAudioSource();
            Debug.Assert(songAS != null, "Failed to create audioSource!");
            if (songAS == null) return;
            songAS.clip = songAC;
            songAS.loop = false;
            Begin();
        }

        /*
         * Starts the music, sets secPerBeat
         */
        public void Begin()
        {
            // setting secPerBeat, 60 because 60 seconds per minute
            secPerBeat = 60.0 / bpm;

            // remember when the song starts
            startDsp = AudioSettings.dspTime;

            //Play the song
            songAS.Play();

            running = true;
        }

        public void Update()
        {
            if (!running) return;

            // to keep in sync with the audio, account for actual start time and offset
            songPosition = AudioSettings.dspTime - startDsp - offset;
        }
    }
}
