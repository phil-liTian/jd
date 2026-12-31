using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Elasticsearch.Net;
using Mallcoo.Extensions;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.Entity.MemberCard;
using Mc.ClientUser.MQ.Model.PubModel;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using NLog;
using DouyinAuthStatus = Mc.ClientUser.Enum.DouyinAuthStatus;
using DouyinAuthType = Mc.ClientUser.Enum.DouyinAuthType;

namespace Mc.ClientUser.Service
{
    /// <summary>
    /// 抖音无感积分通知接收服务
    /// <para>只负责接收抖音来客推送的商场能力状态、商场可积分门店范围、用户自动积分授权三类通知并落库，
    /// 不做消费匹配、积分计算与退积分；自动积分交易事件通知不在本服务范围内。</para>
    /// </summary>
    public static class DouyinPointsNotifyService
    {
        /// <summary>
        /// 商场开通状态：待生效
        /// </summary>
        private const int MallPointsStatusPending = 1;

        /// <summary>
        /// 商场开通状态：生效中
        /// </summary>
        private const int MallPointsStatusEffective = 2;

        /// <summary>
        /// 商场开通状态：已失效
        /// </summary>
        private const int MallPointsStatusExpired = 3;

        /// <summary>
        /// 用户授权状态：已授权
        /// </summary>
        private const int PointsAuthStatusAuthorized = 1;

        /// <summary>
        /// 用户授权状态：已取消
        /// </summary>
        private const int PointsAuthStatusCancelled = 2;

        /// <summary>
        /// 首次授权
        /// </summary>
        private const int FirstAuthFirst = 1;

        /// <summary>
        /// 再次授权（含取消场景）
        /// </summary>
        private const int FirstAuthAgain = 0;

        private static readonly Logger _logger = NLogFactory.Instance;
        private static readonly MallDouyouPointsAuthRepo mallAuthRepo = RepositoryContainer.Resolve<MallDouyouPointsAuthRepo>();
        private static readonly UserDouyinAuthRecordRepo userAuthRecordRepo = RepositoryContainer.Resolve<UserDouyinAuthRecordRepo>();
        private static readonly UserDouyinAuthRecordHistoryRepo userAuthRecordHistoryRepo = RepositoryContainer.Resolve<UserDouyinAuthRecordHistoryRepo>();
        private static readonly DouyinUserSNSInfoRepo douyinUserSnsInfoRepo = RepositoryContainer.Resolve<DouyinUserSNSInfoRepo>();
        private static readonly DouyinMemberCardConfigRepo douyinMemberCardConfigRepo = RepositoryContainer.Resolve<DouyinMemberCardConfigRepo>();
        private static readonly MallRepo mallRepo = RepositoryContainer.Resolve<MallRepo>();

        #region 商场无感积分能力状态变更通知

