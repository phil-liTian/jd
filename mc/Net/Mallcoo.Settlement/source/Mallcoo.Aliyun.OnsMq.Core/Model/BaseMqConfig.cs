namespace Mallcoo.Aliyun.OnsMq.Core.Model
{
    /// <summary>
    /// MQ配置文件
    /// </summary>
    public class BaseMqConfig
    {
        /// <summary>
        /// 生产者配置文件
        /// </summary>
        public GroupConfigModel ProducerConfig { get; set; }

        /// <summary>
        /// 消费者配置文件
        /// </summary>
        public GroupConfigModel ConsumerConfig { get; set; }
    }
}