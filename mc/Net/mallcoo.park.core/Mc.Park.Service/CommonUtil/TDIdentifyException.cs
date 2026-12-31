using Confluent.Kafka;
using Microsoft.AspNetCore.SignalR.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service
{
    public class TDIdentifyException : Exception
    {
        public int Score { get; set; }

        public string Result { get; set; }

        public TDIdentifyException(int code, string result)
        {
            Score = code;
            Result = result;
        }
    }
}
