using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.TaskService.PromotionTask
{
    public static class ProcessHelper
    {
        public static int _initTime = 0;
        public static int _processId = 0;
        public static int _serverIP = 0;

        public static int _runId = 0;

        static ProcessHelper()
        {
            try
            {
                DateTime now = DateTime.Now;
                _initTime = now.Hour * 60 * 60 + now.Minute * 60 + now.Second;
                _processId = Process.GetCurrentProcess().Id;
                string hostname = Dns.GetHostName();//得到本机名   
                IPHostEntry localhost = Dns.GetHostEntry(hostname);
                IPAddress localaddr = localhost.AddressList[0];
                _serverIP = localaddr.GetHashCode();
                _runId = _serverIP + _processId + _initTime;
            }
            catch
            {
                Random r = new Random(DateTime.Now.Second);
                _runId = r.Next();
            }
        }

        public static int GetRunId()
        {
            return _runId;
        }
    }
}
