using System.Collections;
using UnityEngine;

namespace TeamTen
{
    public class Manager : MonoBehaviour
    {
        [SerializeField] private Conductor _conductor;
        [SerializeField] private Metronome _metronome;
        [SerializeField] private Judge _judge;

        private float audioWaitTime = 1f;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            StartGame();
        }

        public void StartGame()
        {
            _metronome.Begin();
            StartCoroutine(PlayAudio());
        }

        IEnumerator PlayAudio()
        {
            _conductor.Begin();
            yield return new WaitForSeconds(Mathf.Ceil((float) _conductor.clipLength / _conductor.playbackSpeed) + audioWaitTime);
            StopGame();
        }


        // Update is called once per frame
        void Update()
        {

        }

        public void StopGame()
        {
            _metronome.StopSound();
            Debug.Log("Game set!");
        }
    }

}
