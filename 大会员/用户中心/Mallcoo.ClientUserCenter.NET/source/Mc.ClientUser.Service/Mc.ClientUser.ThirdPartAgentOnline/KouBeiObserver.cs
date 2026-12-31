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

namespace Mc.ClientUser.ThirdPartAgentOnline
{
    /// <summary>
    /// 口碑（支付宝）
    /// </summary>
    public class KouBeiObserver : Observer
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

        private static AliPayPrivilegeRepo aliPayPrivilegeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AliPayPrivilegeRepo>();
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
            if (request == null || request.Bonus == 0)
            {
                return res;
            }
            var mallconfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallconfig == null || mallconfig.CRMSNSTypeList == null || !mallconfig.CRMSNSTypeList.Contains(Mall.Enum.SNSType.AliPay))
            {
                return res;
            }

            #region
            ////新增
            //if (request.Act == 1)
            //{
            //    if (mallcardsns != null)
            //    {
            //        return;
            //    }
            //    var template = await AlipayHelper.MallCardDTO(request.MallID, request.UserID, request.Act);
            //    if (!string.IsNullOrEmpty(template))
            //    {
            //        //开卡
            //        var result = Mc.OPService.Client.APIClient.GetInstance.CardOpen(new OPService.ContractModel.Ali.CardOpenRequest() { BizContent = template, MallID = request.MallID, AuthToken = request.AuthToken });
            //        if (result.Code == OPService.Code.CodeEnum.Success)
            //        {
            //            // JObject jodetail = JObject.Parse(result.Data);
            //            var biz_card_no = result.Data.BizCardNo; //jodetail["biz_card_no"] != null ? jodetail["biz_card_no"].ToString() : "";

            //            var mallCardSNS = new MallCardSNS()
            //            {
            //                MallID = request.MallID,
            //                SNSType = Mall.Enum.SNSType.AliPay,
            //                UserID = request.UserID,
            //                RefID = biz_card_no,
            //            };
            //            await mallCardSNSRepo.DeleteManyAsync(t => t.MallID == request.MallID && t.Status != Mall.Enum.Status.Normal && t.UserID == request.UserID && t.SNSType == Mall.Enum.SNSType.AliPay);
            //            await mallCardSNSRepo.InsertAsync(mallCardSNS);
            //        }
            //        var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == Mall.Enum.SNSType.AliPay, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);

            //        //获取用户资料
            //        var alipayuserinfo = await alipayUserInfoRepo.GetAsync(t => t.UID == request.UserID);
            //        if (alipayuserinfo == null)
            //        {
            //            if (usersnsinfo != null)
            //            {
            //                try
            //                {
            //                    var userinfoRes = Mc.OPService.Client.APIClient.GetInstance.GetUserInfo(new OPService.ContractModel.UserInfoRequest() { MallID = request.MallID, access_token = request.AuthToken, openid = usersnsinfo.OauthID, PlatForm = OPService.Enum.PlatForm.Ali });
            //                    if (userinfoRes != null && userinfoRes.Code == OPService.Code.CodeEnum.Success)
            //                    {
            //                        var aliuserinfo = userinfoRes.Data;
            //                        var alipayUserinfo = new AlipayUserInfo()
            //                        {
            //                            MallID = request.MallID,
            //                            UID = request.UserID,
            //                            CertNo = aliuserinfo.CertNo,
            //                            CertType = aliuserinfo.CertType,
            //                            City = aliuserinfo.City,
            //                            Country = aliuserinfo.Country,
            //                            HeadImgUrl = aliuserinfo.HeadImgUrl,
            //                            IsCertified = aliuserinfo.IsCertified,
            //                            IsStudentCertified = aliuserinfo.IsStudentCertified,
            //                            Mobile = aliuserinfo.Mobile,
            //                            NickName = aliuserinfo.NickName,
            //                            OpenID = aliuserinfo.OpenID,
            //                            PersonBirthday = aliuserinfo.PersonBirthday,
            //                            Privilege = aliuserinfo.Privilege,
            //                            Province = aliuserinfo.Province,
            //                            Sex = aliuserinfo.Sex,
            //                            Unionid = aliuserinfo.Unionid,
            //                            UserName = aliuserinfo.UserName,
            //                            UserStatus = aliuserinfo.UserStatus,
            //                            UserType = aliuserinfo.UserType
            //                        };
            //                        await alipayUserInfoRepo.InsertAsync(alipayUserinfo);
            //                    }


            //                }
            //                catch (Exception ex)
            //                {

            //                }
            //            }
            //        }
            //        try
            //        {
            //            if (usersnsinfo != null)
            //            {
            //                //订阅
            //                await Mc.OPService.Client.APIClient.GetInstance.TradeBind(new OPService.ContractModel.Ali.TradeBindRequest() { MallID = request.MallID, AuthToken = request.AuthToken, UserID = usersnsinfo.OauthID, PlatForm = OPService.Enum.PlatForm.Ali });
            //            }
            //        }
            //        catch (Exception ex) { }
            //    }
            //}
            #endregion
            var template = await KouBeiHelper.MallCardDTO(request.MallID, request.UserID,request.Bonus,request.RefID);
            if (!string.IsNullOrEmpty(template))
            {
                var result = Mc.OPService.Client.APIClient.GetInstance.CardProUpdateBonus(new OPService.ContractModel.Ali.AliRequest() { BizContent = template, MallID = request.MallID,PlatForm=Mc.OPService.Enum.PlatForm.Ali });
                if (result.Code == OPService.Code.CodeEnum.Success)
                { }
            }
            return res;
        }

        public override Task<ResponseModel> DeleteUserCard(DeleteUserCardRequest request)
        {
            return null;
            //throw new NotImplementedException();
        }

        public override Task<ResponseModel> GetUserCard(GetUserCardRequest request)
        {
            return null;
            //throw new NotImplementedException();
        }

        public override async Task MemberCardConfigUpdate(MemberCardConfigNotifyRequest request)
        {
            //throw new NotImplementedException();
        }

        public override async Task OpenCardin(OpenCardInNotifyRequest request)
        {
            //return null;
            //throw new NotImplementedException();
        }

        public override async Task MemberBenefit(AliPayMemberBenefitRequest request)
        {
            //return null;
            //throw new NotImplementedException();
        }
    }
}
