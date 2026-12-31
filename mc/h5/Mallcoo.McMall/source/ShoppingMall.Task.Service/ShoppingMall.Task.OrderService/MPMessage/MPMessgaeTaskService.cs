using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.JDSend;
using ShoppingMall.Task.OrderService.MPMessage.SDK;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Config;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.Task.OrderService
{
    public class MPMessgaeTaskService
    {
        #region GetInstance
        private static Lazy<MPMessgaeTaskService> _instance = new Lazy<MPMessgaeTaskService>(() => new MPMessgaeTaskService());
        public static MPMessgaeTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        private static MPMessageTaskRepository mpMessageTaskRep => RepositoryContainer.Resolve<MPMessageTaskRepository>();

        private static ShopBaseConfigRepository shopBaseConfigRep => RepositoryContainer.Resolve<ShopBaseConfigRepository>();
        #endregion

        /// <summary>
        /// 每次查询数据条数
        /// </summary>
        private static int _limit = 500;

        public void SendMPMessage()
        {
            var list = mpMessageTaskRep.GetList(o => o.Status == Mallcoo.Lib.Enum.Status.Normal,limit: _limit);
            var shopIds = list.Select(o => o.ShopID).Distinct().ToList();
            
            var dic = shopBaseConfigRep.GetListByShopIds(shopIds).ToDictionary(o=>o.ShopID,o=>o);
            foreach (var item in dic)
            {
                if (item.Value.MgMessageType == Enum.other.MgMessageType.All) {
                    item.Value.UserIds = SendMgMessageHepler.GetUserIds(item.Value);
                }
            }
            if (list.Count == 0)
            {
                Loger.GetInstance.LogInfo("MPMessgaeTaskService:list count is 0");
                return;
            }
            var serviceList = SendMgMessageFactory.GetService();
            foreach (var item in list)
            {
                SendMgMessageFactory.SendMgMessage(item, dic.ContainsKey(item.ShopID) ? dic[item.ShopID]?.UserIds?.ToList():null, serviceList);
            }
        }




    }
}
