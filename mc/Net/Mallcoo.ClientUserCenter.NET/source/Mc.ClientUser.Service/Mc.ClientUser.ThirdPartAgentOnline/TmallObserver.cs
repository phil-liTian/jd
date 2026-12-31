using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;

namespace Mc.ClientUser.ThirdPartAgentOnline
{
    public class TmallObserver : Observer
    {
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private static MallCardSNSRepo mallCardSNSRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSNSRepo>();
            }
        }

        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }

        private static AutoIncrementedRepo autoIncrementedRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AutoIncrementedRepo>();
            }
        }
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        public override async Task MemberBenefit(AliPayMemberBenefitRequest request)
        {
            //throw new NotImplementedException();
        }

        public override async Task<ResponseModel> DeleteUserCard(DeleteUserCardRequest request)
        {
            //throw new NotImplementedException();
            return null;
        }

        public override async Task<ResponseModel> GetUserCard(GetUserCardRequest request)
        {
            return null;
            //throw new NotImplementedException();
        }

        public override async Task<ResponseModel> MallCardUpdate(MallCardNotifyRequest request)
        {
            ResponseModel res = new ResponseModel();
            //throw new NotImplementedException();
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);

            if (mallcard != null)
            {
                var mallcardsns = await mallCardSNSRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == mallcard.UID && t.SNSType == Mall.Enum.SNSType.TMall && t.Status == Mall.Enum.Status.Normal);
                if (mallcardsns == null)
                {
                    var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID && t.Status == Status.Normal &&t.SNSEnum==SNSType.TMall, readPreference: ReadPreference.PrimaryPreferred);
                    if (usersnsinfo != null)
                    {
                        mallcardsns = new MallCardSNS() { MallID = request.MallID, SNSType = SNSType.TMall, RefID = usersnsinfo.OauthID, UserID = request.UserID };
                        await mallCardSNSRepo.InsertAsync(mallcardsns);
                    }
                }
                if (mallcardsns != null)
                {
                    var mallconfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
                    if (mallconfig != null && mallconfig.CRMSNSTypeList!=null && mallconfig.CRMSNSTypeList.Contains(SNSType.TMall))
                    {
                        string extend = "";
                        var autoinc = await autoIncrementedRepo.GetIncValue(0, 0, "TMallCard", "Inc");
                        var tmrequest = new TaobaoProxy.ContractModel.Request.TmallMeiCrmMemberSyncRequest() { MallID = request.MallID, Level = mallcard.CardTypeID, Nick = mallcardsns.RefID, Mobile = mallcard.Mobile, Point = (long)mallcard.Bonus, Extend = extend, Version = autoinc };
                        try
                        {

                            var tmres = await Mc.TaobaoProxy.Client.APIClient.GetInstance.UpdateMemberAsync(tmrequest);

                            if (tmres.Code != TaobaoProxy.ContractModel.CodeEnum.Success)
                            {
                                res.Code = (int)tmres.Code;
                                res.Message = tmres.Message;
                            }

                        }
                        catch (Exception ex)
                        {
                            Util.Loger.GetInstance.LogInfo("TaobaoProxy" + ex.Message);
                        }
                    }
                }
            }
            return res;
        }

        public override async Task MemberCardConfigUpdate(MemberCardConfigNotifyRequest request)
        {
            //throw new NotImplementedException();
        }

        public override async Task OpenCardin(OpenCardInNotifyRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
