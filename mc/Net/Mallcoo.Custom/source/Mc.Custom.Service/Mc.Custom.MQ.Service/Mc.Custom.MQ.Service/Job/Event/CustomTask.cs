using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

//namespace Mc.Custom.MQ.Service.Job.Event
//{
//    public class CustomTask
//    {
//        public CustomTask(Action action)
//        {
//            CancellationTokenSource _cancelSource = new CancellationTokenSource();
//            CancellationToken _cancelToken = _cancelSource.Token;
//            ManualResetEvent _resetEvent = new ManualResetEvent(true);
//            task = new Task(() =>
//            {
//                action();

//                _resetEvent.WaitOne();
//            }, _cancelToken);
//        }
//        public Task task { get; set; }

//    }
//}
