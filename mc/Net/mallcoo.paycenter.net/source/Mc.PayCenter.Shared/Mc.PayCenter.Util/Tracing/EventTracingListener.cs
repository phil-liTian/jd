using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Util.Tracing
{
    public class EventTracingListener : TextWriterTraceListener
    {
        public override void Close() { }
        public EventTracingListener() : base(new LogWriter())
        {

        }
        public EventTracingListener(bool useErrorStream) : base(useErrorStream ? new LogWriter() : new LogWriter())
        {
        }
    }

    /// <summary>
    /// 不直接写入文件，通过部分条件写入
    /// </summary>
    public class LogWriter : TextWriter
    {
        private static Log log =new Log("LogWriter");
        public override Encoding Encoding => Encoding.UTF8;
        public override void Write(string value)
        {
            log.Info(value);
        }

        public override void WriteLine(string value)
        {
            Write(value);
        }
    }
}
