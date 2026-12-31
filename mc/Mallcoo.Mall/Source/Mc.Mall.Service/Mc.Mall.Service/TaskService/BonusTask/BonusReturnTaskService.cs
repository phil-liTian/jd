using Mc.Mall.Entity;
using Mc.Mall.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.TaskService.BonusTask
{
    /// <summary>
    /// 用户积分退还
    /// </summary>
    public class BonusReturnTaskService
    {
        /// <summary>
        /// 每条任务最多处理次数
        /// </summary>
        private static int ExcuteCount = 2;

        /// <summary>
        /// 每次处理的任务条数
        /// </summary>
        static int _pageSize = 100;

        #region 仓储
        private static BonusReturnRepo bonusReturnRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<BonusReturnRepo>();
            }
        }
        #endregion

        public static async Task ReturnBonusJob()
        {
            var brList = await bonusReturnRepo.GetListAsync(filterExp: x => x.Status == Enum.Status.Normal && x.ExcuteCount < ExcuteCount
            , limit: _pageSize);
            if (brList == null || brList.Count == 0)
            {
                return;
            }
            foreach (var br in brList)
            {
                var request = new ClientUser.Service.ContractModel.BonusPostRequest()
                {
                    Bonus = br.Bonus,
                    BonusAction = (Mc.ClientUser.Enum.BonusAction)br.BonusAction,
                    BonusTime = br.BonusTime,
                    MallID = br.MallID,
                    Reason = br.Reason,
                    RefID = br.IdentityID,
                    UserID = br.UserID
                };
                var response = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(request);
                var requestStr = Newtonsoft.Json.JsonConvert.SerializeObject(request);
                var responseStr = Newtonsoft.Json.JsonConvert.SerializeObject(response);
                //直接操作成功或已经操作成功过的Code都算成功（因为有订单号）
                if (response.Code == 1 || response.Code == 3)
                {
                    await ReturnBonusSuccess(br.ID, requestStr, responseStr);
                }
                else
                {
                    await ReturnBonusFail(br.ID, requestStr, responseStr);
                }
            }
        }

        /// <summary>
        /// 积分退还结果成功处理
        /// </summary>
        /// <param name="brID"></param>
        /// <param name="request"></param>
        /// <param name="response"></param>
        /// <returns></returns>
        private static async Task ReturnBonusSuccess(string brID, string request, string response)
        {
            await bonusReturnRepo.UpdateOneAsync(x => x.ID == brID, BonusReturnRepo.Update.Set(x => x.Request, request).Set(x => x.Response, response).
                Set(x => x.IsProcess, true).Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Status, Enum.Status.Deleted).Inc(x => x.ExcuteCount, 1));
        }

        /// <summary>
        /// 积分退还结果失败处理
        /// </summary>
        /// <param name="brID"></param>
        /// <param name="request"></param>
        /// <param name="response"></param>
        /// <returns></returns>
        private static async Task ReturnBonusFail(string brID, string request, string response)
        {
            await bonusReturnRepo.UpdateOneAsync(x => x.ID == brID, BonusReturnRepo.Update.Set(x => x.Request, request).Set(x => x.Response, response).
                Set(x => x.UpdateTime, DateTime.Now).Inc(x => x.ExcuteCount, 1));
        }
    }
}
