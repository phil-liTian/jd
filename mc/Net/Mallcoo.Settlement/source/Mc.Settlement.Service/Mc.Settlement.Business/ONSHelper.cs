using Mallcoo.Aliyun.OnsMq.Core.Config;
using Mallcoo.Aliyun.OnsMq.Core.Model;
using Mallcoo.Aliyun.OnsMq.Core.SDK;
using Mallcoo.Aliyun.OnsMq.Core.Server;
using Mallcoo.Aliyun.OnsMq.Core.Server.BaseConsumer;
using Mallcoo.Aliyun.OnsMq.Core.Server.BaseProducer;
using Mc.Settlement.Business.Interface;
using Mc.Settlement.CheckTransaction;
using Mc.Settlement.Utils;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Settlement.Business
{
    public class ONSHelper
    {
        private BaseTranscationProducer _baseTranscationProducer;
        public GroupConfigModel config;
        public GroupConfigModel simpleconfig;
        public string topic = "Mallcoo_routine";
        public string tag = "settlement";

        private LocalTransactionServer _localTransactionServer;
        private ISettlementEnsure _settlementEnsure;
        private BaseConsumer myLocalTranscationConsumer;

        public ONSHelper(IOptions<ONSSetting> settings, LocalTransactionServer localTransactionServer, ISettlementEnsure settlementEnsure)
        {
            _localTransactionServer = localTransactionServer;
            OnsClient onsClient = new OnsClient()
            {
                AccessKey = settings.Value.AccessKey,
                SecretKey = settings.Value.SecretKey,
                NameSrvAddr = settings.Value.NameSrvAddr,
            };
            Console.WriteLine(onsClient.NameSrvAddr);
            config = new GroupConfigModel(onsClient);
            config.GroupId = settings.Value.GroupId;
            config.Topics = settings.Value.ConsumeTopic;
            //事务队列初始化生产者初始化
            _settlementEnsure = settlementEnsure;
        }
        /// <summary>
        /// 初始化生产者
        /// </summary>
        public void IniteProduce()
        {
            config.Type = 1;
            _baseTranscationProducer = new BaseTranscationProducer(config, _localTransactionServer);
        }
        /// <summary>
        /// 初始化消费者
        /// </summary>
        public void IniteConsume()
        {
            //事务队列消费者初始化
            config.Type = 2;
            myLocalTranscationConsumer = new BaseConsumer(config, _settlementEnsure.MallSettlementEnsure);
        }
        public string Produce(string topic, string tags, object msg)
        {
            try
            {
                var strmsg = Newtonsoft.Json.JsonConvert.SerializeObject(msg);
                Message message = new Message(topic, tags, strmsg);
                // 设置事务消息的第一次回查延迟时间
                message.putUserProperties(PropertyKeyConst.CheckImmunityTimeInSeconds, "10");
                var sendresult = _baseTranscationProducer.SendMessage(message);
                return sendresult.getMessageId();
            }
            catch (Exception ex)
            {
                return "";
            }

        }
    }
}
