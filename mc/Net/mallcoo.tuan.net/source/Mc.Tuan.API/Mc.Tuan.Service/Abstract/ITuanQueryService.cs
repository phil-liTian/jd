using Mc.Tuan.API.ContractModel.Dto;
using Mc.Tuan.API.ContractModel.TuanDetail;
using Mc.Tuan.API.ContractModel.TuanList;
using Mc.Tuan.Entity;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.Tuan.Enum;
using Mc.Tuan.API.ContractModel.Group;
using Mc.Tuan.API.ContractModel;
using Mc.Tuan.API.ContractModel.TuanAcitivity;

namespace Mc.Tuan.Service.Abstract
{
    /// <summary>
    /// 团购查询服务
    /// </summary>
    public interface ITuanQueryService
    {
        /// <summary>
        /// 查询团购
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<TuanOffer> GetTuanAsync(long id, bool canUseCache = false);
        /// <summary>
        /// 查询团购商品信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<List<GoodsInfo>> GetTuanGoodsInfosAsync(long id, bool canUseCache = false);

        /// <summary>
        /// 根据商场ID,团购分类ID获取团购列表 分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<TuanListResponse> GetTuanList(TuanListRequest request);

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        Task<List<CategoryDto>> CategoryList(long mallId);

        /// <summary>
        /// 查询商场全局配置
        /// </summary>
        /// <param name="mallID">商场Id</param>
        /// <returns></returns>
        Task<GlobalConfig> GetGlobalConfig(long mallID);
        /// <summary>
        /// 查询团购详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ResponseModel<Tuple<TuanDetailDto, List<TuanGoodsDto>>, int>> GetTuanDetail(long mallID, long id, bool useCache);

        Task<CheckUserMemberResponse> CheckUserMember(CheckUserMemberRequest request, List<KeyValuePair<string, DateTime>> eventTimes = null);
        /// <summary>
        /// 查询团购商品确认提交
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ResponseModel<TuanOffer, int>> GetTuanDetailConfirm(long mallID, long id);
        /// <summary>
        /// 查询团购快照
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="tuanVersion"></param>
        /// <returns></returns>
        Task<TuanDetailSnapshotResponse> GetTuanDetailSnapshot(TuanDetailSnapshotRequest request);
        /// <summary>
        /// 查询团购分享
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ResponseModel<TuanDetailDto, int>> GetTuanShare(long mallID, long id);

        /// <summary>
        /// 查询券详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ResponseModel<TuanGoodDetailDto, int>> GetCouponDetail(long mallID, long crvID);

        /// <summary>
        /// 查询团购退款说明
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        Task<RefundReadmeResponse> GetRefundReadme(long mallID);

        /// <summary>
        /// 查询团购列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        Task<TuanListResult> GetTuanList(GetTuanList param);

        /// <summary>
        /// 查询团购列表
        /// add by jzw 2021年8月18日
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        Task<TuanListResult> GetTuanListByMallIds(GetTuanListByMallIdsRequest param);

        /// <summary>
        /// 获取团购详情
        /// </summary>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        Task<TuanDetail> GetTuanDetailById(long tuanId);

        /// <summary>
        /// 获取正在拼单的拼单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanID"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<ResponseModel<List<GroupFoundDto>, int>> GetGroupOrderList(long mallID, long tuanID, long userId, int count);

        /// <summary>
        /// 获取拼单详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanID"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        Task<ResponseModel<GroupFoundDto, int>> GetGroupOrderDetail(long mallID, long tuanID, long groupId, long userId);

        /// <summary>
        /// 获取拼团信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanID"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        Task<GroupFound> GetGroupFoundInfo(long mallID, long tuanID, long groupId);

        /// <summary>
        /// 获取正在拼单人数
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        Task<int> GetSpellingPerpleNumber(long mallId, long tuanId);

        /// <summary>
        /// 同步获取团购信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        TuanOffer GetTuanSync(long mallId, long tuanId);

        /// 获取商户团购列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        Task<TuanListResult> GetShopTuanList(GetShopTuanListRequest param);

