using UnityEngine;

namespace TeamTen
{
    public class NutPath : MonoBehaviour
    {
        [SerializeField] private Conductor conductor;
        [SerializeField] private TextAsset beatmapJson;
        private BeatmapData data;

        [Header("Bouncing")]
        [SerializeField] private Transform[] bounceLocation; // bounce locations
        [SerializeField, Min(0.01f)] private float beatsPerHop = 1f; // how many beat each hop takes


        [Header("Motion")]
        [SerializeField] private float arcHeight = 2f;
        [SerializeField] private float spinPerHop = 360f; // degrees

        private Vector3[] landPos; // world position of landing
        private float[] landBeat; // beat to arrive on
        private int cursor; // index of the landing we're flying toward

        void LateUpdate()
        {
            if (conductor.secPerBeat <= 0 || bounceLocation == null || bounceLocation.Length < 2) return;

            // song position in hops (2.4 = 40% through the third hop)
            double hopPos = conductor.songPosition / conductor.secPerBeat / beatsPerHop;

            // before the song starts (songPosition is negative): wait on the first point
            if (hopPos < 0)
            {
                transform.position = bounceLocation[0].position;
                return;
            }

            int hop = (int)hopPos;           // whole hops completed
            float t = (float)(hopPos - hop); // progress inside this hop, 0 to 1

            // out of hops: rest on the last point
            if (hop >= bounceLocation.Length - 1)
            {
                transform.position = bounceLocation[bounceLocation.Length - 1].position;
                return;
            }

            // this hop connects bounceLocation[hop] to bounceLocation[hop + 1]
            Vector3 pos = Vector3.Lerp(bounceLocation[hop].position, bounceLocation[hop + 1].position, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * arcHeight;
            transform.position = pos;

            // spin continuously across hops
            transform.rotation = Quaternion.Euler(0, 0, (float)(hopPos * spinPerHop));
        }
    }
}

