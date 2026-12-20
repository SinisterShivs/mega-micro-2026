using UnityEngine;

namespace TeamTen
{
    public class Conductor : MonoBehaviour
    {
        public float bpm = 100f;
        public float offset = 0f; // seconds of silence before first beat
        public float inputOffset = 0f; // latency compensation for judging
        public double secPerBeat { get; private set; } // determined from bpm
        public double songPosition { get; private set; } // the song position, set directly from corresponding variable on Audio object.

        double startDsp;
        /*
         * Starts the music, sets secPerBeat
         */
        public void Begin()
        {
            // setting secPerBeat, 60 because 60 seconds per minute
            secPerBeat = 60 / bpm;
            startDsp = AudioSettings.dspTime;
        }

        public void Update()
        {
            // to keep in sync with the audio, account for actual start time and offset
            songPosition = AudioSettings.dspTime - startDsp - offset;
        }
    }
}
