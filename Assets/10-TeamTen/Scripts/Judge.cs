using System;
using TeamTen;
using UnityEngine;
using UnityEngine.Audio;

namespace TeamTen
{
    public class Judge : MonoBehaviour
    {
        public Conductor conductor;
        [SerializeField] private Metronome metronome;

        // Score metrics
        public float inputOffset = 0f; // latency compensation for judging
        private float scoreFactor = 1f;
        private bool inputPressed = false;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            Debug.Assert(metronome != null, "Metronome not found!");
            if (metronome == null) return;
            Begin();
        }

        public void Begin()
        {

        }

        // Update is called once per frame
        void Update()
        {
            checkKeyPressed();
        }

        public double GetBeatScore()
        {
            // Score = time of input (song.position) / correct time
            // correct time = metronome.lastBeat + conductor.secPerBeat;
            // beatmap index = correct time - offset / secPerBeat

            double timeOfInput = conductor.songPosition - inputOffset;
            double beatIndex = Math.Round(timeOfInput / conductor.secPerBeat);
            double closestBeat = beatIndex * conductor.secPerBeat;
            double absError = Math.Abs(timeOfInput - closestBeat);

            return 1 - absError / (conductor.secPerBeat / 2);
        }

        public void checkKeyPressed() {
            if (Input.GetButtonDown("Space"))
            {
                if (!inputPressed)
                {
                    GetBeatScore();
                    Debug.Log("Space pressed!");
                } 
                else
                {
                    inputPressed = true;
                }
            }
            else
            {
                inputPressed = false;
            }
        }

    }
}

