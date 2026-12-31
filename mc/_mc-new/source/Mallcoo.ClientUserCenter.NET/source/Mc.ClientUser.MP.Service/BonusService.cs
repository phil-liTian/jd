using Mc.ClientUser.Repository;
using MongoDB.Repository;
using Mc.Mall.Code;
using Mc.ClientUser.Enum;
using Mc.MPUserIdentity.ContractModel;
using ResponseModel = Mc.ClientUser.Service.ContractModel.ResponseModel;
using Mc.ClientUser.MP.Service.Util;
using Mc.ClientUser.Service.ContractModel.MPAPI;

namespace Mc.ClientUser.MP.Service
{
    /// <summary>
    /// 积分接口
    /// </summary>
    public static class BonusService
    {
        #region 仓储 
        
        private static AutoIncrementedRepo autoIncrementedRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AutoIncrementedRepo>();
            }
        }

        private static OperationLogRepo operationLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<OperationLogRepo>();
            }
        }

        #endregion

        #region 调整积分

        /// <summary>
        /// 调整积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> DoUserBonusAdd(DoUserBonusAddRequest request, CMSUserSModel currentCMSUser)
        {
            ResponseModel res = new ResponseModel();
            if (request == null || request.MallID == 0 || request.UserID == 0 || request.Bonus == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            if (request.BonusTime > DateTime.MinValue && request.BonusTime > DateTime.Now)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = "积分时间不能大于当前时间";
                return res;
            }

            if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(request.MallID, currentCMSUser))
            {
                res.Code = CodeEnum.Error.GetValue();
                res.Message = "没有权限";
                return res;
            }

            var incid = await autoIncrementedRepo.GetIncValue(request.MallID, "BonusHistoryUser_Manual", "RefID");

            request.CreateTime = request.CreateTime == null ? DateTime.Now : request.CreateTime;

            Mc.ClientUser.Service.ContractModel.BonusPostRequest bonusPostRequest = new Mc.ClientUser.Service.ContractModel.BonusPostRequest()
            {
                Bonus = request.Bonus,
                BonusAction = BonusAction.Manual,//默认手工调整
                Reason = request.Desc,
                KfDesc = request.KfDesc,
                UserID = request.UserID,
                MallID = request.MallID,
                RefID = incid.ToString(),
                BonusTime = request.BonusTime,
                Creator = currentCMSUser.Name,
                CreatorID = currentCMSUser.ID,
                BusinessSourceID = 204
            };

            var response = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(bonusPostRequest);
            if (response.Code == 1)
            {
                object oldomcc = Newtonsoft.Json.JsonConvert.SerializeObject(request);
                await operationLogRepo.AddLog(request.MallID, currentCMSUser.ID, currentCMSUser.Name, "BonusHistoryUser", 1, "", oldomcc);
            }
            else
            {
                res.Code = CodeEnum.Error.GetValue();
                res.Message = "积分操作失败，" + response.Message;
                return res;
            }

            return res;
        }

        #endregion

    }
}
