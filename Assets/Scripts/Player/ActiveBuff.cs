using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    public class ActiveBuff
    {
        public StatsBuff Buff;
        public float Duration;
        public Queue<float> EndTimes = new ();
        
        public int Stacks => EndTimes.Count;
        public bool IsPermanent => Duration <= 0f;
        public float Remaining => IsPermanent ? 0f : Mathf.Max(EndTimes.Peek() - Time.time, 0f);
    }
}