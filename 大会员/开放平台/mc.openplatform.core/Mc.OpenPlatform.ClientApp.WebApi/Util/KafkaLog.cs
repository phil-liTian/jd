using Raven.Message.Kafka.Abstract;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.WebApi.Util
{
    public class KafkaLog : ILog
    {
        public void Debug(string format, params object[] pars)
        {
            string log = string.Format(format, pars);
            //Console.WriteLine("debug:" + log);
        }

        public void Error(Exception ex)
        {
            //Console.WriteLine(ex.ToString());
        }

        public void Error(string format, params object[] pars)
        {
            string log = string.Format(format, pars);
            //Console.WriteLine("error:" + log);
        }

        public void Info(string format, params object[] pars)
        {
            string log = string.Format(format, pars);
            //Console.WriteLine("info:" + log);
        }
    }
}
