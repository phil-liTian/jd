using Mc.Promotion.TaskCore.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.TaskCore.Service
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
        #region 仓储与构造
        private BonusReturnRepo bonusReturnRepo;
        public BonusReturnTaskService(BonusReturnRepo bonusReturnRepo)
        {
            this.bonusReturnRepo = bonusReturnRepo;
        }
        #endregion

        public async Task Execute()
        {
            var brList = await bonusReturnRepo.GetPageList(executeCount:ExcuteCount,pageSize:_pageSize);
            if (brList == null || brList.Count == 0)
            {
                return;
            }
            foreach (var br in brList)
            {
                var request = new ClientUser.Service.ContractModel.BonusPostRequest()
                {
                    Bonus = br.Bonus,
                    BonusAction = (ClientUser.Enum.BonusAction)br.BonusAction,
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
                if (response.Code == 1)
                {
                    await bonusReturnRepo.ReturnBonusSuccess(br.ID, requestStr, responseStr);
                }
                else
                {
                    await bonusReturnRepo.ReturnBonusFail(br.ID, requestStr, responseStr);
                }
            }
        }
    }
}
