using System;

namespace Mallcoo.Aliyun.OnsMq.Core.Config
{
    public class PropertyKeyConst
    {
        /**
         * 消费模式，包括集群模式、广播模式
        */
        public const String MessageModel = "MessageModel";

        /**
         * Producer的标识
         */
        public const String ProducerId = "ProducerId";

        /**
         * Consumer的标识
         */
        public const String ConsumerId = "ConsumerId";

        /**
         * AccessKey, 用于标识、校验用户身份
         */
        public const String AccessKey = "AccessKey";

        /**
         * SecretKey, 用于标识、校验用户身份
         */
        public const String SecretKey = "SecretKey";

        /**
         * 使用STS时，需要配置STS Token, 详情参考https://help.aliyun.com/document_detail/28788.html
         */
        public const String SecurityToken = "SecurityToken";

        /**
         * 消息发送超时时间，如果服务端在配置的对应时间内未ACK，则发送客户端认为该消息发送失败。
         */
        public const String SendMsgTimeoutMillis = "SendMsgTimeoutMillis";

        /**
         * 消息队列服务接入点
         */
        public const String ONSAddr = "ONSAddr";

        /**
         * Name Server地址
         */
        public const String NAMESRV_ADDR = "NAMESRV_ADDR";

        /**
         * 消费线程数量
         */
        public const String ConsumeThreadNums = "ConsumeThreadNums";

        /**
         * 设置客户端接入来源，默认ALIYUN
         */
        public const String OnsChannel = "OnsChannel";

        /**
         * 消息类型，可配置为NOTIFY、METAQ
         */
        public const String MQType = "MQType";

        /**
         * 是否启动vip channel
         */
        public const String isVipChannelEnabled = "isVipChannelEnabled";

        /**
         * 顺序消息消费失败进行重试前的等待时间 单位(毫秒)
         */
        public const String SuspendTimeMillis = "suspendTimeMillis";

        /**
         * 消息消费失败时的最大重试次数
         */
        public const String MaxReconsumeTimes = "maxReconsumeTimes";

        /**
         * 设置每条消息消费的最大超时时间,超过这个时间,这条消息将会被视为消费失败,等下次重新投递再次消费. 每个业务需要设置一个合理的值. 单位(分钟)
         */
        public const String ConsumeTimeout = "consumeTimeout";

        /**
         * 设置事务消息的第一次回查延迟时间
         */
        public const String CheckImmunityTimeInSeconds = "CheckImmunityTimeInSeconds";

        /**
         * 是否每次请求都带上最新的订阅关系
         */
        public const String PostSubscriptionWhenPull = "PostSubscriptionWhenPull";

        /**
         * BatchConsumer每次批量消费的最大消息数量, 默认值为1, 允许自定义范围为[1, 32], 实际消费数量可能小于该值.
         */
        public const String ConsumeMessageBatchMaxSize = "ConsumeMessageBatchMaxSize";

        /**
         * Consumer允许在客户端中缓存的最大消息数量，默认值为5000，设置过大可能会引起客户端OOM，取值范围为[100, 50000]
         * <p>
         * 考虑到批量拉取，实际最大缓存量会少量超过限定值
         * <p>
         * 该限制在客户端级别生效，限定额会平均分配到订阅的Topic上，比如限制为1000条，订阅2个Topic，每个Topic将限制缓存500条
         */
        public const String MaxCachedMessageAmount = "maxCachedMessageAmount";

        /**
         * Consumer允许在客户端中缓存的最大消息容量，默认值为512 MiB，设置过大可能会引起客户端OOM，取值范围为[16, 2048]
         * <p>
         * 考虑到批量拉取，实际最大缓存量会少量超过限定值
         * <p>
         * 该限制在客户端级别生效，限定额会平均分配到订阅的Topic上，比如限制为1000MiB，订阅2个Topic，每个Topic将限制缓存500MiB
         */
        public const String MaxCachedMessageSizeInMiB = "maxCachedMessageSizeInMiB";

        /**
         * 设置实例名，注意：如果在一个进程中将多个Producer或者是多个Consumer设置相同的InstanceName，底层会共享连接。
         */
        public const String InstanceName = "InstanceName";

        /**
         * MQ消息轨迹开关
         */
        public const String MsgTraceSwitch = "MsgTraceSwitch";

        /**
         * Mqtt消息序列ID
         */
        public const String MqttMessageId = "mqttMessageId";

        /**
         * Mqtt消息
         */
        public const String MqttMessage = "mqttMessage";

        /**
         * Mqtt消息保留关键字
         */
        public const String MqttPublishRetain = "mqttRetain";

        /**
         * Mqtt消息保留关键字
         */
        public const String MqttPublishDubFlag = "mqttPublishDubFlag";

        /**
         * Mqtt的二级Topic，是父Topic下的子类
         */
        public const String MqttSecondTopic = "mqttSecondTopic";

        /**
         * Mqtt协议使用的每个客户端的唯一标识
         */
        public const String MqttClientId = "clientId";

        /**
         * Mqtt消息传输的数据可靠性级别
         */
        public const String MqttQOS = "qoslevel";
    }
}