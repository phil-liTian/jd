using MongoDB.Driver;
using ShoppingMall.Task.Repository;
using ShoppingMall.Task.Repository.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class BonusReturnService
    {
        /// <summary>
        /// 每条任务最多处理次数
        /// </summary>
        private static int ExcuteCount = 2;

        /// <summary>
        /// 每次处理的任务条数
        /// </summary>
        static int _pageSize = 30;


        #region 仓储
        private static BonusReturnTaskRepository bonusReturnRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<BonusReturnTaskRepository>();
            }
        }

        private static CustomOrderRepository customOrderRep => MongoDB.Repository.RepositoryContainer.Resolve<CustomOrderRepository>();
        #endregion

        /// <summary>
        /// 以下 商场退积分接口走Crm3.0接口 
        /// </summary>
        private static List<long> MallIds = new List<long>
        {
            10365,
            12317,
            12450
        };

        public static void ReturnBonusJob()
        {

            var brList = bonusReturnRepo.GetList(filterExp: x => x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ExcuteCount < ExcuteCount, limit: _pageSize);
            if (brList == null || brList.Count == 0)
            {
                return;
            }
            foreach (var br in brList)
            {
                if (MallIds.Contains(br.MallID))
                {

                    ReturnBonus3(br);
                    continue;
                }
                ReturnBonus(br);

            }
        }

        /// <summary>
        /// 退积分老接口
        /// </summary>
        /// <param name="br"></param>
        private static void ReturnBonus(Entity.BonusReturnTask br)
        {
            if (br.Bonus <= 0)
            {
                ReturnBonusSuccess(br.ID, "", "");
                return;
            }
            var request = new Mc.ClientUser.Service.ContractModel.BonusPostRequest()
            {
                Bonus = br.Bonus,
                BonusAction = (Mc.ClientUser.Enum.BonusAction)br.BonusAction,
                BonusTime = br.BonusTime,
                MallID = br.MallID,
                Reason = br.Reason,
                RefID = br.IdentityID,
                UserID = br.UserID
            };
            var response = Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonus(request);
            var requestStr = Newtonsoft.Json.JsonConvert.SerializeObject(request);
            var responseStr = Newtonsoft.Json.JsonConvert.SerializeObject(response);
            //直接操作成功或已经操作成功过的Code都算成功（因为有订单号）
            if (response.Code == 1 || response.Code == 3)
            {
                ReturnBonusSuccess(br.ID, requestStr, responseStr);
            }
            else
            {
                ReturnBonusFail(br.ID, requestStr, responseStr);
            }
        }

        /// <summary>
        /// 退积分3.0接口
        /// </summary>
        /// <param name="br"></param>
        private static void ReturnBonus3(Entity.BonusReturnTask br)
        {
            if (br.Bonus <= 0) {
                ReturnBonusSuccess(br.ID, "", "");
                return;
            }
            var request = new Mc.ClientUser.Service.ContractModel.ModifyVipBonusRevokeRequest()
            {
                Bonus = br.Bonus,
                BonusAction = Mc.ClientUser.Enum.BonusAction.Product_Redu,
                MallID = br.MallID,
                UserID = br.UserID,
                RefID = br.OrderTradeNo,
                BusinessSourceID = 3,
                RollBackRefID = br.IdentityID,
            };
            var response = Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusRevoke(request);
            var requestStr = Newtonsoft.Json.JsonConvert.SerializeObject(request);
            var responseStr = Newtonsoft.Json.JsonConvert.SerializeObject(response);
            //直接操作成功或已经操作成功过的Code都算成功（因为有订单号）
            if (response.Code == 1 || response.Code == 1008)
            {
                ReturnBonusSuccess(br.ID, requestStr, responseStr);
            }
            else
            {
                ReturnBonusFail(br.ID, requestStr, responseStr);
            }
        }

        /// <summary>
        /// 积分退还结果成功处理
        /// </summary>
        /// <param name="brID"></param>
        /// <param name="request"></param>
        /// <param name="response"></param>
        /// <returns></returns>
        private static void ReturnBonusSuccess(string brID, string request, string response)
        {
            bonusReturnRepo.UpdateOne(x => x.ID == brID, BonusReturnTaskRepository.Update.Set(x => x.Request, request).Set(x => x.Response, response).
                Set(x => x.IsProcess, true).Set(x => x.UpdateTime, DateTime.Now)
                .Set(x => x.Status, Mallcoo.Lib.Enum.Status.Deleted).Inc(x => x.ExcuteCount, 1));
        }

        /// <summary>
        /// 积分退还结果失败处理
        /// </summary>
        /// <param name="brID"></param>
        /// <param name="request"></param>
        /// <param name="response"></param>
        /// <returns></returns>
        private static void ReturnBonusFail(string brID, string request, string response)
        {
            bonusReturnRepo.UpdateOne(x => x.ID == brID, BonusReturnTaskRepository.Update.Set(x => x.Request, request)
                .Set(x => x.Response, response).
                Set(x => x.UpdateTime, DateTime.Now).Inc(x => x.ExcuteCount, 1));
        }
    }
}
