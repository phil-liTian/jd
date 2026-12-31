using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.Activity;
using Mc.Custom.Util;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using Mc.MallCardHelper.Entity;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class ActivityController : BaseApiController
    {
        private static PointExchangeService peService => new PointExchangeService();
        private static ActivityService activityService => new ActivityService();

        #region 长风大悦城
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> PostCFDYCmember(CFDYCMemberRequest request, int _type=3)
        {
            var result = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel();
            var mc = JsonConvert.DeserializeObject<JObject>(request.McSetting);
            var idNo = mc.Value<string>("IDNum");
            if (idNo != "" && !MatchData.IsValidIDNum(idNo))
            {
                result.Code = 0;
                result.Message = "请输入正确的身份证 ";
                return result;
            }

            //有会员卡则修改会员
            var mallcard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest { UserID = UID, MallID = request.MallID });
            if (mallcard.Code == 1)
            {
                if (!string.IsNullOrWhiteSpace(mallcard.Data.CardNo))
                {
                    UserPostRequestV2 reqPUser = new UserPostRequestV2()
                    {
                        UserPostCModel = new UserPostCModel()
                        {
                            ID = UID,
                            MallID = request.MallID,
                            BusinessSourceID = request.BusinessSourceID,
                            BusinessSourceData = request.BusinessSourceData
                        },
                        UserInfo = request.McSetting
                    };
                    //修改会员信息
                    var edit = await ClientUser.Service.Client.APIClient.GetInstance.PostUserAsync(reqPUser);
                    if (edit.Code != 1)
                    {
                        result.Code = edit.Code;
                        result.Message = edit.Message;
                        return result;
                    }
                    else
                    {
                        result.Code = edit.Code;
                        result.Message = edit.Message;
                        return result;
                    }
                }
                result.Code = 1;
                return result;
            }
            else
            {
                MallCardPostRequestV2 reqPMC = new MallCardPostRequestV2()
                {
                    UserInfo = request.McSetting,
                    MallCardPostCModel = new MallCardPostCModel()
                    {
                        UID = UID,
                        MallID = request.MallID,
                        Mobile = request.Mobile,
                        DataSource = (Mc.Mall.Enum.DataSource)_type,
                        BusinessSourceID = request.BusinessSourceID,
                        BusinessSourceData = request.BusinessSourceData
                    }
                };

                var resUser = await ClientUser.Service.Client.APIClient.GetInstance.PostMallCardAsync(reqPMC);
                result.Code = resUser.Code;
                result.Message = resUser.Message;
                return result;
            }
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetCFDYCmember(CFDYCMemberRequest request, int _type = 3)
        {
            Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string> res = new Service.ContractModel.ResponseModel<string>();
            Result<MemberMallCard> mallcard = null;
            if (!string.IsNullOrWhiteSpace(request.Mobile))
                mallcard = await Task.Factory.StartNew(() =>MallCardOutSideHelper.QueryUser(request.MallID, QueryType.Mobile, request.Mobile)).ConfigureAwait(false);

            if (mallcard != null && mallcard.m == 1)
            {
                res.Data = JsonConvert.SerializeObject(mallcard.d);
                return res;
            }

            res.Code = 0;
            return res;
        }
        #endregion

        #region SKP
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<int>> QueryArranging(ArrangingQueryRequest request)
        {
            var result = await peService.QueryArranging(request.MallID, request.NO);
            return result;
        }
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<int>> QueueCountWait(ArrangingQueryRequest request)
        {
            var result = await peService.QueueCountWait(request.MallID, request.NO);
            return result;
        }
        #endregion

        #region 优客
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> UpdatePassword(UpdatePasswordRequest request)
        {
            var result = await activityService.UpdatePasswordBSYK(request.MallID, request.NewPwd, request.OldPwd, UID);
            return result;
        }

        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> UpdatePasswordByVCode(UpdatePasswordRequest request)
        {
            var result = await activityService.UpdatePasswordBSYKByVCode(request.MallID, request.Mobile, request.NewPwd, request.VCode);
            return result;
        }
        #endregion

        #region 齐百大
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<BonusDetails>> GetBonusList(GetList request)
        {
            var result = await activityService.GetList(request);
            return result;
        }
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<BonusDetails>> GetSaleList(GetList request)
        {
            var result = await activityService.GetList(request, 2);
            return result;
        }
        #endregion

        #region 上海环球港
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> PostSHHQGmember(SHHQGMemberRequest request, int _type)
        {
            var result = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>() { Code = 1 };
            var mc = JsonConvert.DeserializeObject<JObject>(request.McSetting);

            var mallcard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest { UserID = UID, MallID = request.MallID });
            if (mallcard.Code == 1)
            {
                //完善会员
                if (!string.IsNullOrWhiteSpace(mallcard.Data.CardNo))
                {
                    UserPostRequestV2 reqPUser = new UserPostRequestV2()
                    {
                        UserPostCModel = new UserPostCModel()
                        {
                            ID = UID,
                            MallID = request.MallID,
                            BusinessSourceID = request.BusinessSourceID,
                            BusinessSourceData = request.BusinessSourceData
                        },
                        UserInfo = request.McSetting
                    };

                    //修改会员信息
                    var edit = await ClientUser.Service.Client.APIClient.GetInstance.PostUserAsync(reqPUser);
                    if (edit.Code != 1)
                    {
                        result.Code = edit.Code;
                        result.Message = edit.Message;
                        return result;
                    }
                }

                var name = mc.Value<string>("UserName");
                var birthday = mc.Value<string>("Birthday");

                if (!(string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(birthday)))
                {
                    var bonusResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
                    {
                        Bonus = 200,
                        BonusAction = ClientUser.Enum.BonusAction.PersonInfo,
                        BonusTime = DateTime.Now,
                        CreatorID = UID,
                        Creator = mallcard.Data.Mobile,
                        MallID = request.MallID,
                        Reason = "完善会员",
                        UserID = UID,
                        Cost = 0,
                        Pwd = string.Empty,
                        RefID = UID.ToString()
                    });
                    if (bonusResult.Code != 1 && bonusResult.Code != 3)
                    {
                        result.Code = 0;
                        result.Message = bonusResult.Message;
                        return result;
                    }
                    else if (bonusResult.Code == 1)
                    {
                        result.Data = true;
                    }
                    else if (bonusResult.Code == 3)
                    {
                        result.Data = false;
                    }
                }

                return result;
            }
            result.Code = 0;
            result.Message = mallcard.Message;
            return result;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetSHHQGmember(SHHQGMemberRequest request, int _type)
        {
            Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string> res = new Service.ContractModel.ResponseModel<string>();
            Result<MemberMallCard> mallcard = null;
            if (!string.IsNullOrWhiteSpace(request.Mobile))
                mallcard = await Task.Factory.StartNew(() =>MallCardOutSideHelper.QueryUser(request.MallID, QueryType.Mobile, request.Mobile)).ConfigureAwait(false);

            if (mallcard != null && mallcard.m == 1)
            {
                res.Data = JsonConvert.SerializeObject(mallcard.d);
                return res;
            }

            res.Code = mallcard.m;
            res.Message = mallcard._e;
            return res;
        }
        #endregion

        #region 静安大悦城
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetMembergrade(CommonRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>();
            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            var result = await Task.Factory.StartNew(() =>MallCardOutSideHelper.AnyMallCard(request.MallID, "GetMembergrade", new List<string> { mallCardRes.Data.RefID })).ConfigureAwait(false);
            if (result.m != 1)
            {
                res.Code = 0;
                res.Message = result._e;
                return res;
            }

            res.Data = result.d;
            return res;
        }


        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> GetMallCard(GetMallCardRequest request)
        {
            request.UID = UID;

            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>();

            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest { MallID = request.MallID, UID = UID });
            if (userRes.Code != 1)
            {
                res.Code = 0;
                res.Message = userRes.Message;
                return res;
            }

            res.Data = userRes.Data.NickName;

            return res;
        }
        #endregion

        #region 钜宝汇
        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> QueryECardList(CommonRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>();

            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            var result = await Task.Factory.StartNew(() =>MallCardOutSideHelper.Any(request.MallID, "QueryECardList", new List<string> { mallCardRes.Data.RefID })).ConfigureAwait(false);
            if (result.m != 1 || !result.d.IsSuccess)
            {
                res.Code = 0;
                res.Message = !string.IsNullOrWhiteSpace(result._e) ? result._e : result.d.ExceptionMessage;
                return res;
            }

            res.Data = result.d.Response;

            return res;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> QueryECardDetail(QueryECardDetailRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>();

            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            var result = await Task.Factory.StartNew(() =>MallCardOutSideHelper.Any(request.MallID, "QueryECardDetail", new List<string> { request.GiftType })).ConfigureAwait(false);
            if (result.m != 1 || !result.d.IsSuccess)
            {
                res.Code = 0;
                res.Message = !string.IsNullOrWhiteSpace(result._e) ? result._e : result.d.ExceptionMessage;
                return res;
            }

            res.Data = result.d.Response;

            return res;
        }

        [HttpPost]
        [CheckUserToken]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>> QueryECouponList(CommonRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<string>();

            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);


            //mallCardRes.Data.RefID = "1060004455";

            var req = new MVip.Contract.Param.AnyParam { MallID = request.MallID, Method = "GetVipTicketList", Args = new List<string> { mallCardRes.Data.RefID } };
            var result = await Task.Factory.StartNew(() =>MallCardOutSideHelper.AnyMallCard(req)).ConfigureAwait(false);
            if (result.Code != 1)
            {
                res.Code = 0;
                res.Message = result.Message;
                return res;
            }

            res.Data = result.Data;

            return res;
        }
        #endregion
    }
}