        /// <summary>
        /// 接收商家下商场无感积分能力状态变更通知（merchant.member.mall_points_status.notify）
        /// </summary>
        /// <param name="request">抖音原始通知报文</param>
        /// <returns>处理结果，Code=1 表示通知已处理（含重复、较早通知），平台据此停止重推</returns>
        /// <remarks>以 account_id + mall_poi_info.id 判重：命中则按字段级更新状态字段，未命中则新增。
        /// 状态流与门店名单流写入同一条记录但互不覆盖；较早的 change_time 不覆盖较新状态。</remarks>
        public static async Task<ResponseModel> MallPointsStatusNotifyAsync(DouyinMallPointsStatusNotifyRequest request)
        {
            _logger.Info("抖音商场无感积分状态变更通知入参：{0}", JsonConvert.SerializeObject(request));

            var response = new ResponseModel();
            var validateMessage = ValidateMallNotify(request?.AccountId, request?.MallPoiInfo?.Id, request?.ChangeTime);
            if (validateMessage != null)
            {
                return Reject(response, CodeEnum.ParamsError, "商场状态通知", validateMessage, request);
            }
            if (request.Status == null || request.Status < MallPointsStatusPending || request.Status > MallPointsStatusExpired)
            {
                return Reject(response, CodeEnum.ParamsError, "商场状态通知", "status 枚举不支持，仅支持 1待生效 2生效中 3已失效", request);
            }

            var mallId = ConvertCodeToLong(request.MallPoiInfo.Code, "商场状态通知");
            var groupId = await GetGroupIdAsync(mallId);
            var changeTime = FromUnixMilliseconds(request.ChangeTime.Value);
            var changeMsg = GetMallStatusChangeReason(request.ChangeReasonCode);

            var existing = await mallAuthRepo.GetByAccountAndMallRefAsync(request.AccountId, request.MallPoiInfo.Id);
            if (existing == null)
            {
                var entity = new MallDouyouPointsAuth
                {
                    DyAccountId = request.AccountId,
                    MallRefID = request.MallPoiInfo.Id,
                    GroupID = groupId,
                    MallID = mallId,
                    EffectiveStatus = request.Status,
                    EffectiveStartTime = ToLocalDateTimeForSeconds(request.EffectiveStartTime),
                    EffectiveEndTime = ToLocalDateTimeForSeconds(request.EffectiveEndTime),
                    ChangeTime = changeTime,
                    ChangeMsg = changeMsg
                };
                var (inserted, current) = await InsertMallAuthIgnoreDuplicateAsync(entity);
                if (inserted || current == null)
                {
                    _logger.Info("抖音商场无感积分状态变更通知新增成功：DyAccountId={0}, MallRefID={1}, MallID={2}, Status={3}, ChangeTime={4}",
                        request.AccountId, request.MallPoiInfo.Id, mallId, request.Status, changeTime);
                    return response;
                }
                // 并发通知已抢先创建记录，继续按命中记录走更新流程，避免状态回退
                existing = current;
            }

            var compareResult = ComparePlatformTime(existing.ChangeTime, changeTime);
            if (compareResult < 0)
            {
                _logger.Info("抖音商场无感积分状态变更通知为较早通知，不覆盖新状态：ID={0}, 已存ChangeTime={1}, 本次ChangeTime={2}",
                    existing.ID, existing.ChangeTime, changeTime);
                return response;
            }
            if (compareResult == 0)
            {
                if (IsSameMallStatus(existing, request, mallId))
                {
                    _logger.Info("抖音商场无感积分状态变更通知为重复通知，不写库：ID={0}, ChangeTime={1}", existing.ID, changeTime);
                }
                else
                {
                    _logger.Warn("抖音商场无感积分状态变更通知同时间内容冲突，保留原状态：ID={0}, 已存Status={1}/MallID={2}, 本次Status={3}/MallID={4}, ChangeTime={5}",
                        existing.ID, existing.EffectiveStatus, existing.MallID, request.Status, mallId, changeTime);
                }
                return response;
            }

            var update = MallDouyouPointsAuthRepo.Update
                .Set(t => t.MallID, mallId)
                .Set(t => t.GroupID, groupId)
                .Set(t => t.EffectiveStatus, request.Status)
                .Set(t => t.EffectiveStartTime, ToLocalDateTimeForSeconds(request.EffectiveStartTime))
                .Set(t => t.EffectiveEndTime, ToLocalDateTimeForSeconds(request.EffectiveEndTime))
                .Set(t => t.ChangeTime, changeTime)
                .Set(t => t.ChangeMsg, changeMsg)
                .Set(t => t.UpdateTime, DateTime.Now);

            var updateResult = await mallAuthRepo.UpdateOneAsync(t => t.ID == existing.ID && (t.ChangeTime == null || t.ChangeTime < changeTime), update);
            if (updateResult.ModifiedCount > 0)
            {
                _logger.Info("抖音商场无感积分状态变更通知更新成功：ID={0}, MallID={1}, Status={2}, ChangeTime={3}",
                    existing.ID, mallId, request.Status, changeTime);
            }
            else
            {
                _logger.Warn("抖音商场无感积分状态变更通知并发更新被时间守卫拦截，本次不覆盖：ID={0}, 本次ChangeTime={1}",
                    existing.ID, changeTime);
            }
            return response;
        }

        #endregion

        #region 商场内可积分门店范围变更通知

