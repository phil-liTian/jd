
using Mc.ClientUser.Business.BusinessCommon;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.CRMSync;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.MessageCenter.Protocol;
using Mc.MessageCenter.Client;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.ClientUser.Business.BonusTacticCenter;
using Mc.ClientUser.Cache;
using Mc.ClientUser.MQ.Model.PubModel;
using Mc.ClientUser.MQ;

namespace Mc.ClientUser.Business
{
    /// <summary>
    /// 云闪付会员卡
    /// </summary>
    public class YunShanFuCardBusiness
    {
        #region 仓储
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        private static AliPayCRMConfigRepo aliPayCRMConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AliPayCRMConfigRepo>();
            }
        }
        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }
        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }
        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }
        private static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }
        private static UserLoginLogRepo userLoginLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserLoginLogRepo>();
            }
        }
        private static MallCardSNSRepo mallCardSNSRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSNSRepo>();
            }
        }
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private static AlipayUserInfoRepo alipayUserInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AlipayUserInfoRepo>();
            }
        }
        private static AliPayAutoIntegralAuthRepo aliPayAutoIntegralAuthRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AliPayAutoIntegralAuthRepo>();
            }
        }
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        private static MemberCardConfigSNSRepo memberCardConfigSNSRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigSNSRepo>();
            }
        }
        #endregion
        /// <summary>
        /// 云闪付会员变更
        /// </summary>
        /// <param name="MallCardID"></param>
        public static async Task<ResponseModel> YunShanFuCardUpdate(YunShanFuCardNotifyRequest request)
        {
            ResponseModel res = new ResponseModel();
            var mallconfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallconfig == null || mallconfig.CRMSNSTypeList == null || !mallconfig.CRMSNSTypeList.Contains(Mall.Enum.SNSType.Yunshanfu))
            {
                res.Code = 0;
                res.Message = "线上联名卡-云闪付会员卡配置未开启";
                return res;
            }

            var mallCard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallCard == null)
            {
                return res;
            }

            var mallCardSns = await mallCardSNSRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal && t.UserID == request.UserID && t.SNSType == Mall.Enum.SNSType.Yunshanfu, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (request.Act == 2 && mallCardSns == null)
            {
                request.Act = 1;
            }
            //新增
            if (request.Act == 1)
            {
                if (mallCardSns != null)
                {
                    return res;
                }

                //获取当前商场默认卡等级
                var memberCardConfig = await memberCardConfigRepo.GetAsync(t => t.MallID == request.MallID && t.IsDefault && t.Status == Mall.Enum.Status.Normal);
                if (memberCardConfig == null)
                {
                    return res;
                }

                //卡等级SNS
                var memberCardConfigSNS = await memberCardConfigSNSRepo.GetAsync(t => t.MallID == request.MallID && t.MemberCardConfigID == memberCardConfig.ID && t.SNSType == Mall.Enum.SNSType.Yunshanfu);
                if (memberCardConfigSNS == null)
                {
                    return res;
                }

                //用户SNS
                var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == mallCard.UID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == Mall.Enum.SNSType.Yunshanfu, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                if (userSnsInfo == null)
                {
                    return res;
                }

                var cardOpenRequest = new OPService.ContractModel.YunShanFu.CardOpenRequest()
                {
                    OpenId = userSnsInfo.OauthID,
                    CardTemplateId = memberCardConfigSNS.RefID,
                    MerchantMemberCardNo = mallCard.CardNo,
                    InitBonus = mallCard.Bonus.ToString(),
                    InitLevel = memberCardConfig.Title,
                    MallID = request.MallID
                };

                //开卡
                var result = Mc.OPService.Client.APIClient.GetInstance.CardOpen(cardOpenRequest);

                if (result.Code != OPService.Code.CodeEnum.Success)
                {
                    return res;
                }

                var biz_card_no = result.Data.BizCardNo;
                var mallCardSNS = new MallCardSNS()
                {
                    MallID = request.MallID,
                    SNSType = Mall.Enum.SNSType.Yunshanfu,
                    UserID = request.UserID,
                    RefID = biz_card_no,
                    OpenID=userSnsInfo.OauthID
                };
                await mallCardSNSRepo.DeleteManyAsync(t => t.MallID == request.MallID && t.Status != Mall.Enum.Status.Normal && t.UserID == request.UserID && t.SNSType == Mall.Enum.SNSType.Yunshanfu);
                await mallCardSNSRepo.InsertAsync(mallCardSNS);

                //sns开卡事件推送
                try
                {
                    var mqmallcardsns = new MQMallCardSNS()
                    {
                        MallID = request.MallID,
                        CardNo = mallCard.CardNo,
                        CardTitle = mallCard.CardTitle,
                        CardTypeID = mallCard.CardTypeID.HasValue ? mallCard.CardTypeID.Value : 0,
                        CreateTime = DateTime.Now,
                        RefID = mallCardSNS.RefID,
                        SNSType = Mall.Enum.SNSType.Yunshanfu,
                        UserID = mallCard.UID,
                        ID = mallCardSNS.ID
                    };

                    MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqmallcardsns), "usertopic.mallcardsns." + mqmallcardsns.MallID, "usertopic");
                }
                catch (Exception ex)
                {

                }
                
                //卡等级SNS
                if ( mallCard.CardTypeID.HasValue)
                {
                    var memberCardConfigSNSForUpdate = await memberCardConfigSNSRepo.GetAsync(t => t.MallID == request.MallID && t.MemberCardConfigID == mallCard.CardTypeID.Value && t.SNSType == Mall.Enum.SNSType.Yunshanfu);
                    if (memberCardConfigSNSForUpdate != null)
                    {
                        // 云闪付新增开卡后，必须调用一次更新操作，为了同步卡背景图
                        var cardUpdateRequest = new OPService.ContractModel.YunShanFu.CardUpdateRequest()
                        {
                            OpenId = userSnsInfo.OauthID,
                            CardTemplateId = memberCardConfigSNSForUpdate.RefID,
                            UpMemberCardNo = mallCardSNS.RefID,
                            MerchantMemberCardNo = mallCard.CardNo,
                            Bonus = mallCard.Bonus.ToString(),
                            MallID = request.MallID,
                            Level=mallCard.CardTitle,
                            BackgroundPictureUrl= memberCardConfigSNSForUpdate.BackgroundPictureUrl
                        };
                        //修改会员
                        await Mc.OPService.Client.APIClient.GetInstance.CardUpdateAsync(cardUpdateRequest);
                    }
                }
            }
            //修改
            else if (request.Act == 2)
            {
                if (mallCardSns == null)
                {
                    return res;
                }

                //卡等级SNS
                var memberCardConfigSNS = await memberCardConfigSNSRepo.GetAsync(t => t.MallID == request.MallID && t.MemberCardConfigID == mallCard.CardTypeID.Value && t.SNSType == Mall.Enum.SNSType.Yunshanfu);
                if (memberCardConfigSNS == null)
                {
                    return res;
                }

                //用户SNS
                var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == mallCard.UID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == Mall.Enum.SNSType.Yunshanfu, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                if (userSnsInfo == null)
                {
                    return res;
                }

                string cardTitle = mallCard.CardTitle;
                if (mallCard.CardTypeID.HasValue)
                {
                    //会员卡样
                    var memberCardConfig = await memberCardConfigRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal && t.ID == mallCard.CardTypeID.Value);
                    if (memberCardConfig != null)
                    {
                        cardTitle = memberCardConfig.Title;
                    }
                }

                var cardUpdateRequest = new OPService.ContractModel.YunShanFu.CardUpdateRequest()
                {
                    OpenId = userSnsInfo.OauthID,
                    CardTemplateId = memberCardConfigSNS.RefID,
                    UpMemberCardNo = mallCardSns.RefID,
                    MerchantMemberCardNo = mallCard.CardNo,
                    Bonus = mallCard.Bonus.ToString(),
                    MallID = request.MallID,
                    Level = cardTitle
                };

                if (request.Bonus != 0)
                {
                    cardUpdateRequest.BonusAdd = request.Bonus.ToString();
                }
                //修改会员
                var result = Mc.OPService.Client.APIClient.GetInstance.CardUpdate(cardUpdateRequest);
                if (result.Code == OPService.Code.CodeEnum.Success)
                { }

            }
            //删除
            else if (request.Act == 3)
            {
                if (mallCardSns == null)
                {
                    return res;
                }

                //卡等级SNS
                var memberCardConfigSNS = await memberCardConfigSNSRepo.GetAsync(t => t.MallID == request.MallID && t.MemberCardConfigID == mallCard.CardTypeID.Value && t.SNSType == Mall.Enum.SNSType.Yunshanfu);
                if (memberCardConfigSNS == null)
                {
                    return res;
                }

                var result = Mc.OPService.Client.APIClient.GetInstance.CardDelete(new OPService.ContractModel.YunShanFu.CardDeleteRequest()
                {
                    MallID = request.MallID,
                    OpenId = request.OpenID,
                    CardTemplateId = memberCardConfigSNS.RefID,
                    UpMemberCardNo = mallCardSns.RefID
                });

                if (result.Code != OPService.Code.CodeEnum.Success)
                {
                    res.Code = (int)result.Code;
                    res.Message = result.Message;
                }

            }
            return res;
        }

        /// <summary>
        /// 获取ALiPay集团商场（商场组）
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<List<long>> GetAliAppMallIDsByMallIDAndAppType(long mallID)
        {
            try
            {
                var res = await Mc.OPService.Client.APIClient.GetInstance.GetAliAppMallIDsByMallIDAndAppTypeAsync(
                        new OPService.ContractModel.Ali.GetAliAppMallIDsByMallIDAndAppType()
                        {
                            MallID = mallID,
                            AppType = OPService.Enum.AliAppBizType.MallGroupMemberCard
                        });

                if (res.Code == OPService.Code.CodeEnum.Success && res.Data?.Count > 0)
                {
                    return res.Data;
                }
            }
            catch (Exception ex)
            {

            }

            List<long> mallIDList = new List<long>() { mallID };
            return mallIDList;
        }

        /// <summary>
        /// 获取支付宝相关SNS关系(当前商场之外商场组内)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="oauthID"></param>
        /// <param name="accessToken"></param>
        /// <returns></returns>
        public static async Task<UserSNSInfo> GetAliPayUserSNSInfoByMallIDs(long mallID, string oauthID, string accessToken)
        {
            UserSNSInfo userSnsInfo = null;
            //查询支付宝商场组
            var mallIDList = await AliPayCardBusiness.GetAliAppMallIDsByMallIDAndAppType(mallID);
            //商场组数量大于2&&包含当前商场
            if (mallIDList?.Count > 1 && mallIDList.Contains(mallID))
            {
                //移除当前商场ID
                mallIDList.Remove(mallID);
                userSnsInfo = await userSNSInfoRepo.GetAsync(t => mallIDList.Contains(t.MallID)
                && t.OauthID == oauthID
                && t.Status == Mall.Enum.Status.Normal
                && t.SNSEnum == SNSType.AliPay,
                readPreference: ReadPreference.PrimaryPreferred);
            }

            return userSnsInfo;
        }
    }
}
