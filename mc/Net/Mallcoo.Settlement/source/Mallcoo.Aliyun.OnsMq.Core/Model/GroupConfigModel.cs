using System;
using System.Collections.Generic;
using System.Linq;
using Mallcoo.Aliyun.OnsMq.Core.SDK;

namespace Mallcoo.Aliyun.OnsMq.Core.Model
{
    /// <summary>
    /// mq组信息配置
    /// </summary>
    public class GroupConfigModel
    {
        private readonly OnsClient onsClient;

        private GroupConfigModel()
        {
        }

        public GroupConfigModel(OnsClient onsClient)
        {
            this.onsClient = onsClient;
        }

        /// <summary>
        /// 1:生产者组
        /// 2：消费者组
        /// </summary>
        public int Type { get; set; } = 1;

        /// <summary>
        /// 组id 生产者组id或者消费者组id
        /// </summary>
        public string GroupId { get; set; }

        /// <summary>
        /// 生产者可以向多个topic/tag 发送消息
        /// 消费者可以也订阅多个topic/tag
        /// key      :    topic
        /// value    :    tag
        /// </summary>
        public Dictionary<string, string> Topics { get; set; }

        public ONSFactoryProperty GetFactoryProperty()
        {
            ONSFactoryProperty factoryInfo = new ONSFactoryProperty();
            factoryInfo.setFactoryProperty(ONSFactoryProperty.AccessKey, onsClient.AccessKey);
            factoryInfo.setFactoryProperty(ONSFactoryProperty.SecretKey, onsClient.SecretKey);
            if (!string.IsNullOrWhiteSpace(onsClient.NameSrvAddr))
            {
                factoryInfo.setFactoryProperty(ONSFactoryProperty.NAMESRV_ADDR, onsClient.NameSrvAddr);
            }


            //Console.WriteLine(factoryInfo.getNameSrvDomain());
            if (Type == 1) factoryInfo.setFactoryProperty(ONSFactoryProperty.ProducerId, GroupId);
            else if (Type == 2) factoryInfo.setFactoryProperty(ONSFactoryProperty.ConsumerId, GroupId);


            return factoryInfo;
        }
    }
}