        /// <summary>
        /// 接收商场内可积分门店范围变更通知（merchant.member.mall_scorable_store.notify）
        /// </summary>
        /// <param name="request">抖音原始通知报文</param>
        /// <returns>处理结果，Code=1 表示通知已处理（含重复、较早通知）</returns>
        /// <remarks>以 account_id + mall_poi_info.id 判重：命中则整体替换门店名单，未命中则新增。
        /// 门店名单每次为全量语义，空列表表示清空；只更新 ShopList，不触碰状态流字段。</remarks>
        public static async Task<ResponseModel> MallScorableStoreNotifyAsync(DouyinMallScorableStoreNotifyRequest request)
        {
            _logger.Info("抖音商场可积分门店范围变更通知入参：{0}", JsonConvert.SerializeObject(request));

            var response = new ResponseModel();
            var validateMessage = ValidateMallNotify(request?.AccountId, request?.MallPoiInfo?.Id, request?.ChangeTime);
            if (validateMessage != null)
            {
                return Reject(response, CodeEnum.ParamsError, "门店范围通知", validateMessage, request);
            }

            var invalidStoreMessage = ValidateScorableStoreList(request.ScorableStoreList);
            if (invalidStoreMessage != null)
            {
                return Reject(response, CodeEnum.ParamsError, "门店范围通知", invalidStoreMessage, request);
            }

            var mallId = ConvertCodeToLong(request.MallPoiInfo.Code, "门店范围通知");
            var groupId = await GetGroupIdAsync(mallId);
            var changeTime = FromUnixMilliseconds(request.ChangeTime.Value);
            var changeMsg = GetStoreChangeReason(request.ChangeReasonCode);
            var shopList = BuildShopList(request.ScorableStoreList, changeTime, changeMsg);

            var existing = await mallAuthRepo.GetByAccountAndMallRefAsync(request.AccountId, request.MallPoiInfo.Id);
            if (existing == null)
            {
                var entity = new MallDouyouPointsAuth
                {
                    DyAccountId = request.AccountId,
                    MallRefID = request.MallPoiInfo.Id,
                    GroupID = groupId,
                    MallID = mallId,
                    ShopList = shopList
                };
                var (inserted, current) = await InsertMallAuthIgnoreDuplicateAsync(entity);
                if (inserted || current == null)
                {
                    _logger.Info("抖音商场可积分门店范围变更通知新增成功：DyAccountId={0}, MallRefID={1}, MallID={2}, 门店数={3}, ChangeTime={4}",
                        request.AccountId, request.MallPoiInfo.Id, mallId, shopList.Count, changeTime);
                    return response;
                }
                existing = current;
            }

            var storedShopChangeTime = GetShopListChangeTime(existing.ShopList);
            var compareResult = ComparePlatformTime(storedShopChangeTime, changeTime);
            if (compareResult < 0)
            {
                _logger.Info("抖音商场可积分门店范围变更通知为较早通知，不覆盖新名单：ID={0}, 已存门店变更时间={1}, 本次ChangeTime={2}",
                    existing.ID, storedShopChangeTime, changeTime);
                return response;
            }
            if (compareResult == 0)
            {
                if (IsSameShopList(existing.ShopList, shopList))
                {
                    _logger.Info("抖音商场可积分门店范围变更通知为重复通知，不写库：ID={0}, ChangeTime={1}", existing.ID, changeTime);
                }
                else
                {
                    _logger.Warn("抖音商场可积分门店范围变更通知同时间内容冲突，保留原名单：ID={0}, 已存门店数={1}, 本次门店数={2}, ChangeTime={3}",
                        existing.ID, existing.ShopList?.Count ?? 0, shopList.Count, changeTime);
                }
                return response;
            }

            // 名单流与状态流共用一条记录：只替换 ShopList 与项目字段，不写 EffectiveStatus/ChangeTime，避免互相清空
            var updated = await ApplyShopListAsync(existing, mallId, groupId, shopList, changeTime);
            if (updated)
            {
                _logger.Info("抖音商场可积分门店范围变更通知更新成功：ID={0}, MallID={1}, 门店数={2}, ChangeTime={3}",
                    existing.ID, mallId, shopList.Count, changeTime);
            }
            else
            {
                _logger.Warn("抖音商场可积分门店范围变更通知未写入：内容一致或并发下已由更晚名单覆盖。ID={0}, 本次ChangeTime={1}",
                    existing.ID, changeTime);
            }
            return response;
        }

        #endregion

        #region 用户自动积分授权状态变更通知

