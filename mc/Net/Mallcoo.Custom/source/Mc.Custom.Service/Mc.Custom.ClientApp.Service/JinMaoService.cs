using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Repository.JinMao;
using Mc.Custom.ClientApp.Service.ContractModel.JinMao;
using Mc.MallCardHelper;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class JinMaoService
    {
        private static JinMaoTagsBounsRuleRep jinMaoTagsBounsRule => RepositoryContainer.Resolve<JinMaoTagsBounsRuleRep>();
        private static JinMaoTagsBounsMaxRep jinMaoTagsBounsMax => RepositoryContainer.Resolve<JinMaoTagsBounsMaxRep>();

        public static async Task<TagsBonusTimesRespose> GetTagsBonusTimes(TagsBonusTimesRequest request)
        {
            TagsBonusTimesRespose respose = new TagsBonusTimesRespose();
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, CardNO = request.CardNo, Mobile = request.Mobile, ISRealBonus = true };
            var mallCardRes = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code != 1)
            {
                respose.Code = 1;
                respose.Message = mallCardRes.Message;
                respose.Data = new TagsBonusTimesMax() { IsOpen = false };
                return respose;
            }
            var bITags = await BIService.BITagsList(new BIAPIClient.ContractModel.BITagsRequest() { MallID = request.MallID, Uid = mallCardRes.Data.UID });

            GetMemberTagByUserIDRequest getMemberTag = new GetMemberTagByUserIDRequest()
            {
                MallID = request.MallID,
                UserID = mallCardRes.Data.UID
            };
            var MemberTag = await ClientUser.Service.Client.APIClient.GetInstance.GetMemberTagByUserIDAsync(getMemberTag);
            if ((MemberTag.Code != 1 || MemberTag.Data == null || MemberTag.Data.MemberTagList == null || !MemberTag.Data.MemberTagList.Any()) && (bITags.status != 1 || bITags.tags == null || !bITags.tags.Any()))
            {
                respose.Code = 1;
                respose.Message = mallCardRes.Message;
                respose.Data = new TagsBonusTimesMax() { IsOpen = false };
                return respose;
            }
            if (MemberTag.Data.MemberTagList == null)
            {
                MemberTag.Data.MemberTagList = new List<MemberTagCModel>();
            }
            if (bITags.tags == null)
            {
                bITags.tags = new List<BIAPIClient.ContractModel.BITagsModel>();
            }
            var jinMaoTags = await jinMaoTagsBounsRule.GetTagsBounsRules(request.MallID, request.TranslateTime);
            var BounsMax = await jinMaoTagsBounsMax.GetMaxTagsBounsTimes(request.MallID);
            if (jinMaoTags == null || !jinMaoTags.Any())
            {
                respose.Code = 1;
                respose.Message = mallCardRes.Message;
                respose.Data = new TagsBonusTimesMax() { IsOpen = false };
                return respose;
            }
            //会员标签积分倍数
            double bounsTimes = 0;
            jinMaoTags.ForEach(t =>
            {
                foreach (var s in t.Tags)
                {
                    if ((s.TagTypeID == "1" && MemberTag.Data.MemberTagList.Any(x => x.ID.ToString() == s.TagID && x.TagName == s.TagName)) || bITags.tags.Any(x => x.tag_name == s.TagName && s.TagTypeID != "1"))
                    {
                        bounsTimes += t.BounsTimes;
                        break;
                    }
                }
            });
            if (BounsMax != null && BounsMax.MaxTimes != 0 && bounsTimes > BounsMax.MaxTimes)
            {
                bounsTimes = BounsMax.MaxTimes;
            }
            respose.Code = 1;
            respose.Message = "";
            respose.Data = new TagsBonusTimesMax() { IsOpen = true, BonusTimes = bounsTimes };
            return respose;
        }

        /// <summary>
        /// 金茂集团账号sso
        /// </summary>
        /// <param name="ticket"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<string>> JMTicketAuth(string ticket)
        {
            var cache_key = "YYTCSSO:Code_" + ticket;
            var accountId = await RedisServiceClient.CacheInstance.GetAsync<string>(cache_key);
            if (!string.IsNullOrEmpty(accountId))
                return new ContractModel.ResponseModel<string> { Data = accountId };
            // 获取 token
            var token_res = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
            {
                MallID = 777,
                Method = "GetJMMallUserID",
                Args = new List<string> { ticket }
            });
            if (token_res.Code != 1)
            {
                return new ContractModel.ResponseModel<string> { Code = 0, Message = token_res.Message };
            }
            if (string.IsNullOrEmpty(token_res.Data.Response))
                return new ContractModel.ResponseModel<string> { Code = 0, Message = "ticket已失效" };
            // yes
            var tokens = token_res.Data.Response.Split('\n');
            if (tokens.Length >= 2 && tokens[0] == "yes")
            {
                accountId = tokens[1];
                await RedisServiceClient.CacheInstance.SetAsync(cache_key, accountId, TimeSpan.FromMinutes(100));
                return new ContractModel.ResponseModel<string> { Data = accountId };
            }

            return new ContractModel.ResponseModel<string> { Code = 0, Message = "ticket已失效" };
        }
    }
}
