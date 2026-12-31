using System.Collections.Generic;
using Mallcoo.Aliyun.OnsMq.Core.Model;

namespace Mallcoo.Aliyun.OnsMq.Core.Config
{
    /// <summary>
    /// 配置类
    /// </summary>
    public static class OnsConfig
    {
        /*阿里云mq 所有组件通用*/
        private static OnsClient OnsClient = new OnsClient
        {
            AccessKey = "LTAIBcbdRiqt3oKv",
            SecretKey = "lGeJf1Ig31WfIg157jAqPch7lNVKk4",
            NameSrvAddr = "112.124.141.191"
        };

        #region 普通消息

        /// <summary>
        /// 普通测试-生产者
        /// </summary>
        public static GroupConfigModel SimpleProducerConfig = new GroupConfigModel(OnsClient)
        {
            Type = 1, GroupId = "PID_bigdata_new", Topics = new Dictionary<string, string> {{"Mallcoo_mq_test", "*"}}
        };

        /// <summary>
        /// 普通测试-消费者
        /// </summary>
        public static GroupConfigModel SimpleConsumerConfig = new GroupConfigModel(OnsClient)
        {
            Type = 2, GroupId = "CID_bigdata_new", Topics = new Dictionary<string, string> {{"Mallcoo_mq_test", "*"}}
        };

        #endregion

        #region 定时/延时

        public static GroupConfigModel DefinitetimeProducerConfig = new GroupConfigModel(OnsClient)
        {
            Type = 1, GroupId = "PID_definitetime", Topics = new Dictionary<string, string>() {{"Mallcoo_definitetime", "*"}}
        };

        public static GroupConfigModel DefinitetimeConsumerConfig = new GroupConfigModel(OnsClient)
        {
            Type = 2, GroupId = "CID_definitetime", Topics = new Dictionary<string, string> {{"Mallcoo_definitetime", "*"}}
        };

        #endregion

        #region 分区顺序

        public static GroupConfigModel PartionProducerConfig = new GroupConfigModel(OnsClient)
        {
            Type = 1, GroupId = "PID_partition", Topics = new Dictionary<string, string> {{"Mallcoo_partition", "*"}}
        };

        public static GroupConfigModel PartitionConsumerConfig = new GroupConfigModel(OnsClient)
        {
            Type = 2, GroupId = "CID_partition", Topics = new Dictionary<string, string> {{"Mallcoo_partition", "*"}}
        };

        #endregion

        #region 全局顺序

        public static GroupConfigModel SequenceProducerConfig = new GroupConfigModel(OnsClient)
        {
            Type = 1, GroupId = "PID_sequence", Topics = new Dictionary<string, string> {{"Mallcoo_sequence", "*"}}
        };

        public static GroupConfigModel SequenceConsumerConfig = new GroupConfigModel(OnsClient)
        {
            Type = 2, GroupId = "CID_sequence", Topics = new Dictionary<string, string> {{"Mallcoo_sequence", "*"}}
        };

        #endregion

        #region 本地事务

        public static GroupConfigModel RoutineProducerConfig = new GroupConfigModel(OnsClient)
        {
            Type = 1, GroupId = "PID_routine", Topics = new Dictionary<string, string> {{"Mallcoo_routine", "test"}}
        };

        public static GroupConfigModel RoutineConsumerConfig = new GroupConfigModel(OnsClient)
        {
            Type = 2, GroupId = "CID_routine", Topics = new Dictionary<string, string> {{"Mallcoo_routine", "test"}}
        };

        #endregion
    }
}