        /// <summary>
        /// 接收用户自动积分授权状态变更通知（merchant.member.points_auth.notify）
        /// </summary>
        /// <param name="request">抖音原始通知报文</param>
        /// <returns>处理结果，Code=1 表示通知已处理；未匹配到抖音会员绑定时返回失败，平台可按退避重试</returns>
        /// <remarks>以 account_id + open_id 反查抖音会员绑定确定猫酷用户与项目，命中已有授权记录则更新，
        /// 未命中则新增；每次命中都追加一条历史快照。较早的 change_time 不覆盖较新状态。</remarks>
        public static async Task<ResponseModel> PointsAuthNotifyAsync(DouyinPointsAuthNotifyRequest request)
        {
            _logger.Info("抖音用户自动积分授权状态变更通知入参：{0}", JsonConvert.SerializeObject(request));

            var response = new ResponseModel();
            if (string.IsNullOrWhiteSpace(request?.OpenId) || string.IsNullOrWhiteSpace(request.AccountId))
            {
                return Reject(response, CodeEnum.ParamsError, "用户授权通知", "open_id、account_id 不能为空", request);
            }
            if (request.ChangeTime == null || request.ChangeTime <= 0)
            {
                return Reject(response, CodeEnum.ParamsError, "用户授权通知", "change_time 不能为空", request);
            }
            if (request.Status != PointsAuthStatusAuthorized && request.Status != PointsAuthStatusCancelled)
            {
                return Reject(response, CodeEnum.ParamsError, "用户授权通知", "status 枚举不支持，仅支持 1已授权 2已取消", request);
            }

            // 抖音授权按「用户 + 商家总部账户」关联既有会员绑定：绑定即决定猫酷用户与原项目（如果退会的时候 会先退会 在解除无感授权，会导致失败）
            DouyinUserSNSInfo binding = null;
            if (request.Status == 2)
            {
                binding = await douyinUserSnsInfoRepo.GetAsync(
                    x => x.OpenId == request.OpenId && x.AccountId == request.AccountId,sortExp:x=>x.ID, sortType:SortType.Descending,
                    readPreference: ReadPreference.PrimaryPreferred);
            }
            else
            {
                binding = await douyinUserSnsInfoRepo.GetAsync(
                    x => x.OpenId == request.OpenId && x.AccountId == request.AccountId && x.Status == Status.Normal,
                    readPreference: ReadPreference.PrimaryPreferred);
            }
            if (binding == null)
            {
                response.Code = CodeEnum.Fail.GetValue();
                response.Message = "未匹配到抖音会员绑定，通知暂不落库";
                _logger.Warn("抖音用户自动积分授权状态变更通知未匹配到会员绑定：AccountId={0}, OpenId={1}, ChangeTime={2}",
                    request.AccountId, request.OpenId, request.ChangeTime);
                return response;
            }

            var eventTime = FromUnixMilliseconds(request.ChangeTime.Value);
            var authStatus = (DouyinAuthStatus)request.Status;
            var eventReason = GetPointsAuthChangeReason(request.ChangeReasonCode);
            var groupId = binding.GroupID ?? 0;
            var accountId = request.AccountId;
            var memberCardConfig = await douyinMemberCardConfigRepo.GetLatestByAccountIdAsync(accountId);
            var userBusinessId = memberCardConfig?.UserBusinessID ?? 0;
            if (userBusinessId <= 0)
            {
                _logger.Warn("抖音用户自动积分授权状态变更通知未解析到会员池：AccountId={0}, MallID={1}, OpenId={2}",
                    accountId, binding.MallID, request.OpenId);
            }

            var existing = await userAuthRecordRepo.GetByRefAsync(binding.MallID, request.OpenId, DouyinAuthType.SelfPoints, binding.UserID, accountId);
            if (existing == null)
            {
                var entity = new UserDouyinAuthRecord
                {
                    GroupID = groupId,
                    MallID = binding.MallID,
                    UserID = binding.UserID,
                    AccountID = accountId,
                    UserBusinessID = userBusinessId,
                    RefID = request.OpenId,
                    AuthType = DouyinAuthType.SelfPoints,
                    AuthStatus = authStatus,
                    EventTime = eventTime,
                    EventReason = eventReason
                };
                var (inserted, current) = await InsertUserAuthRecordIgnoreDuplicateAsync(entity);
                if (inserted || current == null)
                {
                    var firstAuthOnInsert = await ResolveFirstAuthAsync(authStatus, binding.MallID, request.OpenId,binding.UserID);
                    PublishDouyinUserAuth(entity, request.ChangeReasonCode, firstAuthOnInsert);
                    await AppendUserAuthHistoryAsync(entity);
                    _logger.Info("抖音用户自动积分授权状态变更通知新增成功：UserID={0}, MallID={1}, AccountID={2}, UserBusinessID={3}, OpenId={4}, AuthStatus={5}, FirstAuth={6}, EventTime={7}",
                        entity.UserID, entity.MallID, entity.AccountID, entity.UserBusinessID, entity.RefID, authStatus, firstAuthOnInsert, eventTime);
                    return response;
                }
                existing = current;
            }

            var compareResult = ComparePlatformTime(existing.EventTime, eventTime);
            if (compareResult <= 0)
            {
                if (compareResult == 0 && existing.AuthStatus != authStatus)
                {
                    _logger.Warn("抖音用户自动积分授权状态变更通知同时间内容冲突，保留原状态：ID={0}, 已存AuthStatus={1}, 本次AuthStatus={2}, EventTime={3}",
                        existing.ID, existing.AuthStatus, authStatus, eventTime);
                }
                else
                {
                    _logger.Info("抖音用户自动积分授权状态变更通知为重复或较早通知，不覆盖主记录：ID={0}, 已存EventTime={1}, 本次EventTime={2}",
                        existing.ID, existing.EventTime, eventTime);
                }
                await AppendUserAuthHistoryAsync(existing);
                return response;
            }

            // 在写入本次历史前判断是否首次授权，避免把本次授权计入历史
            var firstAuth = await ResolveFirstAuthAsync(authStatus, binding.MallID, request.OpenId,binding.UserID);

            var update = UserDouyinAuthRecordRepo.Update
                .Set(t => t.GroupID, groupId)
                .Set(t => t.MallID, binding.MallID)
                .Set(t => t.UserID, binding.UserID)
                .Set(t => t.AccountID, accountId)
                .Set(t => t.UserBusinessID, userBusinessId)
                .Set(t => t.AuthStatus, authStatus)
                .Set(t => t.EventTime, eventTime)
                .Set(t => t.EventReason, eventReason)
                .Set(t => t.UpdateTime, DateTime.Now);

            var updateResult = await userAuthRecordRepo.UpdateOneAsync(t => t.ID == existing.ID && t.EventTime < eventTime, update);
            if (updateResult.ModifiedCount > 0)
            {
                existing.GroupID = groupId;
                existing.MallID = binding.MallID;
                existing.UserID = binding.UserID;
                existing.AccountID = accountId;
                existing.UserBusinessID = userBusinessId;
                existing.AuthStatus = authStatus;
                existing.EventTime = eventTime;
                existing.EventReason = eventReason;
                existing.UpdateTime = DateTime.Now;
                _logger.Info("抖音用户自动积分授权状态变更通知更新成功：ID={0}, UserID={1}, MallID={2}, AccountID={3}, UserBusinessID={4}, AuthStatus={5}, FirstAuth={6}, EventTime={7}",
                    existing.ID, binding.UserID, binding.MallID, accountId, userBusinessId, authStatus, firstAuth, eventTime);
            }
            else
            {
                // 并发下已由更晚的通知写入，按最新主记录追加快照，避免历史与主记录不一致
                _logger.Warn("抖音用户自动积分授权状态变更通知并发更新被变更时间守卫拦截，本次不覆盖：ID={0}, 本次EventTime={1}",
                    existing.ID, eventTime);
                var latest = await userAuthRecordRepo.GetByRefAsync(binding.MallID, request.OpenId, DouyinAuthType.SelfPoints, binding.UserID, accountId);
                if (latest != null)
                {
                    existing = latest;
                }
            }
            PublishDouyinUserAuth(existing, request.ChangeReasonCode, firstAuth);
            await AppendUserAuthHistoryAsync(existing);
            return response;
        }

