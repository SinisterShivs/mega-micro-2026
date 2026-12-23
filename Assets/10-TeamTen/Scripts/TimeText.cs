using System.ComponentModel.Design.Serialization;
using TMPro;
using UnityEngine;

namespace TeamTen
{
    public class TimeText : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI tmp;
        [SerializeField] private Conductor con;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            tmp.text = "0.000";
        }

        // Update is called once per frame
        void Update()
        {
            tmp.text = $"Time: {Mathf.Round((float) con.songPosition * 10000f) * 0.0001f}";
        }
    }

}
