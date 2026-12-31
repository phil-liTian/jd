using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ClientMessage
{
    /// <summary>
    /// 消息推送配置
    /// </summary>
    public class MessageConfigService
    {
        #region GetInstance
        private static Lazy<MessageConfigService> _lazy = new Lazy<MessageConfigService>(() => { return new MessageConfigService(); });
        public static MessageConfigService GetInstance => _lazy.Value;
        private MessageConfigService() { }
        #endregion

        private static MessageConfigRepository messageConfigRep => MongoDB.Repository.RepositoryContainer.Resolve<MessageConfigRepository>();


        /// <summary>
        /// 获取消息推送配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="messageType"></param>
        /// <returns></returns>
        public MessageConfigItem GetMessageConfig(long mallId, ClientMessageType messageType)
        {
            var config = messageConfigRep.GetByMallId(mallId);
            return config?.Configs?.FirstOrDefault(x => x.MessageType == messageType)??null;
        }

        /// <summary>
        /// 获取商场 消息推送配置
        /// </summary>
        /// <param name="mallIds"></param>
        /// <returns></returns>
        public List<MessageConfig> GetConfigs(List<long> mallIds) {
            return messageConfigRep.GetList(x => mallIds.Contains(x.MallId) && x.Status == Mallcoo.Lib.Enum.Status.Normal);
        }

    }
}