        #endregion

        #region 落库与判重辅助

        /// <summary>
        /// 新增商场积分授权记录，唯一索引冲突时返回已存在的记录由调用方转更新
        /// </summary>
        /// <param name="entity">待新增记录</param>
        /// <returns>inserted=true 表示新增成功；inserted=false 时 current 为并发写入的已存在记录</returns>
        private static async Task<(bool inserted, MallDouyouPointsAuth current)> InsertMallAuthIgnoreDuplicateAsync(MallDouyouPointsAuth entity)
        {
            try
            {
                await mallAuthRepo.InsertAsync(entity);
                return (true, null);
            }
            catch (MongoWriteException ex) when (IsDuplicateKey(ex))
            {
                _logger.Warn("商场积分授权记录并发插入冲突，转更新已有记录：DyAccountId={0}, MallRefID={1}", entity.DyAccountId, entity.MallRefID);
                var current = await mallAuthRepo.GetByAccountAndMallRefAsync(entity.DyAccountId, entity.MallRefID);
                return (false, current);
            }
        }

        /// <summary>
        /// 新增用户授权记录，唯一索引冲突时返回已存在的记录由调用方转更新
        /// </summary>
        /// <param name="entity">待新增记录</param>
        /// <returns>inserted=true 表示新增成功；inserted=false 时 current 为并发写入的已存在记录</returns>
        private static async Task<(bool inserted, UserDouyinAuthRecord current)> InsertUserAuthRecordIgnoreDuplicateAsync(UserDouyinAuthRecord entity)
        {
            try
            {
                await userAuthRecordRepo.InsertAsync(entity);
                return (true, null);
            }
            catch (MongoWriteException ex) when (IsDuplicateKey(ex))
            {
                _logger.Warn("用户抖音授权记录并发插入冲突，转更新已有记录：MallID={0}, OpenId={1}", entity.MallID, entity.RefID);
                var current = await userAuthRecordRepo.GetByRefAsync(entity.MallID, entity.RefID, entity.AuthType, entity.UserID, entity.AccountID);
                return (false, current);
            }
        }

