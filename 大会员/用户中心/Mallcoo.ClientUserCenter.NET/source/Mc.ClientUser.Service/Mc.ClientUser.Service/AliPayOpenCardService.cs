using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util.AliPay;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.Service
{
    public static class AliPayOpenCardService
    {
        private const string ValidDate = "2120-01-01 23:59:59";
        private const string DateFormat = "yyyy-MM-dd HH:mm:ss";

        public static Task<ResponseModel<AliPayOpenCardResponse>> OpenCard(AliPayOpenCardRequest request)
        {
            return OpenCard(request, new AliPayOpenCardOperations());
        }

        internal static async Task<ResponseModel<AliPayOpenCardResponse>> OpenCard(AliPayOpenCardRequest request, AliPayOpenCardOperations operations)
        {
            var response = new ResponseModel<AliPayOpenCardResponse>();
            if (request == null
                || string.IsNullOrWhiteSpace(request.TemplateId)
                || string.IsNullOrWhiteSpace(request.BizCardNo)
                || string.IsNullOrWhiteSpace(request.UserInfo)
                || (string.IsNullOrWhiteSpace(request.UserId) && string.IsNullOrWhiteSpace(request.OpenId)))
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = CodeEnum.ParamsError.GetDesc();
                return response;
            }

            operations.Trace("requestMallID", request.MallID);
            operations.Trace("out_string", request.OutString);
            if (!TryParseOpenCardSource(request.OutString, out var source))
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = "out_string缺失或商场、渠道参数不合法";
                return response;
            }
            request.MallID = source.MallID;

            var platformUserId = string.IsNullOrWhiteSpace(request.UserId) ? request.OpenId : request.UserId;

            if (string.IsNullOrEmpty(platformUserId))
            {
                return Fail(response, "支付宝uid不能为空，请完成支付宝后开放平台openid配置后台会推到了uid配置");
            }
            operations.Trace("MallID", request.MallID);
            operations.Trace("biz_card_no", request.BizCardNo);
            operations.Trace("platformUserId", platformUserId);
            operations.Trace("out_serial_no", request.OutSerialNo);
            operations.Trace("union_id", request.UnionId);
            operations.Trace("scene_code", request.SceneCode);
            operations.Trace("DataSource", (int)source.DataSource);
            operations.Trace("BusinessSourceID", source.BusinessSourceID);

            var config = await operations.LoadConfig(request.MallID);
            var cardVersion = AliPayCardRules.ResolveCardVersion(config != null, config == null ? 0 : config.CardVersion);
            if (cardVersion != (int)AliPayCardVersion.V3_1)
            {
                return Fail(response, "会员卡版本不支持");
            }

            var mallConfig = await operations.LoadMallConfig(request.MallID);
            if (mallConfig == null || mallConfig.CRMSNSTypeList == null || !mallConfig.CRMSNSTypeList.Contains(SNSType.AliPay))
            {
                return Fail(response, "商场支付宝会员卡配置未完成");
            }

            var mall = await operations.LoadMall(request.MallID);
            if (mall == null)
            {
                response.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                response.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return response;
            }

            var projectConfig = await operations.LoadProject(request.MallID);
            if (projectConfig == null)
            {
                return Fail(response, "商场基础配置未完成（商场配置）");
            }

            var form = AliPayOpenCardRules.ParseForm(request.UserInfo);
            operations.Scope = await operations.LoadScope(request.MallID);
            var scope = operations.Scope;
            if (scope != null && ((!string.IsNullOrWhiteSpace(request.AuthAppID) && request.AuthAppID != scope.AuthAppID)
                || (!string.IsNullOrWhiteSpace(request.ISVAppID) && request.ISVAppID != scope.ISVAppID)
                || (scope.IsGroup && (string.IsNullOrWhiteSpace(request.AuthAppID) || string.IsNullOrWhiteSpace(request.ISVAppID)
                    || scope.TemplateID != request.TemplateId))))
                return Fail(response, "支付宝集团开卡商户授权或模板不匹配");
            var existing = await operations.LoadRecord(request.MallID, request.BizCardNo);
            if (existing != null)
            {
                if (scope != null && ((!string.IsNullOrEmpty(existing.AliPayAuthAppID) && existing.AliPayAuthAppID != scope.AuthAppID)
                    || (!string.IsNullOrEmpty(existing.AliPayISVAppID) && existing.AliPayISVAppID != scope.ISVAppID)))
                    return Fail(response, "支付宝领卡记录的商户授权已变化");
                if (existing.Status != Status.Normal)
                {
                    return Fail(response, "开卡记录不可用");
                }
                var originalUser = await operations.LoadUser(existing.UserID);
                if (existing.OpenID != platformUserId
                    || (originalUser != null && originalUser.ProjectType != projectConfig.ID)
                    || string.IsNullOrWhiteSpace(form.Mobile))
                {
                    response.Code = CodeEnum.ParamsError.GetValue();
                    response.Message = "开卡重试身份不匹配";
                    return response;
                }
                var originalUserAvailable = originalUser != null && originalUser.Status != Status.Deleted && !originalUser.IsUserLoginOff;
                if (originalUserAvailable && originalUser.Mobile == form.Mobile)
                {
                    operations.Trace("idempotent", true);
                    return await RespondFromRecord(response, request, existing, null, projectConfig.ID, config, source, operations);
                }
                operations.Trace(originalUserAvailable ? "mobileChanged" : "originalUserUnavailable", true);
            }

            var template = await operations.LoadTemplate(request.MallID);
            if (template == null || string.IsNullOrWhiteSpace(template.RefID))
            {
                return Fail(response, "商场支付宝会员卡配置未完成");
            }
            if (template.RefID != request.TemplateId)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = CodeEnum.ParamsError.GetDesc();
                return response;
            }

            if (string.IsNullOrWhiteSpace(form.Mobile))
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = CodeEnum.ParamsError.GetDesc();
                return response;
            }

            try
            {
                operations.InterceptRegister(request.MallID, form.Mobile);
            }
            catch (AliPayOpenCardBlacklistException ex)
            {
                return Fail(response, ex.Message);
            }

            var user = await operations.FindUser(projectConfig.ID, form.Mobile);
            if (user == null || user.Status == Status.Deleted)
            {
                user = new Mc.Mall.Entity.User
                {
                    MallID = request.MallID,
                    Mobile = form.Mobile,
                    DataSource = source.DataSource,
                    BusinessSourceID = source.BusinessSourceID,
                    BusinessSourceData = source.BusinessSourceData,
                    ProjectType = projectConfig.ID,
                    ID = await operations.NextUserId()
                };
                var added = await operations.AddUser(user);
                if (added == null || added.Code != 1)
                {
                    response.Code = added == null ? CodeEnum.Fail.GetValue() : added.Code;
                    response.Message = added == null ? CodeEnum.Fail.GetDesc() : added.Message;
                    return response;
                }
            }

            if (user.IsUserLoginOff)
            {
                return Fail(response, "开卡用户不可用");
            }
            if (user.Status == Status.Freezed)
            {
                response.Code = CodeEnum.UserIsFreezeForLogin.GetValue();
                response.Message = CodeEnum.UserIsFreezeForLogin.GetDesc();
                return response;
            }

            var mallCard = await GetNormalCard(request.MallID, user.ID, operations);
            // 有可用正常卡时，不因历史冻结卡拒绝领卡。
            if ((mallCard == null || string.IsNullOrWhiteSpace(mallCard.CardNo))
                && await operations.LoadCard(request.MallID, user.ID, Status.Freezed) != null)
            {
                response.Code = CodeEnum.MallCardIsFreezed.GetValue();
                response.Message = CodeEnum.MallCardIsFreezed.GetDesc();
                return response;
            }

            if ((mallCard == null || string.IsNullOrWhiteSpace(mallCard.CardNo)) && scope?.IsGroup == true && await operations.FindGroupMember(scope, user.ID) != null)
            {
                await operations.ActivateMember(request.MallID, user.ID);
                mallCard = await GetNormalCard(request.MallID, user.ID, operations);
                if (mallCard == null || string.IsNullOrWhiteSpace(mallCard.CardNo))
                    return Fail(response, "集团会员激活尚未完成，请重试");
            }
            if (mallCard == null || string.IsNullOrWhiteSpace(mallCard.CardNo))
            {
                var required = (config.AliPayOpenCardFieldList ?? new List<AliPayOpenCardFieldConfig>())
                    .Where(t => t.IsOpenCard && t.IsMust)
                    .Select(ToFormKey)
                    .Where(t => t != null)
                    .ToList();
                if (AliPayOpenCardRules.MissingRequired(form, required).Count > 0)
                {
                    return Fail(response, "开卡必填字段不满足");
                }
            }

            if (!await BindUser(request.MallID, user.ID, projectConfig.ID, platformUserId, operations))
            {
                return Fail(response, "支付宝用户绑定失败，请重试");
            }

            int postCode = 0;
            var isNewMember = false;
            string externalCardNo;
            string point;
            string level;
            string openDate;

            if (mallCard != null && !string.IsNullOrWhiteSpace(mallCard.CardNo))
            {
                isNewMember = false;
                externalCardNo = mallCard.CardNo;
                point = FormatPoint(mallCard.Bonus);
                level = await operations.LoadCardTitle(request.MallID, mallCard.CardTypeID);
                openDate = mallCard.CreateTime.ToString(DateFormat);
            }
            else
            {
                var post = await PostLocalCard(user.ID, platformUserId, form, source, operations);
                postCode = post == null ? 0 : post.Code;
                operations.Trace("PostMallCard", postCode);
                if (post == null || (post.Code != 1
                    && post.Code != CodeEnum.UserIsMember.GetValue()
                    && post.Code != CodeEnum.MallCardOpenProcessing.GetValue()))
                {
                    response.Code = post == null ? CodeEnum.Fail.GetValue() : post.Code;
                    response.Message = post == null ? CodeEnum.Fail.GetDesc() : post.Message;
                    return response;
                }

                mallCard = await GetNormalCard(request.MallID, user.ID, operations);
                isNewMember = true;
                if (mallCard != null && !string.IsNullOrWhiteSpace(mallCard.CardNo))
                {
                    externalCardNo = mallCard.CardNo;
                    point = FormatPoint(mallCard.Bonus);
                    level = await operations.LoadCardTitle(request.MallID, mallCard.CardTypeID);
                    openDate = mallCard.CreateTime.ToString(DateFormat);
                }
                else
                {
                    var id = await operations.NextRecordId();
                    externalCardNo = AliPayOpenCardRules.BuildFakeCardNo(id, DateTime.Now);
                    point = "0";
                    level = await GetDefaultCardTitle(request.MallID, operations);
                    if (string.IsNullOrWhiteSpace(level))
                        return Fail(response, "会员卡等级配置不存在或名称为空");
                    openDate = DateTime.Now.ToString(DateFormat);
                    var inserted = await SaveRecord(request, user.ID, platformUserId, externalCardNo, true, id, operations, existing);
                    if (inserted == null)
                    {
                        var raced = await operations.LoadRecord(request.MallID, request.BizCardNo);
                        if (raced != null && raced.Status != Status.Normal)
                        {
                            return Fail(response, "开卡记录不可用");
                        }
                        return await RespondFromRecord(response, request, raced, postCode, projectConfig.ID, config, source, operations);
                    }
                    return await Success(response, request, externalCardNo, openDate, level, point, true, false, inserted, operations);
                }
            }

            if (string.IsNullOrWhiteSpace(level))
                return Fail(response, "会员卡等级配置不存在或名称为空");
            var record = await SaveRecord(request, user.ID, platformUserId, externalCardNo, isNewMember, 0, operations, existing);
            if (record == null)
            {
                var raced = await operations.LoadRecord(request.MallID, request.BizCardNo);
                if (raced != null && raced.Status != Status.Normal)
                {
                    return Fail(response, "开卡记录不可用");
                }
                return await RespondFromRecord(response, request, raced, postCode, projectConfig.ID, config, source, operations);
            }
            return await Success(response, request, externalCardNo, openDate, level, point, isNewMember, false, record, operations);
        }

        private static bool TryParseOpenCardSource(string outString,
            out (long MallID, int BusinessSourceID, string BusinessSourceData, DataSource DataSource) source)
        {
            source = default;
            if (string.IsNullOrWhiteSpace(outString)) return false;
            // 组件原文不重复解码，保留活动串中的 +、%24；原生链接兼容整体 URL 编码。
            var value = outString.Contains('$') ? outString : WebUtility.UrlDecode(outString);
            if (value.Length > 1024) return false;
            var parts = value.Split(new[] { '$' }, 7);
            if ((parts.Length != 4 && parts.Length != 7)
                || !long.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var mallId) || mallId <= 0
                || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var businessSourceId) || businessSourceId <= 0
                || !int.TryParse(parts[3], NumberStyles.None, CultureInfo.InvariantCulture, out var dataSource) || dataSource <= 0
                || !System.Enum.IsDefined(typeof(DataSource), dataSource))
            {
                return false;
            }
            source = (mallId, businessSourceId, parts[2], (DataSource)dataSource);
            return true;
        }

        private static async Task<ResponseModel<AliPayOpenCardResponse>> RespondFromRecord(ResponseModel<AliPayOpenCardResponse> response,
            AliPayOpenCardRequest request, MallCardDistributeRecord record, int? postCode, long projectId, AliPayCRMConfig config,
            (long MallID, int BusinessSourceID, string BusinessSourceData, DataSource DataSource) source, AliPayOpenCardOperations operations)
        {
            if (record == null)
            {
                operations.Trace("idempotentRecordMissing", true);
                return Fail(response, "开卡记录缺失，请重试");
            }
            var platformUserId = string.IsNullOrWhiteSpace(request.UserId) ? request.OpenId : request.UserId;
            var form = AliPayOpenCardRules.ParseForm(request.UserInfo);
            var user = await operations.LoadUser(record.UserID);
            if (user == null || user.Status == Status.Deleted || user.IsUserLoginOff)
            {
                return Fail(response, "原开卡用户不可用");
            }
            if (record.OpenID != platformUserId || user.ProjectType != projectId
                || string.IsNullOrWhiteSpace(form.Mobile) || user.Mobile != form.Mobile)
            {
                response.Code = CodeEnum.ParamsError.GetValue();
                response.Message = "开卡重试身份不匹配";
                return response;
            }
            var card = await GetNormalCard(request.MallID, record.UserID, operations);
            var rejected = await RejectFrozenReplay(response, request.MallID, user, card, operations);
            if (rejected != null)
            {
                return rejected;
            }
            if ((card == null || string.IsNullOrWhiteSpace(card.CardNo)) && operations.Scope?.IsGroup == true
                && await operations.FindGroupMember(operations.Scope, user.ID) != null)
            {
                await operations.ActivateMember(request.MallID, user.ID);
                card = await GetNormalCard(request.MallID, user.ID, operations);
                if (card == null || string.IsNullOrWhiteSpace(card.CardNo))
                    return Fail(response, "集团会员激活尚未完成，请重试");
            }
            var missingCard = card == null || string.IsNullOrWhiteSpace(card.CardNo);
            var reopen = missingCard && !postCode.HasValue
                && !await operations.HasPendingOpenCard(request.MallID, user.ID, form.Mobile);
            if (reopen)
            {
                var template = await operations.LoadTemplate(request.MallID);
                if (string.IsNullOrWhiteSpace(template?.RefID))
                    return Fail(response, "商场支付宝会员卡配置未完成");
                if (template.RefID != request.TemplateId)
                {
                    response.Code = CodeEnum.ParamsError.GetValue();
                    response.Message = CodeEnum.ParamsError.GetDesc();
                    return response;
                }
                var required = (config.AliPayOpenCardFieldList ?? new List<AliPayOpenCardFieldConfig>())
                    .Where(t => t.IsOpenCard && t.IsMust).Select(ToFormKey).Where(t => t != null).ToList();
                if (AliPayOpenCardRules.MissingRequired(form, required).Count > 0)
                    return Fail(response, "开卡必填字段不满足");
                try
                {
                    operations.InterceptRegister(request.MallID, form.Mobile);
                }
                catch (AliPayOpenCardBlacklistException ex)
                {
                    return Fail(response, ex.Message);
                }
            }
            if (!await BindUser(request.MallID, user.ID, projectId, platformUserId, operations))
            {
                return Fail(response, "支付宝用户绑定失败，请重试");
            }
            if (missingCard && record.ExternalCardRewritten && AliPayOpenCardRules.IsFakeCardNo(record.RefID))
            {
                var now = DateTime.Now;
                if (!await operations.ResetExternalCardRewrite(record, now))
                    return Fail(response, "开卡记录已变化，请重试");
                record.ExternalCardRewritten = false;
                if (now > record.UpdateTime) record.UpdateTime = now;
            }
            if (reopen)
            {
                operations.Trace("reopenLocalCard", true);
                var post = await PostLocalCard(user.ID, platformUserId, form, source, operations);
                postCode = post?.Code ?? 0;
                operations.Trace("PostMallCard", postCode.Value);
                if (post == null || (post.Code != 1 && post.Code != CodeEnum.UserIsMember.GetValue()
                    && post.Code != CodeEnum.MallCardOpenProcessing.GetValue()))
                {
                    response.Code = post == null ? CodeEnum.Fail.GetValue() : post.Code;
                    response.Message = post == null ? CodeEnum.Fail.GetDesc() : post.Message;
                    return response;
                }
            }
            card = await GetNormalCard(request.MallID, record.UserID, operations);
            string externalCardNo;
            string point;
            string level;
            string openDate;
            var real = card != null && !string.IsNullOrWhiteSpace(card.CardNo);
            if (real)
            {
                externalCardNo = card.CardNo;
                point = FormatPoint(card.Bonus);
                level = await operations.LoadCardTitle(request.MallID, card.CardTypeID);
                openDate = card.CreateTime.ToString(DateFormat);
            }
            else
            {
                externalCardNo = record.RefID;
                point = "0";
                level = await GetDefaultCardTitle(request.MallID, operations);
                openDate = record.CreateTime.ToString(DateFormat);
            }
            if (postCode.HasValue && !reopen)
            {
                operations.Trace("PostMallCard", postCode.Value);
            }
            return await Success(response, request, externalCardNo, openDate, level, point, record.IsNewMember, true, record, operations);
        }

        private static async Task<UserLoginCModelResponse> PostLocalCard(long userId, string platformUserId, AliPayOpenCardForm form,
            (long MallID, int BusinessSourceID, string BusinessSourceData, DataSource DataSource) source, AliPayOpenCardOperations operations)
        {
            var userInfo = await operations.LoadUserInfo(userId);
            return await operations.PostCard(new MallCardPostRequestV2
            {
                UserInfo = Newtonsoft.Json.JsonConvert.SerializeObject(BuildUserInfo(form, userInfo)),
                MallCardPostCModel = new MallCardPostCModel
                {
                    UID = userId,
                    MallID = source.MallID,
                    Mobile = form.Mobile,
                    SNSType = SNSType.AliPay,
                    OauthID = platformUserId,
                    DataSource = source.DataSource,
                    BusinessSourceID = source.BusinessSourceID,
                    BusinessSourceData = source.BusinessSourceData
                }
            });
        }

        private static async Task<ResponseModel<AliPayOpenCardResponse>> Success(ResponseModel<AliPayOpenCardResponse> response, AliPayOpenCardRequest request, string externalCardNo, string openDate, string level, string point, bool isNewMember, bool idempotent, MallCardDistributeRecord record, AliPayOpenCardOperations operations)
        {
            if (string.IsNullOrWhiteSpace(level))
                return Fail(response, "会员卡等级配置不存在或名称为空");
            var acceptedAt = DateTime.Now;
            async Task<bool> Accept()
            {
                if (await operations.LoadBinding(request.MallID, record.UserID, record.OpenID) == null) return false;
                if (operations.Scope != null)
                {
                    operations.Scope.Stamp(record);
                    record.AliPayTemplateID = request.TemplateId;
                }
                acceptedAt = DateTime.Now;
                await ThirdPartAgentOnline.AliPayGroupCardCoordinator.CheckLockAsync();
                return await operations.MarkOpenAccepted(record, acceptedAt);
            }
            var accepted = operations.Scope?.IsGroup == true
                ? await operations.WithGroupLock(operations.Scope, record.OpenID, Accept)
                : await Accept();
            if (!accepted)
                return Fail(response, "开卡记录保存失败，请重试");
            if (record.UserID_Bac > 0 && record.UserID_Bac != record.UserID)
                await operations.ClearPreviousCardRelations(record, acceptedAt);
            var fake = AliPayOpenCardRules.IsFakeCardNo(externalCardNo);
            operations.Trace("idempotent", idempotent);
            operations.Trace("IsNewMember", isNewMember);
            operations.Trace("cardNoKind", fake ? "fake" : "real");
            response.Code = 1;
            response.Data = new AliPayOpenCardResponse
            {
                CardInfo = new AliPayOpenCardInfo
                {
                    BizCardNo = request.BizCardNo,
                    ExternalCardNo = externalCardNo,
                    OpenDate = openDate,
                    ValidDate = ValidDate,
                    Level = level,
                    Point = point,
                    TemplateId = request.TemplateId
                },
                OpenCardExtInfo = new AliPayOpenCardExtInfo
                {
                    IsNewMember = isNewMember
                }
            };
            return response;
        }

        private static async Task<MallCardDistributeRecord> SaveRecord(AliPayOpenCardRequest request, long userId, string platformUserId, string externalCardNo, bool isNewMember, long preparedId, AliPayOpenCardOperations operations, MallCardDistributeRecord previous)
        {
            var id = previous != null ? previous.ID : preparedId > 0 ? preparedId : await operations.NextRecordId();
            var record = new MallCardDistributeRecord
            {
                ID = id,
                MallID = request.MallID,
                UserID = userId,
                MsgID = request.BizCardNo,
                RefID = externalCardNo,
                OpenID = platformUserId,
                SNSType = SNSType.AliPay,
                IsNewMember = isNewMember
            };
            operations.Scope?.Stamp(record);
            record.AliPayTemplateID = request.TemplateId;
            if (previous != null)
            {
                record.UserID_Bac = previous.UserID_Bac > 0 ? previous.UserID_Bac : previous.UserID;
                record.CreateTime = previous.CreateTime;
                return await operations.ReplaceRecord(previous, record) ? record : null;
            }
            try
            {
                await operations.InsertRecord(record);
                return record;
            }
            catch (MongoWriteException ex) when (ex.WriteError != null && ex.WriteError.Code == 11000)
            {
                return null;
            }
        }

        private static async Task<bool> BindUser(long mallId, long userId, long projectId, string platformUserId, AliPayOpenCardOperations operations)
        {
            await operations.BindUser(projectId, mallId, userId, platformUserId);
            var binding = await operations.LoadBinding(mallId, userId, platformUserId);
            operations.Trace("userSNSBound", binding != null);
            return binding != null;
        }

        private static async Task<ResponseModel<AliPayOpenCardResponse>> RejectFrozenReplay(ResponseModel<AliPayOpenCardResponse> response, long mallId, Mc.Mall.Entity.User user, MallCard normalCard, AliPayOpenCardOperations operations)
        {
            var frozenCard = normalCard != null && !string.IsNullOrWhiteSpace(normalCard.CardNo)
                ? null : await operations.LoadCard(mallId, user.ID, Status.Freezed);
            var freeze = AliPayOpenCardRules.ClassifyReplayFreeze(user.Status == Status.Freezed, frozenCard != null);
            if (freeze == AliPayReplayFreeze.User)
            {
                response.Code = CodeEnum.UserIsFreezeForLogin.GetValue();
                response.Message = CodeEnum.UserIsFreezeForLogin.GetDesc();
                return response;
            }
            if (freeze == AliPayReplayFreeze.MallCard)
            {
                response.Code = CodeEnum.MallCardIsFreezed.GetValue();
                response.Message = CodeEnum.MallCardIsFreezed.GetDesc();
                return response;
            }
            return null;
        }

        private static Task<MallCard> GetNormalCard(long mallId, long userId, AliPayOpenCardOperations operations)
        {
            return operations.LoadCard(mallId, userId, Status.Normal);
        }

        private static Task<string> GetDefaultCardTitle(long mallId, AliPayOpenCardOperations operations)
        {
            return operations.LoadDefaultTitle(mallId);
        }

        private static Dictionary<string, string> BuildUserInfo(AliPayOpenCardForm form, UserInfo userInfo)
        {
            var data = new Dictionary<string, string>();
            if (string.IsNullOrWhiteSpace(userInfo?.UserName) && !string.IsNullOrWhiteSpace(form.Name))
            {
                data["UserName"] = form.Name;
            }
            if ((userInfo == null || userInfo.Gender == null || userInfo.Gender == GenderType.Unknown) && form.Gender != AliPayFormGender.Unknown)
            {
                var gender = form.Gender == AliPayFormGender.Male ? GenderType.Male : GenderType.Female;
                data["Gender"] = gender.GetValue().ToString();
            }
            if ((userInfo == null || userInfo.Birthday == null) && !string.IsNullOrWhiteSpace(form.Birthday))
            {
                data["Birthday"] = form.Birthday;
            }
            if (string.IsNullOrWhiteSpace(userInfo?.IDNum) && !string.IsNullOrWhiteSpace(form.IdCard))
            {
                data["IDNum"] = form.IdCard;
            }
            if (string.IsNullOrWhiteSpace(userInfo?.Email) && !string.IsNullOrWhiteSpace(form.Email))
            {
                data["Email"] = form.Email;
            }
            if (string.IsNullOrWhiteSpace(userInfo?.Address) && !string.IsNullOrWhiteSpace(form.Address))
            {
                data["Address"] = form.Address;
            }
            return data;
        }

        private static string ToFormKey(AliPayOpenCardFieldConfig field)
        {
            switch (field.Field)
            {
                case AliPayOpenCardField.Mobile: return AliPayOpenCardRules.MobileKey;
                case AliPayOpenCardField.Gender: return AliPayOpenCardRules.GenderKey;
                case AliPayOpenCardField.UserName: return AliPayOpenCardRules.NameKey;
                case AliPayOpenCardField.Birthday: return AliPayOpenCardRules.BirthdayKey;
                case AliPayOpenCardField.IDNum: return AliPayOpenCardRules.IdCardKey;
                case AliPayOpenCardField.Email: return AliPayOpenCardRules.EmailKey;
                case AliPayOpenCardField.Address: return AliPayOpenCardRules.AddressKey;
                default: return null;
            }
        }

        private static string FormatPoint(double bonus)
        {
            return bonus.ToString(CultureInfo.InvariantCulture);
        }

        private static ResponseModel<AliPayOpenCardResponse> Fail(ResponseModel<AliPayOpenCardResponse> response, string message)
        {
            response.Code = CodeEnum.Fail.GetValue();
            response.Message = message;
            return response;
        }
    }
}
