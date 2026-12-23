using UnityEngine;

namespace TeamTen
{
    // conductor always runs first
    [DefaultExecutionOrder(-100)]
    public class Conductor : MonoBehaviour
    {
        public float targetBpm = 120f;
        [SerializeField] private float offset = 0.5f; // seconds of silence before first beat
        public float inputOffset = 0f; // latency compensation for judging
        public double secPerBeat { get; private set; } // determined from bpm
        public double songPosition { get; private set; } // the song position, set directly from corresponding variable on Audio object.

        double startDsp; // the time when the song start
        bool running; // has song begin?

        [Header("Audio")]
        [SerializeField] private AudioClip songAC;
        [SerializeField] private float songBpm = 120f;
        private AudioSource songAS;

        // Start() so that other objects have time to set up as well.
        public void Start()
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
            secPerBeat = 60.0 / targetBpm;

            // remember when the song starts
            // +0.1 bc play scheduled time needs to be in future.
            startDsp = AudioSettings.dspTime + 0.1;

            // set song properties only if there is data for it
            if (songAS != null && songAC != null && songBpm >= 0f)
            {
                songAS.clip = songAC;
                songAS.loop = false;
                songAS.pitch = targetBpm / songBpm;
                songAS.PlayScheduled(startDsp);
            }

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