        /// <summary>
        /// 以记录版本（UpdateTime）为乐观锁写入门店名单，冲突时重读并按名单平台时间重新判定
        /// </summary>
        /// <param name="existing">读取到的商场授权记录，作为版本基线</param>
        /// <param name="mallId">本次通知的项目ID</param>
        /// <param name="groupId">项目所属集团ID</param>
        /// <param name="shopList">本次通知的完整门店名单</param>
        /// <param name="changeTime">本次通知的门店范围变更时间</param>
        /// <returns>true 表示名单已写入或已与本次内容一致；false 表示被更晚的名单覆盖而放弃写入</returns>
        /// <remarks>状态流也会更新记录，因此首次版本冲突不代表名单冲突：重读后仅当最新名单时间不早于本次才继续写入。</remarks>
        private static async Task<bool> ApplyShopListAsync(MallDouyouPointsAuth existing, long mallId, long groupId, List<ShopAuthInfo> shopList, DateTime changeTime)
        {
            for (var attempt = 0; attempt < 2; attempt++)
            {
                var update = MallDouyouPointsAuthRepo.Update
                    .Set(t => t.MallID, mallId)
                    .Set(t => t.GroupID, groupId)
                    .Set(t => t.ShopList, shopList)
                    .Set(t => t.UpdateTime, DateTime.Now);

                var updateResult = await mallAuthRepo.UpdateOneAsync(t => t.ID == existing.ID && t.UpdateTime == existing.UpdateTime, update);
                if (updateResult.ModifiedCount > 0)
                {
                    return true;
                }

                var latest = await mallAuthRepo.GetByAccountAndMallRefAsync(existing.DyAccountId, existing.MallRefID);
                if (latest == null)
                {
                    return false;
                }
                if (IsSameShopList(latest.ShopList, shopList))
                {
                    return true;
                }
                if (ComparePlatformTime(GetShopListChangeTime(latest.ShopList), changeTime) <= 0)
                {
                    return false;
                }
                existing = latest;
            }
            return false;
        }

        /// <summary>
        /// 追加上一条用户授权记录快照到历史集合
        /// </summary>
        /// <param name="source">处理后的主记录</param>
        private static async Task AppendUserAuthHistoryAsync(UserDouyinAuthRecord source)
        {
            var history = new UserDouyinAuthRecordHistory
            {
                GroupID = source.GroupID,
                MallID = source.MallID,
                UserID = source.UserID,
                AccountID = source.AccountID,
                UserBusinessID = source.UserBusinessID,
                RefID = source.RefID,
                AuthType = source.AuthType,
                AuthStatus = source.AuthStatus,
                EventTime = source.EventTime,
                EventReason = source.EventReason
            };
            await userAuthRecordHistoryRepo.InsertAsync(history);
            _logger.Info("抖音用户授权记录追加历史快照成功：主记录ID={0}, OpenId={1}, AuthStatus={2}, EventTime={3}",
                source.ID, source.RefID, source.AuthStatus, source.EventTime);
        }

        private static bool IsDuplicateKey(MongoWriteException ex)
        {
            return ex.WriteError != null && ex.WriteError.Category == ServerErrorCategory.DuplicateKey;
        }

        #endregion

        #region 校验、转换与枚举文案

        /// <summary>
        /// 校验商场类通知的公共必填项
        /// </summary>
        /// <returns>校验不通过时返回失败原因，通过时返回 null</returns>
        private static string ValidateMallNotify(string accountId, string mallRefId, long? changeTime)
        {
            if (string.IsNullOrWhiteSpace(accountId))
            {
                return "account_id 不能为空";
            }
            if (string.IsNullOrWhiteSpace(mallRefId))
            {
                return "mall_poi_info.id 不能为空";
            }
            if (changeTime == null || changeTime <= 0)
            {
                return "change_time 不能为空";
            }
            return null;
        }

        /// <summary>
        /// 校验可积分门店名单：协议要求门店 POI ID 必填且列表内不重复
        /// </summary>
        /// <returns>校验不通过时返回失败原因，通过时返回 null</returns>
        private static string ValidateScorableStoreList(List<DouyinPointsPoiInfo> storeList)
        {
            if (storeList == null || storeList.Count == 0)
            {
                return null;
            }
            if (storeList.Any(x => x == null || string.IsNullOrWhiteSpace(x.Id)))
            {
                return "scorable_store_list 中门店 POI ID 不能为空";
            }
            var distinctCount = storeList.Select(x => x.Id.Trim()).Distinct().Count();
            if (distinctCount != storeList.Count)
            {
                return "scorable_store_list 中门店 POI ID 不允许重复";
            }
            return null;
        }

