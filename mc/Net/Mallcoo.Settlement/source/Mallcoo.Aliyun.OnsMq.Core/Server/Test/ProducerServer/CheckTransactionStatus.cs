using System;

namespace Mallcoo.Aliyun.OnsMq.Core.Server.Test.ProducerServer
{
    public class CheckTransactionStatus
    {
        private static Boolean status;

        public static Boolean Status
        {
            get => status;
            set => status = value;
        }
    }
}