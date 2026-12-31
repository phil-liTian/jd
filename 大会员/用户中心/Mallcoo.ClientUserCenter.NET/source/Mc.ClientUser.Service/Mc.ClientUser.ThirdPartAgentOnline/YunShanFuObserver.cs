using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using MongoDB.Repository;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.ClientUser.MQ.Model.PubModel;
using Mc.ClientUser.MQ;

namespace Mc.ClientUser.ThirdPartAgentOnline
{
    /// <summary>
    /// 云闪付会员
    /// </summary>
    public class YunShanFuObserver : Observer
    {
        private static MemberCardConfigSNSRepo memberCardConfigSNSRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigSNSRepo>();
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
        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }

        private static AlipayUserInfoRepo alipayUserInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AlipayUserInfoRepo>();
            }
        }

        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        /// <summary>
        /// 会员卡变更
        /// </summary>
        /// <param name="MallCardID"></param>
        /// <param name="act"></param>
        public override async Task<ResponseModel> MallCardUpdate(MallCardNotifyRequest request)
        {
            ResponseModel res = new ResponseModel();
            var mallconfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallconfig == null || mallconfig.CRMSNSTypeList == null || !mallconfig.CRMSNSTypeList.Contains(Mall.Enum.SNSType.Yunshanfu))
            {
                return res;
            }

            var mallCard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallCard == null)
            {
                return res;
            }

            var mallCardSns = await mallCardSNSRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal && t.UserID == request.UserID && t.SNSType == Mall.Enum.SNSType.Yunshanfu, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallCardSns == null)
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
                var result = await Mc.OPService.Client.APIClient.GetInstance.CardOpenAsync(cardOpenRequest);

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
                    OpenID = userSnsInfo.OauthID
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
                if (mallCard.CardTypeID.HasValue)
                {
                    var memberCardConfigSNSForUpdate = await memberCardConfigSNSRepo.GetAsync(t => t.MallID == request.MallID && t.MemberCardConfigID == mallCard.CardTypeID.Value && t.SNSType == Mall.Enum.SNSType.Yunshanfu);
                    if (memberCardConfigSNSForUpdate != null)
                    {
                        // 云闪付新增开卡后，必须调用一次更新操作，为了同步卡背景图
                        var cardUpdateRequest = new OPService.ContractModel.YunShanFu.CardUpdateRequest()
                        {
                            OpenId = userSnsInfo.OauthID,
                            CardTemplateId = memberCardConfigSNSForUpdate.RefID,
                            UpMemberCardNo = mallCardSns.RefID,
                            MerchantMemberCardNo = mallCard.CardNo,
                            Bonus = mallCard.Bonus.ToString(),
                            MallID = request.MallID,
                            Level = mallCard.CardTitle,
                            BackgroundPictureUrl = memberCardConfigSNSForUpdate.BackgroundPictureUrl
                        };
                        //修改会员
                        await Mc.OPService.Client.APIClient.GetInstance.CardUpdateAsync(cardUpdateRequest);
                    }
                }
            }
            // 修改 ()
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
                    Level = cardTitle,
                    BackgroundPictureUrl = memberCardConfigSNS.BackgroundPictureUrl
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
                    OpenId = mallCardSns.OpenID,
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
        /// 临时卡开卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public override async Task OpenCardin(OpenCardInNotifyRequest request)
        {
            var mallconfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallconfig == null || mallconfig.CRMSNSTypeList == null || !mallconfig.CRMSNSTypeList.Contains(Mall.Enum.SNSType.AliPay))
            {
                return;
            }

            var mallCard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallCard == null)
            {
                return;
            }

            //获取当前商场默认卡等级
            var memberCardConfig = await memberCardConfigRepo.GetAsync(t => t.MallID == request.MallID && t.IsDefault && t.Status == Mall.Enum.Status.Normal);
            if (memberCardConfig == null)
            {
                return;
            }

            //卡等级SNS
            var memberCardConfigSNS = await memberCardConfigSNSRepo.GetAsync(t => t.MallID == request.MallID && t.MemberCardConfigID == memberCardConfig.ID && t.SNSType == Mall.Enum.SNSType.Yunshanfu);
            if (memberCardConfigSNS == null)
            {
                return;
            }

            //用户SNS
            var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == mallCard.UID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == Mall.Enum.SNSType.Yunshanfu, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (userSnsInfo == null)
            {
                return;
            }

            //会员SNS
            var mallCardSns = await mallCardSNSRepo.GetAsync(t => t.MallID == request.MallID && t.Status == Mall.Enum.Status.Normal && t.UserID == request.UserID && t.SNSType == Mall.Enum.SNSType.Yunshanfu, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallCardSns != null)
            {
                return;
            }

            //开卡
            var result = Mc.OPService.Client.APIClient.GetInstance.CardOpen(new OPService.ContractModel.YunShanFu.CardOpenRequest()
            {
                OpenId = userSnsInfo.OauthID,
                CardTemplateId = memberCardConfigSNS.RefID,
            });

            if (result.Code != OPService.Code.CodeEnum.Success)
            {
                return;
            }

            var biz_card_no = result.Data.BizCardNo;
            var mallCardSNS = new MallCardSNS()
            {
                MallID = request.MallID,
                SNSType = Mall.Enum.SNSType.Yunshanfu,
                UserID = request.UserID,
                RefID = biz_card_no,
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
        }

        /// <summary>
        /// 云闪付删卡
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public override async Task<ResponseModel> DeleteUserCard(DeleteUserCardRequest request)
        {
            ResponseModel res = new ResponseModel();
            DateTime curTime = DateTime.Now;

            await mallCardSNSRepo.UpdateOneAsync(t => t.RefID == request.AliCardID
            && t.MallID == request.MallID
            && t.Status == Mall.Enum.Status.Normal
            && t.SNSType == Mall.Enum.SNSType.Yunshanfu,
                MallCardSNSRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted)
                .Set(t => t.UpdateTime, curTime));

            //await userSNSInfoRepo.UpdateOneAsync(t => t.MallID == request.MallID
            //&& t.OauthID == request.AlipayUID
            //&& t.SNSEnum == Mall.Enum.SNSType.Yunshanfu
            //&& t.Status == Mall.Enum.Status.Normal,
            //UserSNSInfoRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted)
            //.Set(t => t.UpdateTime, curTime));

            var userSNSInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID
            && t.OauthID == request.AlipayUID
            && t.SNSEnum == Mall.Enum.SNSType.Yunshanfu
            && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID, t.MallID, t.OauthID });

            if (userSNSInfo == null)
            {
                return res;
            }

            await userSNSInfoRepo.UpdateOneAsync(t => t.ID == userSNSInfo.ID,
                UserSNSInfoRepo.Update.Set(t => t.Status, Mall.Enum.Status.Deleted)
                .Set(t => t.LogicID, userSNSInfo.ID)
                .Set(t => t.UpdateTime, curTime));

            return res;
        }

        public override async Task MemberCardConfigUpdate(MemberCardConfigNotifyRequest request)
        {
            //throw new NotImplementedException();
            return;
        }

        public override async Task<ResponseModel> GetUserCard(GetUserCardRequest request)
        {
            ResponseModel res = new ResponseModel();
            return res;
        }

        public override async Task MemberBenefit(AliPayMemberBenefitRequest request)
        {
            return;
        }
    }
}