        /// <summary>
        /// 组装可积分门店名单，编码转 long 失败时写 0 且保留该门店
        /// </summary>
        private static List<ShopAuthInfo> BuildShopList(List<DouyinPointsPoiInfo> storeList, DateTime changeTime, string changeMsg)
        {
            var shopList = new List<ShopAuthInfo>();
            if (storeList == null)
            {
                return shopList;
            }
            foreach (var store in storeList)
            {
                shopList.Add(new ShopAuthInfo
                {
                    ShopRefID = store.Id,
                    ShopID = ConvertCodeToLong(store.Code, "门店范围通知"),
                    ChangeTime = changeTime,
                    ChangeMsg = changeMsg,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now
                });
            }
            return shopList;
        }

        /// <summary>
        /// 取门店名单中最新的平台变更时间，名单为空时返回 null
        /// </summary>
        private static DateTime? GetShopListChangeTime(List<ShopAuthInfo> shopList)
        {
            if (shopList == null || shopList.Count == 0)
            {
                return null;
            }
            var times = shopList.Where(x => x != null && x.ChangeTime.HasValue).Select(x => x.ChangeTime.Value).ToList();
            return times.Count == 0 ? (DateTime?)null : times.Max();
        }

        /// <summary>
        /// 比较平台变更时间，判断本次通知相对已保存状态是更新、重复还是更早
        /// </summary>
        /// <param name="storedTime">已保存的平台变更时间，为空视为未收到过</param>
        /// <param name="incomingTime">本次通知的平台变更时间</param>
        /// <returns>小于 0 表示本次更早（不覆盖），等于 0 表示同一时间，大于 0 表示本次更新</returns>
        private static int ComparePlatformTime(DateTime? storedTime, DateTime incomingTime)
        {
            if (!storedTime.HasValue)
            {
                return 1;
            }
            return incomingTime.CompareTo(storedTime.Value);
        }

        /// <summary>
        /// 判断同时间到达的商场状态通知内容是否与已存记录一致
        /// </summary>
        private static bool IsSameMallStatus(MallDouyouPointsAuth existing, DouyinMallPointsStatusNotifyRequest request, long mallId)
        {
            return existing.EffectiveStatus == request.Status
                   && existing.MallID == mallId
                   && existing.EffectiveStartTime == ToLocalDateTimeForSeconds(request.EffectiveStartTime)
                   && existing.EffectiveEndTime == ToLocalDateTimeForSeconds(request.EffectiveEndTime);
        }

        /// <summary>
        /// 判断同时间到达的门店名单是否与已存名单一致
        /// </summary>
        private static bool IsSameShopList(List<ShopAuthInfo> storedList, List<ShopAuthInfo> incomingList)
        {
            var stored = storedList ?? new List<ShopAuthInfo>();
            var incoming = incomingList ?? new List<ShopAuthInfo>();
            if (stored.Count != incoming.Count)
            {
                return false;
            }
            for (var i = 0; i < stored.Count; i++)
            {
                if (stored[i] == null || stored[i].ShopRefID != incoming[i].ShopRefID || stored[i].ShopID != incoming[i].ShopID)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 三方编码转 long，转换失败返回 0 并记录告警，不因此拒绝整条通知
        /// </summary>
        private static long ConvertCodeToLong(string code, string notifyName)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                _logger.Warn("{0} 三方编码为空，按 0 落库", notifyName);
                return 0;
            }
            if (long.TryParse(code.Trim(), out var value))
            {
                return value;
            }
            _logger.Warn("{0} 三方编码无法转换为数字，按 0 落库：code={1}", notifyName, code);
            return 0;
        }

        /// <summary>
        /// 由项目ID反查集团ID，查不到时返回 0 并告警
        /// </summary>
        private static async Task<long> GetGroupIdAsync(long mallId)
        {
            if (mallId <= 0)
            {
                return 0;
            }
            var mall = await mallRepo.GetAsync(t => t.ID == mallId && t.Status == Status.Normal);
            if (mall == null)
            {
                _logger.Warn("抖音无感积分通知未能由项目ID反查集团，GroupID 按 0 落库：MallID={0}", mallId);
                return 0;
            }
            return mall.GroupID ?? 0;
        }

        /// <summary>
        /// 毫秒时间戳转本地时间
        /// </summary>
        private static DateTime FromUnixMilliseconds(long milliseconds)
        {
            return DateTimeOffset.FromUnixTimeMilliseconds(milliseconds).LocalDateTime;
        }

        /// <summary>
        /// 可空毫秒时间戳转本地时间，为空时返回 null
        /// </summary>
        private static DateTime? ToLocalDateTime(long? milliseconds)
        {
            return milliseconds.HasValue ? FromUnixMilliseconds(milliseconds.Value) : (DateTime?)null;
        }

        /// <summary>
        /// 秒时间戳转本地时间
        /// </summary>
        private static DateTime FromUnixSeconds(long seconds)
        {
            return DateTimeOffset.FromUnixTimeSeconds(seconds).LocalDateTime;
        }