        /// <summary>
        /// 获取用户参团信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanID"></param>
        /// <param name="groupId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<GroupItem> GetUserGroupItemByGroupId(long mallID, long tuanID, long groupId, long userId);
        /// <summary>
        /// 根据TuanIds获取团购列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        Task<TuanListResult> GetTuanListByIds(GetTuanListByIdsRequest param);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        Task<bool> IsExistActivityRule(long mallId, long tuanId);

        Task<TuanActivityRule> GetActivityRuleByMallId(long mallId, long tuanId, bool canUseCache);

        /// <summary>
        /// 获取用户营销记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="activityId"></param>
        /// <returns></returns>
        Task<TuanMarketRecord> GetTuanMarkeRecordByActivityId(long mallId, long userId, long activityId);
        /// <summary>
        ///查看营销活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="Id"></param>
        /// <returns></returns>
        Task<TuanActivity> GetActivityById(long mallId, long Id, bool canUseCache = false);

        Task<ResponseModel<CheckActivityLimitModel, int>> CheckMarketActivityLimit(CheckActivityLimitRequest request);

        /// <summary>
        /// 获取团购首页
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        Task<ResponseModel<TuanShareDto, int>> GetTuanHomeShare(long mallID);

        /// <summary>
        /// 获取营销活动详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<TuanDetailDto> GetActivityDetail(TuanDetailDto tuanDetailDto, long mallId);


        /// <summary>
        /// 获取营销活动详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<TuanOffer> GetActivityDetail(TuanOffer tuan);

        /// <summary>
        /// 获取限购购买总机会以及可使用购买机会
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userId"></param>
        /// <param name="activity"></param>
        /// <returns></returns>
        Task<Tuple<int, int>> GetBuyChanceLimit(long mallID, long userId, TuanActivity activity);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userId"></param>
        /// <param name="activityId"></param>
        /// <returns></returns>
        Task<TuanBuyChanceRecord> GetBuyChanceRecord(long mallID, long userId, long activityId);

        /// <summary>
        /// 获取今天所有的团购数据
        /// </summary>
        /// <returns></returns>
        Task<List<TuanOffer>> GetTodayTuanList();

        /// <summary>
        /// 获取所有的global数据
        /// </summary>
        /// <returns></returns>
        Task<List<GlobalConfig>> GetGlobalConfigs(List<long> mallIds);

        /// <summary>
        /// 获取tuanDetai数据
        /// </summary>
        /// <returns></returns>
        Task<List<TuanDetail>> GetTuanDetails(List<long> tuanIds);

        /// <summary>
        /// 获取分类数据
        /// </summary>
        /// <returns></returns>
        Task<List<Category>> GetCategories(List<long> mallIds);

        /// <summary>
        /// 获取团购营销规则
        /// </summary>
        /// <param name="tuanIds"></param>
        /// <returns></returns>
        Task<List<TuanActivityRule>> GetTuanActivityRules(List<long> tuanIds);

        /// <summary>
        /// 获取所有的活动数据
        /// </summary>
        /// <param name="mallIds"></param>
        /// <returns></returns>
        Task<List<TuanActivity>> GetTuanActivities(List<long> mallIds);

        /// <summary>
        /// 获取所有的goods
        /// </summary>
        /// <param name="tuanIds"></param>
        /// <returns></returns>
        Task<List<GoodsInfo>> GetAllGoodsInfo(List<long> tuanIds);

        /// <summary>
        /// 验证并获取机会购信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<GetBuyChanceActivityResponse> GetBuyChanceMarketingInfo(long mallId, long tuanId, long userId);

        /// <summary>
        /// 验证并获取机会购信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<CheckBuyChanceForMarketingResponse> CheckBuyChanceForMarketing(long mallId, long tuanId);

        /// <summary>
        /// 根据MallId获取会员卡信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        Task<List<MemberCardDto>> GetMemberCardListByMallId(long mallID);
        /// <summary>
        /// 根据mallId获取付费会员等级
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        Task<List<MemberCardDto>> GetPaidMembersCardLevelListByMallId(long mallID);
    }
}
