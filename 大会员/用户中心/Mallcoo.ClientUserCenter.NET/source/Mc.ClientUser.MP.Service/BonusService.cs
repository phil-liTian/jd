using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using MongoDB.Driver;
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

        /// <summary>
        /// 按卡号或手机号核对可积分会员。逻辑与客服台网页 CheckUserBonusAdd 一致。
        /// </summary>
        public static async Task<CheckUserBonusAddResponse> CheckUserBonusAdd(CheckUserBonusAddRequest request)
        {
            var res = new CheckUserBonusAddResponse();
            if (request == null || request.MallID <= 0 || string.IsNullOrEmpty(request.CardNoMobile))
            {
                res.Code = -1;
                res.Message = "该会员卡号/手机号不存在";
                return res;
            }

            try
            {
                var cardNoMobile = request.CardNoMobile;
                var mallId = request.MallID;
                var mall = await RepositoryContainer.Resolve<MallRepo>().GetAsync(t => t.ID == mallId && t.Status == Mc.Mall.Enum.Status.Normal);
                if (mall == null)
                {
                    res.Code = -1;
                    res.Message = "商场不存在或已冻结";
                    return res;
                }

                var isMobile = true;
                var mallCardRepo = RepositoryContainer.Resolve<MallCardRepo>();
                var mallCard = await mallCardRepo.GetAsync(t => t.MallID == mallId && t.Mobile == cardNoMobile && t.Status == Mc.Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: ReadPreference.PrimaryPreferred);
                if (mallCard == null)
                {
                    mallCard = await mallCardRepo.GetAsync(t => t.MallID == mallId && t.CardNo == cardNoMobile && t.Status == Mc.Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: ReadPreference.PrimaryPreferred);
                }

                if (mallCard == null)
                {
                    var userBusinessPool = await RepositoryContainer.Resolve<UserBusinessPoolRepo>().GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == BusinessType.MemberPool || t.BusinessType == BusinessType.MemberBonusPool) && t.Status == Mc.Mall.Enum.Status.Normal);
                    if (userBusinessPool != null && userBusinessPool.IDList != null && userBusinessPool.IDList.Count > 0)
                    {
                        List<long> listMallID = userBusinessPool.IDList;
                        mallCard = await mallCardRepo.GetAsync(t => listMallID.Contains(t.MallID) && t.Mobile == cardNoMobile && t.Status == Mc.Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: ReadPreference.PrimaryPreferred);
                        if (mallCard == null)
                        {
                            isMobile = false;
                            mallCard = await mallCardRepo.GetAsync(t => listMallID.Contains(t.MallID) && t.CardNo == cardNoMobile && t.Status == Mc.Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: ReadPreference.PrimaryPreferred);
                        }
                    }
                }

                if (mallCard == null)
                {
                    res.Code = -1;
                    res.Message = "该会员卡号/手机号不存在";
                    return res;
                }

                if (mallCard.MallID != mallId)
                {
                    var mcRequest = new MallCardGetRequest()
                    {
                        MallID = mallId,
                        IsDynamicCode = false
                    };
                    if (isMobile)
                    {
                        mcRequest.Mobile = cardNoMobile;
                    }
                    else
                    {
                        mcRequest.CardNO = cardNoMobile;
                    }

                    var mcRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mcRequest);
                    if (mcRes.Code != CodeEnum.Success.GetValue() || mcRes.Data == null)
                    {
                        res.Code = -1;
                        res.Message = "该会员卡号/手机号不存在";
                        return res;
                    }

                    mallCard.ID = mcRes.Data.ID;
                    mallCard.Bonus = mcRes.Data.Bonus;
                    mallCard.UID = mcRes.Data.UID;
                    mallCard.CardTitle = mcRes.Data.CardTitle;
                    mallCard.Mobile = mcRes.Data.Mobile;
                    mallCard.CardNo = mcRes.Data.CardNo;
                    mallCard.CreateTime = mcRes.Data.CreateTime;
                    mallCard.ApplyTime = mcRes.Data.ApplyTime;
                    mallCard.MallID = mcRes.Data.MallID;
                }

                var userInfo = await RepositoryContainer.Resolve<UserInfoRepo>().GetAsync(t => t.UID == mallCard.UID, readPreference: ReadPreference.PrimaryPreferred);
                res.Data = new CheckUserBonusAddData
                {
                    CardID = mallCard.ID,
                    Bonus = Math.Round(mallCard.Bonus, 3, MidpointRounding.AwayFromZero),
                    UserID = mallCard.UID,
                    CardTitle = mallCard.CardTitle,
                    Mobile = mallCard.Mobile,
                    MallCardID = mallCard.ID,
                    CardNo = mallCard.CardNo,
                    CreateTime = mallCard.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    ApplyTime = mallCard.ApplyTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    MallID = mallCard.MallID,
                    UserName = userInfo != null ? userInfo.UserName : ""
                };
                return res;
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
                return res;
            }
        }

    }
}
