using ShoppingMall.Entity;
using ShoppingMall.Entity.ShopMessage;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using SmsHelper;
using System.Runtime.InteropServices;

namespace ShoppingMall.Task.OrderService
{
    public class MessageRemindSendService
    {
        #region 仓储
        private static ShopMessageConfigRepository shopMessageConfigRep
        {
            get
            {
                return RepositoryContainer.Resolve<ShopMessageConfigRepository>();
            }
        }
        private static ShopMessageSendTaskRepository shopMessageSendTaskRep
        {
            get
            {
                return RepositoryContainer.Resolve<ShopMessageSendTaskRepository>();
            }
        }
        #endregion
        /// <summary>
        /// 每次处理的任务条数
        /// </summary>
        static int _pageSize = 10;
        public static void SendMessageJob()
        {
            var taskList = shopMessageSendTaskRep.GetList(limit: _pageSize);
            if (taskList == null || taskList.Count <= 0) { return; }

            var orderIds = taskList.Select(x => x.OrderId).ToList();
            List<Order> orders = new List<Order>();
            using (UnitOfWork work = new UnitOfWork())
            {
                orders = work.OrderRep.GetReadOnlyDbSet().AsNoTracking().Where(x => orderIds.Contains(x.ID)).ToList();
            }

            foreach (var item in taskList)
            {
                try
                {
                    var order = orders.FirstOrDefault(x => x.ID == item.OrderId);
                    ShopMessageConfig shopMessageConfig = null;
                    if (order != null && order.SourceMallID > 0)
                    {
                        shopMessageConfig = shopMessageConfigRep.GetInfoByShopId(order.SourceMallID, order.SourceShopID);
                    }
                    else
                    {
                        shopMessageConfig = shopMessageConfigRep.GetInfoByShopId(item.MallID, item.ShopID);
                    }
                    if (shopMessageConfig == null) { continue; }

                    if (item.MessageType == MessageType.Order && shopMessageConfig.IsRemind)
                    {
                        SendOrderMsg(shopMessageConfig);
                    }
                    else if (item.MessageType == MessageType.ReturnOrder && shopMessageConfig.IsReturnRemind)
                    {
                        SendReturnOrderMsg(shopMessageConfig);
                    }
                    else if (item.MessageType == MessageType.WaitSend && shopMessageConfig.IsWaitSendRemind)
                    {
                        SendWaitSendMsg(shopMessageConfig);
                    }
                }
                catch (Exception ex)
                {
                    continue;//异常的短信不做处理，直接删除
                }
            }
            shopMessageSendTaskRep.Delet(taskList.Select(o => o.ID).ToList());
        }

        private static void SendOrderMsg(ShopMessageConfig config)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(config.Phone))
                {
                    return;
                }
                var phoneList = config.Phone.Split(';');
                foreach (string phone in phoneList)
                {
                    if (string.IsNullOrWhiteSpace(phone)) { continue; }
                    try
                    {
                        SendMsg(config.MallID, config.SmsTemplate, phone);
                        //Loger.GetInstance.LogInfo($"商户端短信下单提醒{config.MallID}:{phone}", Loger.GetInstance.GetTraceId());
                    }
                    catch (Exception ex)
                    {
                        Loger.GetInstance.LogError($"商户端短信下单提醒{config.MallID}:{phone}-{ex.Message}", Loger.GetInstance.GetTraceId());
                        continue;
                    }
                }

            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError($"商户端短信下单提醒有误{config.MallID}:{config.ReturnRemindPhone}-{ex.Message}", Loger.GetInstance.GetTraceId());
                return;
            }
        }

        private static void SendReturnOrderMsg(ShopMessageConfig config)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(config.ReturnRemindPhone))
                {
                    return;
                }
                var phoneList = config.ReturnRemindPhone.Split(';');
                foreach (string phone in phoneList)
                {
                    if (string.IsNullOrWhiteSpace(phone)) { continue; }
                    try
                    {
                        SendMsg(config.MallID, config.ReturnSmsTemplate, phone);
                        //Loger.GetInstance.LogInfo($"商户端短信退单提醒{config.MallID}:{phone}", Loger.GetInstance.GetTraceId());
                    }
                    catch (Exception ex)
                    {
                        Loger.GetInstance.LogError($"商户端短信退单提醒{config.MallID}:{phone}-{ex.Message}", Loger.GetInstance.GetTraceId());
                    }

                }
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError($"商户端短信退单提醒有误{config.MallID}:{config.ReturnRemindPhone}-{ex.Message}", Loger.GetInstance.GetTraceId());
                return;
            }
        }

        private static void SendWaitSendMsg(ShopMessageConfig config)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(config.WaitSendRemindPhone))
                {
                    return;
                }
                var phoneList = config.WaitSendRemindPhone.Split(';');
                foreach (string phone in phoneList)
                {
                    if (string.IsNullOrWhiteSpace(phone)) { continue; }
                    try
                    {
                        SendMsg(config.MallID, config.WaitSendSmsTemplate, phone);
                        //Loger.GetInstance.LogInfo($"商户端短信待发货提醒{config.MallID}:{phone}", Loger.GetInstance.GetTraceId());
                    }
                    catch (Exception ex)
                    {
                        Loger.GetInstance.LogError($"商户端短信待发货提醒{config.MallID}:{phone}-{ex.Message}", Loger.GetInstance.GetTraceId());
                    }

                }
            }
            catch (Exception ex)
            {
                Loger.GetInstance.LogError($"商户端短信待发货提醒有误{config.MallID}:{config.WaitSendRemindPhone}-{ex.Message}", Loger.GetInstance.GetTraceId());
                return;
            }
        }

        /// <summary>
        /// 如果是阿里的账号 需要走营销短信，临时处理
        /// </summary>
        private static long[] aliMall = new long[] { 11577 };
        private static void SendMsg(long mallId, string Message, string mobile)
        {
            if (aliMall.Contains(mallId))
            {
                SmsOutSideHelper.MultipleSend(new SmsHelper.Entity.SmsEx
                {
                    MallID = mallId,
                    Message = Message,
                    Mobiles = new List<string>() { mobile }
                });
            }
            else
            {
                SmsOutSideHelper.SingleSend(new SmsHelper.Entity.Sms
                {
                    MallID = mallId,
                    Mobile = mobile,
                    Message = Message,
                    SmsSendType = SmsHelper.SmsSendType.Content
                });
            }
        }
    }
}