        /// <summary>
        /// 可空秒时间戳转本地时间，为空时返回 null
        /// </summary>
        private static DateTime? ToLocalDateTimeForSeconds(long? seconds)
        {
            try
            {
                return seconds.HasValue ? FromUnixSeconds(seconds.Value) : (DateTime?)null;
            }
            catch (Exception e)
            {
                return null;
            }
            
        }

        /// <summary>
        /// 商场状态变更原因枚举转展示文案
        /// </summary>
        private static string GetMallStatusChangeReason(int? changeReasonCode)
        {
            switch (changeReasonCode)
            {
                case 1: return "CRM创建，进入待生效";
                case 2: return "首次满足条件并生效";
                case 3: return "商家主动关闭";
                case 4: return "CRM主动关闭";
                case 5: return "会员通能力准出";
                case 6: return "服务到期";
                case 7: return "商场暂停营业";
                case 8: return "商场与账户解绑";
                case 9: return "治理封禁或准出";
                case 10: return "商家主动重启";
                case 11: return "CRM主动重启";
                case 12: return "服务续期";
                case 13: return "会员通能力恢复";
                case 14: return "治理解禁";
                default: return null;
            }
        }

        /// <summary>
        /// 门店范围变更原因枚举转展示文案
        /// </summary>
        private static string GetStoreChangeReason(int? changeReasonCode)
        {
            switch (changeReasonCode)
            {
                case 1: return "商家编辑";
                case 2: return "门店停业";
                case 3: return "商场关系解除";
                case 4: return "治理封禁";
                case 5: return "门店恢复";
                default: return null;
            }
        }

        /// <summary>
        /// 用户授权变更原因枚举转展示文案
        /// </summary>
        private static string GetPointsAuthChangeReason(int? changeReasonCode)
        {
            switch (changeReasonCode)
            {
                case 1: return "用户授权";
                case 2: return "用户主动取消";
                case 3: return "用户解绑/退会";
                default: return null;
            }
        }

        /// <summary>
        /// 按授权历史判断是否首次授权：1首次 0再次。仅当本次为已授权且历史无已授权记录时为首次。
        /// </summary>
        /// <param name="authStatus">本次授权状态</param>
        /// <param name="mallId">商场ID</param>
        /// <param name="openId">抖音 open_id</param>
        private static async Task<int> ResolveFirstAuthAsync(DouyinAuthStatus authStatus, long mallId, string openId,long userId)
        {
            if (authStatus != DouyinAuthStatus.Authorized)
            {
                return FirstAuthAgain;
            }

            var lastAuthorized = await userAuthRecordHistoryRepo.GetLastAuthorizedByMallAndRefAsync(
                mallId, openId, userId,DouyinAuthType.SelfPoints);
            return lastAuthorized == null ? FirstAuthFirst : FirstAuthAgain;
        }

        /// <summary>
        /// 发布抖音无感积分用户授权 MQ 事件
        /// </summary>
        /// <param name="record">当前用户授权主记录</param>
        /// <param name="actionCode">变更原因：1用户授权 2用户主动取消 3用户解绑/退会</param>
        /// <param name="firstAuth">是否首次授权：1首次 0再次</param>
        private static void PublishDouyinUserAuth(UserDouyinAuthRecord record, int actionCode, int firstAuth)
        {
            //本次仅做授权通知，取消的不做
            if (actionCode != 1)
            {
                return;
            }

            DouyinUserAuthPub.Pub(new MQDouyinUserAuth
            {
                GroupID = record.GroupID,
                MallID = record.MallID,
                UserID = record.UserID,
                UserBusinessID = record.UserBusinessID,
                AccountId = record.AccountID,
                OpenID = record.RefID,
                ActionCode = actionCode,
                AuthStatus = (int)record.AuthStatus,
                EventTime = record.EventTime,
                FirstAuth = firstAuth
            });
            _logger.Info(
                "抖音无感积分用户授权事件已发布：UserID={0}, MallID={1}, OpenId={2}, AuthStatus={3}, ActionCode={4}, FirstAuth={5}, EventTime={6}",
                record.UserID, record.MallID, record.RefID, record.AuthStatus, actionCode, firstAuth, record.EventTime);
        }

        /// <summary>
        /// 通知被业务拒绝时记录告警并返回失败结果
        /// </summary>
        private static ResponseModel Reject(ResponseModel response, CodeEnum code, string notifyName, string reason, object request)
        {
            response.Code = code.GetValue();
            response.Message = reason;
            _logger.Warn("{0}参数校验不通过：{1}，报文：{2}", notifyName, reason, JsonConvert.SerializeObject(request));
            return response;
        }

        #endregion
    }
}
