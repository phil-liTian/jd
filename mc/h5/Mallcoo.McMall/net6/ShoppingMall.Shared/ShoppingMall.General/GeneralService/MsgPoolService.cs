using ShoppingMall.Entity.MsgPool;
using ShoppingMall.Enum;
using ShoppingMall.Enum.other;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.General.GeneralRepository.MsgPool;
using ShoppingMall.Repository;

namespace ShoppingMall.General.GeneralService
{
    /// <summary>
    /// 消息池
    /// </summary>
    public class MsgPoolService
    {
        #region GetInstance
        private static Lazy<MsgPoolService> lazy = new Lazy<MsgPoolService>(() => { return new MsgPoolService(); });
        private MsgPoolService() { }
        public static MsgPoolService GetInstance => lazy.Value;
        #endregion

        #region 仓储

        private MsgSubConfigRepository MsgSubConfigRep => RepositoryContainer.Resolve<MsgSubConfigRepository>();
        private ProductSyncConfigRepository ProductSyncConfigRep => RepositoryContainer.Resolve<ProductSyncConfigRepository>();
        private MessageHistoryRepository MessageHistoryRep => RepositoryContainer.Resolve<MessageHistoryRepository>();
        private MessagePoolRepository MessagePoolRep => RepositoryContainer.Resolve<MessagePoolRepository>();

        private MessageRepository MessageRep => RepositoryContainer.Resolve<MessageRepository>();
        #endregion


        /// <summary>
        /// 可订阅 类型
        /// </summary>
        private List<ProductSource3TP> productSource3TPs = new List<ProductSource3TP>() {
            ProductSource3TP.ChengQuan,ProductSource3TP.JDJingXuan
        };

        /// <summary>
        /// 查看消息订阅配置
        /// </summary>
        /// <param name="productSource"></param>
        /// <returns></returns>
        private List<long> GetSubscribeMallID(ProductSource3TP productSource)
        {
            if (!productSource3TPs.Contains(productSource))
            {
                return new List<long>();
            }

            var mallIds = ProductSyncConfigRep.GetMallIDsBy3TP(productSource);
            if (mallIds.Count == 0)
            {
                return new List<long>();
            }
            return MsgSubConfigRep.IsSubscribe(mallIds, productSource);
        }

        /// <summary>
        /// 订单消息添加
        /// </summary>
        /// <param name="type"></param>
        /// <param name="keyId"></param>
        /// <param name="content"></param>
        /// <param name="productSource"></param>
        /// <param name="mallId"></param>
        public void AddOrderMsg(SubMessageType type, string keyId, string content, ProductSource3TP productSource, long mallId)
        {

            if (!productSource3TPs.Contains(productSource))
            {
                return;
            }
            var isSubscribe = MsgSubConfigRep.IsSubscribe(mallId, productSource);
            if (!isSubscribe)
            {
                return;
            }
            AddMsg(type, keyId, content, productSource, new List<long> { mallId });
        }

        /// <summary>
        /// 商品信息变更
        /// </summary>
        /// <param name="type"></param>
        /// <param name="keyId"></param>
        /// <param name="content"></param>
        /// <param name="productSource"></param>
        public void AddProductMsg(SubMessageType type, string keyId, string content, ProductSource3TP productSource) {

            if (!productSource3TPs.Contains(productSource))
            {
                return;
            }
            AddMsg(type, keyId, content, productSource);
        }

        /// <summary>
        /// 添加消息
        /// </summary>
        /// <param name="type"></param>
        /// <param name="keyId"></param>
        /// <param name="content"></param>
        /// <param name="mallIds"></param>
        public void AddMsg(SubMessageType type, string keyId, string content, ProductSource3TP productSource, List<long> mallIds = null)
        {
            if (mallIds == null || mallIds.Count == 0)
            {
                mallIds = GetSubscribeMallID(productSource);
            }

            if (mallIds.Count == 0) {
                return;
            }
            //添加消息池
            var msgPool = AddMsgPool(type, keyId, content);
            List<Message> messages = new List<Message>();
            foreach (var mallId in mallIds)
            {
                messages.Add(new Message(mallId, msgPool.ID, type));
            }

            MessageRep.InsertBatch(messages);
        }

        /// <summary>
        /// 添加消息池
        /// </summary>
        /// <param name="type"></param>
        /// <param name="keyId"></param>
        /// <param name="content"></param>
        private MessagePool AddMsgPool(SubMessageType type, string keyId, string content)
        {
            MessagePool msgPool = new MessagePool();
            msgPool.KeyID = keyId;
            msgPool.Content = content;
            msgPool.Type = type;
            MessagePoolRep.Insert(msgPool);
            return msgPool;
        }

        /// <summary>
        /// 添加消息历史记录
        /// </summary>
        /// <param name="msgList"></param>
        /// <param name="msgPoolList"></param>
        public async Task AddMsgHisory(List<Message> msgList, List<MessagePool> msgPoolList)
        {
            List<MessageHistory> msgHistoryList = new List<MessageHistory>();
            foreach (var msg in msgList)
            {
                MessagePool msgPool = msgPoolList.FirstOrDefault(x=>x.ID == msg.MsgPoolID);
                MessageHistory msgHistory = new MessageHistory();
                msgHistory.ID = msg.ID;
                msgHistory.MallID=msg.MallID;
                msgHistory.MsgPoolId=msg.MsgPoolID;
                msgHistory.Type=msg.Type;
                msgHistory.KeyID= msgPool.KeyID;
                msgHistory.Content= msgPool.Content;
                msgHistory.RequestCount= msg.RequestCount;
                msgHistory.LastRequestTime= msg.LastRequestTime;
                msgHistory.CreateTime=msg.CreateTime;
                msgHistory.UpdateTime=DateTime.Now;
                msgHistoryList.Add(msgHistory);
            }
           await MessageHistoryRep.InsertBatchAsync(msgHistoryList);
        }
    }
}
