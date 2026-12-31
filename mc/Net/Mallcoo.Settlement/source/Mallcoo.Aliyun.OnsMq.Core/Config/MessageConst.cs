using System;

namespace Mallcoo.Aliyun.OnsMq.Core.Config
{
    public class MessageConst
    {
        public const String PROPERTY_KEYS = "KEYS";
        public const String PROPERTY_TAGS = "TAGS";
        public const String PROPERTY_WAIT_STORE_MSG_OK = "WAIT";
        public const String PROPERTY_DELAY_TIME_LEVEL = "DELAY";
        public const String PROPERTY_RETRY_TOPIC = "RETRY_TOPIC";
        public const String PROPERTY_REAL_TOPIC = "REAL_TOPIC";
        public const String PROPERTY_REAL_QUEUE_ID = "REAL_QID";
        public const String PROPERTY_TRANSACTION_PREPARED = "TRAN_MSG";
        public const String PROPERTY_PRODUCER_GROUP = "PGROUP";
        public const String PROPERTY_MIN_OFFSET = "MIN_OFFSET";
        public const String PROPERTY_MAX_OFFSET = "MAX_OFFSET";
        public const String PROPERTY_BUYER_ID = "BUYER_ID";
        public const String PROPERTY_ORIGIN_MESSAGE_ID = "ORIGIN_MESSAGE_ID";
        public const String PROPERTY_TRANSFER_FLAG = "TRANSFER_FLAG";
        public const String PROPERTY_CORRECTION_FLAG = "CORRECTION_FLAG";
        public const String PROPERTY_MQ2_FLAG = "MQ2_FLAG";
        public const String PROPERTY_RECONSUME_TIME = "RECONSUME_TIME";
        public const String PROPERTY_MSG_REGION = "MSG_REGION";
        public const String PROPERTY_TRACE_SWITCH = "TRACE_ON";
        public const String PROPERTY_UNIQ_CLIENT_MESSAGE_ID_KEYIDX = "UNIQ_KEY";
        public const String PROPERTY_MAX_RECONSUME_TIMES = "MAX_RECONSUME_TIMES";
        public const String PROPERTY_CONSUME_START_TIMESTAMP = "CONSUME_START_TIME";
    }
}