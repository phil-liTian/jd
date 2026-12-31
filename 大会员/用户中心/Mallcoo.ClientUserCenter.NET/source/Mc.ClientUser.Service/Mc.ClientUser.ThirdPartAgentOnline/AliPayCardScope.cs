using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.Mall.Enum;
using Mc.OPService.ContractModel.Ali;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Mc.ClientUser.ThirdPartAgentOnline
{
    public sealed class AliPayCardScope
    {
        public long MallID { get; set; }
        public string AuthAppID { get; set; }
        public string ISVAppID { get; set; }
        public string TemplateID { get; set; }
        public bool IsGroup { get; set; }
        public List<long> MallIDs { get; set; } = new List<long>();

        public bool Matches(MallCardDistributeRecord record)
            => record != null && MallIDs.Contains(record.MallID)
                && record.AliPayAuthAppID == AuthAppID && record.AliPayISVAppID == ISVAppID
                && record.AliPayTemplateID == TemplateID;

        public bool Matches(MallCardSNS card)
            => card != null && MallIDs.Contains(card.MallID)
                && card.AliPayAuthAppID == AuthAppID && card.AliPayISVAppID == ISVAppID
                && card.AliPayAppliedTemplateID == TemplateID;

        public void Stamp(MallCardDistributeRecord record)
        {
            record.AliPayAuthAppID = AuthAppID;
            record.AliPayISVAppID = ISVAppID;
            record.AliPayTemplateID = TemplateID;
        }

        public void Stamp(MallCardSNS card)
        {
            card.AliPayAuthAppID = AuthAppID;
            card.AliPayISVAppID = ISVAppID;
            card.AliPayAppliedTemplateID = TemplateID;
        }

        public static AppAuthDTO SelectAuthorization(IEnumerable<AppAuthDTO> source)
        {
            var apps = source?.Where(t => t != null && t.Status == OPService.Enum.Status.Normal
                && t.Actived && !string.IsNullOrWhiteSpace(t.AuthAppId)).ToList();
            var selected = apps?.Where(t => HasBusiness(t, OPService.Enum.AliAppBizType.MallGroupMemberCard)).ToList();
            if (selected == null || selected.Count == 0)
                selected = apps?.Where(t => HasBusiness(t, OPService.Enum.AliAppBizType.MemberCard)).ToList();
            if (selected?.Select(t => new { t.AuthAppId, t.ISVAppID }).Distinct().Count() > 1)
                throw new InvalidOperationException("支付宝会员卡存在多个有效商户授权");
            return selected?.FirstOrDefault();
        }

        public static bool HasBusiness(AppAuthDTO app, OPService.Enum.AliAppBizType business)
            => app.AppTypes?.Count > 0 ? app.AppTypes.Contains(business) : app.AppType == business;

        public static async Task<AppAuthDTO> LoadAuthorizationAsync(long mallId)
        {
            var result = await OPService.Client.APIClient.GetInstance.GetAppAuthListAsync(new GetAppAuthListRequest
            {
                MallID = mallId,
                AppTypes = new List<OPService.Enum.AliAppBizType>
                { OPService.Enum.AliAppBizType.MallGroupMemberCard, OPService.Enum.AliAppBizType.MemberCard }
            });
            if (result == null || result.Code != OPService.Code.CodeEnum.Success || result.Data == null)
                throw new InvalidOperationException("查询支付宝会员卡应用失败：" + (result?.Message ?? "OP服务无响应"));
            return SelectAuthorization(result.Data);
        }

        public static async Task<AliPayCardScope> LoadAsync(long mallId)
        {
            var configs = RepositoryContainer.Resolve<AliPayCRMConfigRepo>();
            var config = await configs.GetAsync(t => t.MallID == mallId, readPreference: ReadPreference.Primary);
            if (config?.CardVersion != 31) return null;
            var auth = await LoadAuthorizationAsync(mallId);
            if (auth == null || string.IsNullOrWhiteSpace(auth.ISVAppID))
                throw new InvalidOperationException("支付宝会员卡授权或服务商应用未配置");
            var templates = RepositoryContainer.Resolve<MemberCardConfigSNSRepo>();
            var template = await templates.GetAliPayProjectTemplateAsync(mallId);
            if (string.IsNullOrWhiteSpace(template?.RefID))
                throw new InvalidOperationException("支付宝3.1项目模板缺失");
            var scope = new AliPayCardScope
            {
                MallID = mallId, AuthAppID = auth.AuthAppId, ISVAppID = auth.ISVAppID,
                TemplateID = template.RefID, IsGroup = HasBusiness(auth, OPService.Enum.AliAppBizType.MallGroupMemberCard),
                MallIDs = new List<long> { mallId }
            };
            if (!scope.IsGroup) return scope;
            var group = auth.MallInfos?.Select(t => t.MallID).Distinct().ToList();
            if (group == null || !group.Contains(mallId) || group.Count > 100)
                throw new InvalidOperationException("支付宝集团授权范围查询失败或超出处理上限");
            scope.MallIDs = group;
            async Task ValidateMall(long id)
            {
                var memberConfig = id == mallId ? config : await configs.GetAsync(t => t.MallID == id, readPreference: ReadPreference.Primary);
                var memberTemplate = id == mallId ? template : await templates.GetAliPayProjectTemplateAsync(id);
                var memberAuth = id == mallId ? auth : await LoadAuthorizationAsync(id);
                if (memberConfig?.CardVersion != 31 || memberTemplate?.RefID != scope.TemplateID
                    || (memberConfig.UpgradeStatus != 0 && memberConfig.UpgradeStatus != 30)
                    || memberAuth?.AuthAppId != scope.AuthAppID || memberAuth.ISVAppID != scope.ISVAppID
                    || !HasBusiness(memberAuth, OPService.Enum.AliAppBizType.MallGroupMemberCard)
                    || memberAuth.MallInfos == null || !scope.MallIDs.OrderBy(t => t)
                        .SequenceEqual(memberAuth.MallInfos.Select(t => t.MallID).Distinct().OrderBy(t => t)))
                    throw new InvalidOperationException("支付宝集团商场须统一生效3.1模板和商户授权，暂不支持混合版本");
            }
            for (var offset = 0; offset < scope.MallIDs.Count; offset += 4)
                await Task.WhenAll(scope.MallIDs.Skip(offset).Take(4).Select(ValidateMall));
            return scope;
        }

        public static async Task<List<long>> MemberMallIDsAsync(AliPayCardScope scope, long userId)
        {
            var user = await RepositoryContainer.Resolve<UserRepo>().GetAsync(t => t.ID == userId,
                readPreference: ReadPreference.Primary);
            var project = await RepositoryContainer.Resolve<ProjectConfigRepo>().GetAsync(t => t.IDList.Contains(scope.MallID),
                readPreference: ReadPreference.Primary);
            if (user == null || user.Status != Status.Normal || user.IsUserLoginOff || project?.ID != user.ProjectType)
                return new List<long>();
            var mall = await RepositoryContainer.Resolve<MallRepo>().GetAsync(t => t.ID == scope.MallID && t.Status == Status.Normal,
                readPreference: ReadPreference.Primary);
            if (mall == null) return new List<long>();
            var pool = await RepositoryContainer.Resolve<UserBusinessPoolRepo>().GetAsync(t => t.GroupID == mall.GroupID
                && t.IDList.Contains(scope.MallID) && t.Status == Status.Normal
                && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool),
                readPreference: ReadPreference.Primary);
            return pool?.IDList?.Intersect(scope.MallIDs).Intersect(project.IDList).ToList() ?? new List<long>();
        }

        public enum RemoteCardState { Unknown, Present, Missing, CardNumberOnly }

        public RemoteCardState Query(string bizCardNo) => Query(bizCardNo, false);

        public RemoteCardState Query(string bizCardNo, bool requireTemplate)
        {
            if (string.IsNullOrWhiteSpace(bizCardNo) || string.IsNullOrWhiteSpace(TemplateID))
                return RemoteCardState.Unknown;
            var response = OPService.Client.APIClient.GetInstance.CardQuery(new AliRequest
            {
                MallID = MallID, AppId = AuthAppID,
                BizContent = JsonConvert.SerializeObject(new { target_card_no = bizCardNo, target_card_no_type = "BIZ_CARD" })
            });
            if (response == null) return RemoteCardState.Unknown;
            if (response.Code == OPService.Code.CodeEnum.Success)
            {
                var card = response.Data?.CardInfo;
                if (card?.BizCardNo != bizCardNo
                    || ((requireTemplate || !string.IsNullOrWhiteSpace(card.TemplateId)) && card.TemplateId != TemplateID))
                    return RemoteCardState.Unknown;
                return string.IsNullOrWhiteSpace(response.Data.SchemaUrl)
                    ? RemoteCardState.CardNumberOnly : RemoteCardState.Present;
            }
            return IsMissingQueryResponse(response.Body) ? RemoteCardState.Missing : RemoteCardState.Unknown;
        }

        public static bool IsMissingQueryResponse(string body)
        {
            if (string.IsNullOrWhiteSpace(body)) return false;
            try
            {
                var response = JObject.Parse(body)["alipay_marketing_card_query_response"];
                return (string)response?["code"] == "40004" && (string)response?["sub_code"] == "CARD_NOT_EXIT";
            }
            catch (JsonException) { return false; }
        }
    }
}
