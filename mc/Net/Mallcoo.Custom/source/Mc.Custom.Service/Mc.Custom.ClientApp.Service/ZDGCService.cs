using Mc.ClientUser.Enum;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.BIAPIClient.ContractModel;
using Mc.Custom.ClientApp.Repository.BI;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.Service.ContractModel.ZDGC;
using Mc.Custom.Entity.Coupons;
using Mc.Custom.Entity.MallcooOpenPlatform;
using Mc.Custom.Entity.ZDGC;
using Mc.Custom.WeiXin.ContractModels;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.MallCardHelper;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 置地广场
    /// </summary>
    public class ZDGCService
    {

        private static BIRequestConfigRepo biRequestConfigRepo => RepositoryContainer.Resolve<BIRequestConfigRepo>();

        private static MLong_CustomRepostory<CustomerManager> customerManagerRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<CustomerManager>>();

        private static MLong_CustomRepostory<CustomerManagerForMemberCoupon> customerManagerForMemberCouponRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<CustomerManagerForMemberCoupon>>();

        private static MLong_CustomRepostory<ConsumeCouponInfo> consumeCouponInfoRepository => RepositoryContainer.Resolve<MLong_CustomRepostory<ConsumeCouponInfo>>();


        /// <summary>
        /// 获取短信验证码
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel> GetCode(SendCodeRequest request)
        {
            if (request == null)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "参数异常"
                };
            }
            var sendSMSCodeReq = new ClientUser.Service.ContractModel.SendSMSCodeRequest() { MallID = request.Mallid, Mobile = request.Mobile, SMSType = SMSType.BindMobile, Scene = MobileType.RealNameAuth };
            var sendSMSCodeRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.SendSMSCodeAsync(sendSMSCodeReq);
            if (sendSMSCodeRes.Code != 1)
            {
                return new ContractModel.ResponseModel { Code = sendSMSCodeRes.Code, Message = sendSMSCodeRes.Message };
            }
            return new ContractModel.ResponseModel() { };
        }

        /// <summary>
        /// 判断是否业主认证过
        /// </summary>
        public static async Task<ContractModel.ResponseModel<bool>> CheckOwner(BaseMallIdRequest request, long UID)
        {
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.Mallid,
                UserID = UID
            });
            if (cardRes.Code != 1)
            {
                return new ResponseModel<bool>()
                {
                    Code = cardRes.Code,
                    Message = cardRes.Message,
                };
            }
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.Mallid,
                UID = UID
            });
            if (userRes.Code != 1)
            {
                return new ResponseModel<bool>()
                {
                    Code = cardRes.Code,
                    Message = cardRes.Message,
                };
            }
            return new ResponseModel<bool>()
            {
                Data = !string.IsNullOrEmpty(userRes.Data.Remark20)
            };
        }

        /// <summary>
        /// 绑定
        /// </summary>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<OwnerUser>> BindOwner(BindOwnerRequest request, long UID, bool checkVCode = true)
        {
            var ownerUser = new OwnerUser();
            #region 验证验证码
            if (checkVCode)
            {
                var verSMSCodeReq = new ClientUser.Service.ContractModel.VerSMSCodeRequest() { MallID = request.Mallid, Mobile = request.Mobile, SMSType = SMSType.BindMobile, Scene = MobileType.RealNameAuth, VCode = request.Code };
                var verSMSCodeRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.VerSMSCodeAsync(verSMSCodeReq);
                if (verSMSCodeRes.Code != 1)
                {
                    return new ResponseModel<OwnerUser> { Code = 0, Message = verSMSCodeRes.Message };
                }
            }
            #endregion 
            #region  验证是否是会员
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.Mallid,
                UserID = UID
            });
            if (cardRes.Code != 1)
            {
                return new ResponseModel<OwnerUser>()
                {
                    Code = cardRes.Code,
                    Message = cardRes.Message,
                };
            }
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.Mallid,
                UID = UID
            });
            if (userRes.Code != 1)
            {
                return new ResponseModel<OwnerUser>()
                {
                    Code = userRes.Code,
                    Message = userRes.Message,
                };
            }
            ownerUser = new OwnerUser()
            {
                UserName = string.IsNullOrEmpty(userRes.Data.UserName) ? userRes.Data.NickName : userRes.Data.UserName,
                CardTitle = cardRes.Data.CardTitle
            };
            #endregion
            //无需验证 短信验证码， 直接获取会员手机号
            if (checkVCode ==  false)
            {
                request.Mobile = cardRes.Data.Mobile;
            }

            #region  调用第三方接口
            var ownerStatusRes = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.Mallid == 10296 || request.Mallid == 10008 ? 10923 : request.Mallid,
                Method = "GetCustomerOwnerStatus",
                Args = new List<string> { request.Mobile }
            })).ConfigureAwait(false);
            if (ownerStatusRes.Code != 1)
            {
                return new ResponseModel<OwnerUser>()
                {
                    Code = ownerStatusRes.Code,
                    Message = ownerStatusRes.Message,
                };
            }
            var ownerStatusData = Newtonsoft.Json.JsonConvert.DeserializeObject<OwnerData>(ownerStatusRes.Data);
            if (ownerStatusData.IsOwner == "0")
            {

                return new ResponseModel<OwnerUser>()
                {
                    Code = 0,
                    Message = "您还不是业主",
                };
            }
            #endregion

            #region 获取配置信息
            AuthOwnerConfigModel config = null;
            //获取配置
            var keyconfig = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest { MallID = request.Mallid, ConfigKey = "ZDGC_AuthOwner_Config" });
            if (keyconfig != null && keyconfig.Data != null)
            {
                config = Newtonsoft.Json.JsonConvert.DeserializeObject<AuthOwnerConfigModel>(keyconfig.Data.ConfigValue);
            }
            #endregion
            #region  更新用户数据
            #region remark19判断
            var remark19List = new List<string>();
            if (ownerStatusData.OwnerInfo != null && ownerStatusData.OwnerInfo.Count > 0)
            {
                foreach (var item in ownerStatusData.OwnerInfo)
                {
                    if (!string.IsNullOrEmpty(item.City))
                    {
                        remark19List.Add(item.City);
                    }
                    if (!string.IsNullOrEmpty(item.ProjName))
                    {
                        remark19List.Add(item.ProjName);
                    }
                }
            }
            remark19List.Add("仁恒业主");
            var remark19 = string.Join(",", remark19List.Distinct());
            #endregion
            #region 处理会员信息
            DateTime? birthday = null;
            var UpdateDic = new Dictionary<string, string>() { { "Remark19", remark19 }, { "Remark20", request.Mobile } };
            try { birthday = DateTime.Parse(ownerStatusData.Birthday); } catch (Exception) { }
            var userInfo = $"{{\"Remark19\":\"{remark19}\",\"Remark20\":\"{request.Mobile}\"";
            if (!string.IsNullOrEmpty(ownerStatusData.Gender))
            {
                userInfo += $",\"Gender\":\"{(ownerStatusData.Gender == "男" ? GenderType.Male : ownerStatusData.Gender == "女" ? GenderType.Female : GenderType.Unknown)}\"";
                UpdateDic.Add("Gender", (ownerStatusData.Gender == "男" ? GenderType.Male : ownerStatusData.Gender == "女" ? GenderType.Female : GenderType.Unknown).GetValue().ToString());
            }
            if (birthday != null)
            {
                userInfo += $",\"Birthday\":\"{birthday}\"";
            }
            if (!string.IsNullOrEmpty(ownerStatusData.Age))
            {
                try { userInfo += $",\"Age\":\"{int.Parse(ownerStatusData.Age)}\""; } catch (Exception) { }
            }
            userInfo += "}";
            #endregion
            //有卡 更新 卡等级，更新用户资料
            var userRequest = new ClientUser.Service.ContractModel.UserPostRequestV2()
            {
                UserInfo = userInfo,
                UserPostCModel = new ClientUser.Service.ContractModel.UserPostCModel()
                {
                    MallID = request.Mallid,
                    ID = UID,
                }
            };
            await Mc.ClientUser.Service.Client.APIClient.GetInstance.PostUserAsync(userRequest);
            #endregion
            #region 调整卡等级
            if (config != null && config.OwnerCardLevel != CardLevel.Level0 && cardRes.Data.CardLevel.GetValue() < config.OwnerCardLevel.GetValue() && config.OwnerCardTypeID != 0)
            {
                var updateCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UpdateMallCardAsync(new Mc.ClientUser.Service.ContractModel.UpdateMallCardRequest()
                {
                    MallID = request.Mallid,
                    UID = UID,
                    UpdateDic = new Dictionary<string, string>() { { "MemberCardConfigID", config.OwnerCardTypeID.ToString() } }
                });

                if (updateCardRes.Code == 1)
                {
                    ownerUser.CardTitle = config.OwnerCardName;
                }
            }
            #endregion 
            #region 发优惠
            if (config != null && config.PromotionID > 0)
            {
                #region 取优惠发券
                var promotionRes = await Mc.Promotion.Service.Client.APIClient.GetInstance.GetAsync(new Promotion.Service.ContractModel.PromotionRequest()
                {
                    MallID = request.Mallid,
                    ID = config.PromotionID
                });
                if (promotionRes.Code == 1 && promotionRes.Data != null && promotionRes.Data.RewardPlanList != null && promotionRes.Data.RewardPlanList.Count > 0)
                {
                    var plan = promotionRes.Data.RewardPlanList;
                    var userCouponList = new List<SendCoupon_UserInfo>();
                    foreach (var item in plan)
                    {
                        userCouponList.Add(new SendCoupon_UserInfo
                        {
                            Mobile = cardRes.Data.Mobile,
                            PICMID = item.RefID,
                            UserID = UID,
                            TraceID = Guid.NewGuid().ToString(),
                        });
                    }
                    await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam
                    {
                        MallID = request.Mallid,
                        ReceiveState = CouponCenter.Enum.ReceiveState.Receive,
                        ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Activity,
                        IsAllSuccess = true,
                        ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.WiXin,
                        UserList = userCouponList
                    });
                }
                #endregion
            }
            #endregion
            #region 执行更新用户数据和发优惠
            #endregion
            return new ResponseModel<OwnerUser>() { Data = ownerUser };
        }


        #region 仁恒置地客户经理券
        /// <summary>
        /// 仁恒置地券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> CustomerManagerForMemberCouponSync(BaseMallIdRequest request)
        {
            if(request.Mallid == 0)
            {
                request.Mallid = 10923;
            }
            var config = await biRequestConfigRepo.GetAsync(o => o.MallID == request.Mallid && o.APIKey == "CustomerManagerForMemberCoupon");
            if (config == null)
            {
                return new ResponseModel() { Code = 0, Message = "请先配置BI接口" };
            }

            //获取开放平台配置
            var appInfo = await OpenPlatformService.GetExConfigAppInfo(request.Mallid, "CustomerManagerForMemberCoupon_OpenAPI_Param");
            if (appInfo == null)
            {
                return new ResponseModel<string>() { Code = 0, Message = "开放平台参数配置不正确" };
            }
            new Task(async () =>
            {
                //属性分析条件
                var bIAttributeConditionGroup = new BIConditionGroupModel();
                //事件分析条件
                var bIEventConditionGroup = new BIConditionGroupModel()
                {
                    Conditions = new List<BIConditionModel>()
                };
                var biRequest = new BIRequest()
                {
                    Action = config.Action,
                    APIType = config.APIType,
                    APIKey = config.APIKey,
                    ProjectId = config.ProjectId,
                    APIId = config.APIID,
                    SelectedGroups = config.SelectGroups.Select(o => new BISelectedGroupsModel()
                    {
                        Category = o.Category,
                        Code = o.Code,
                        Type = o.Type,
                        Value = o.Value,
                    }).ToList()
                };
                // 开业
                biRequest.StartDate = "2020-08-01";
                var firstDate = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest
                {
                    MallID = request.Mallid,
                    ConfigKey = "CustomerManagerForMemberCoupon_Sync_First"
                });
                if (firstDate.Code == 1 && firstDate.Data != null)
                {
                    if (firstDate.Data.ConfigValue == "1")
                    {
                        biRequest.StartDate = "2020-08-01";
                    }
                    else
                    {
                        if (await customerManagerRepository.ExistsAsync(e => e.MallID == request.Mallid))
                        {
                            // 近两天
                            biRequest.StartDate = DateTime.Now.AddDays(-2).ToString("yyyy-MM-dd");
                        }
                    }
                }

                biRequest.EndDate = DateTime.Now.ToString("yyyy-MM-dd");
                switch (biRequest.APIType)
                {
                    case "Attribute":
                        biRequest.ConditionGroup = bIAttributeConditionGroup;
                        break;
                    case "Event":
                    default:
                        biRequest.ConditionGroup = bIEventConditionGroup;
                        break;
                }

                var biRes = await BIService.BIAPI<BIResponse<CustomerManagerForMemberCouponBIModel>, BIRequest>(biRequest);
                if (biRes.code == 1 && biRes.table.current.Result != null)
                {
                    foreach (var mem in biRes.table.current.Result)
                    {
                        await customerManagerRepository.FindOneAndUpdateAsync(e => e.MallID == request.Mallid && e.CustomerID == mem._manager_cms_uid_dim, new CustomerManager
                        {
                            CreateTime = DateTime.Now,
                            CustomerID = mem._manager_cms_uid_dim,
                            CustomerName = mem._manager_name_dim,
                            MallID = request.Mallid
                        }, isUpsert: true);

                        var userCouponsResult = await WeiXin.McOpenApi.GetInstance.GetUserCouponsByMobile(mem._mobile_dim, appInfo.AppID, appInfo.PublicKey, appInfo.PrivateKey);
                        if (userCouponsResult.Code == 1 && userCouponsResult.Data != null && userCouponsResult.Data.CouponInfoList != null)
                        {
                            foreach (var item in userCouponsResult.Data.CouponInfoList)
                            {
                                var memberCoupon = new CustomerManagerForMemberCoupon
                                {
                                    MallID = request.Mallid,
                                    CreateTime = DateTime.Now,
                                    CardNo = mem._membercard_id_dim,
                                    CustomerID = mem._manager_cms_uid_dim,
                                    CustomerName = mem._manager_name_dim,
                                    Mobile = mem._mobile_dim,
                                    UserName = mem._name_dim,
                                    CouponID = item.CouponID,
                                    VCode = item.VCode,
                                    CouponName = item.CouponName,
                                    CouponRuleNo = item.CouponRuleNo,
                                    CouponType = item.CouponType,
                                    EnableTime = item.EnableTime,
                                    OverdueTime = item.OverdueTime,
                                };
                                await customerManagerForMemberCouponRepository.FindOneAndUpdateAsync(e => e.MallID == memberCoupon.MallID && e.Mobile == memberCoupon.Mobile
                                    && e.CouponID == memberCoupon.CouponID, memberCoupon, isUpsert: true);
                            }
                        }
                    }
                }
            }).Start();
            return new ResponseModel();
        }
        #endregion

        #region 消费券核销事件
        /// <summary>
        /// 消息订阅 - 券核销通知
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ContractModel.MQ.MQNoResultResponse> MQCouponUseNotify(ContractModel.Coupons.MQCouponUseNotifyRequest request)
        {
            var consumeCouponInfo = await consumeCouponInfoRepository.GetAsync(o => o.MallID == request.Data.MallID && o.CouponID == request.Data.CouponID);
            if (consumeCouponInfo == null)
            {
                return new ContractModel.MQ.MQNoResultResponseFail("券不存在");
            }
            consumeCouponInfo.OperatorShopID = request.Data.OperatorShopID;
            consumeCouponInfo.OperatorShopName = request.Data.OperatorShopName;
            if(string.IsNullOrEmpty(consumeCouponInfo.OperatorShopName))
            {
                consumeCouponInfo.OperatorShopName = request.Data.OperatorName;
            }
            consumeCouponInfo.VerifyTime = request.Data.OperatorTime;
            consumeCouponInfo.CouponStatus = 1;// 已使用
            if (!string.IsNullOrEmpty(request.Data.VCode))
            {
                consumeCouponInfo.VCode = request.Data.VCode;
            }
            // 更新券信息
            await consumeCouponInfoRepository.UpdateOneAsync(e=>e.ID == consumeCouponInfo.ID,consumeCouponInfo);
            return ContractModel.MQ.MQNoResultResponse.MQNoResultResponseSuccess();
        }
        #endregion
    }
}
