using Mc.Tuan.API.ContractModel.Customization;
using Mc.Tuan.API.ContractModel.Dto;
using Mc.Tuan.API.ContractModel.TuanList;
using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Service.Abstract
{
    /// <summary>
    /// 团购服务
    /// </summary>
    public interface ITuanService
    {
        /// <summary>
        /// 扣库存
        /// </summary>
        /// <param name="tuanId">团购Id</param>
        /// <param name="stock">库存</param>
        /// <param name="orderId">订单Id</param>
        /// <returns></returns>
        Task<ResponseModel<int>> DecreStockAsync(long tuanId, int stock, string orderId);
        /// <summary>
        /// 回滚库存
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        ResponseModel<int> RollbackStock(long tuanId, int stock, string orderId);
        /// <summary>
        /// 创建回滚库存任务
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="stock"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task CreateRollbackStockTaskAsync(long tuanId, int stock, string orderId, OrderStatus expectedStatus);
        /// <summary>
        /// 查询用户限购数量
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<int> GetUserBuyLimitAsync(long tuanId, int tuanBuyLimit, long userId, List<KeyValuePair<string, DateTime>> eventTimes = null);
        /// <summary>
        /// 减少用户限购数量
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        Task<ResponseModel<int>> DecreUserBuyLimitAsync(long tuanId, long userId, int tuanBuyLimit, int count, string orderId);
        /// <summary>
        /// 回滚用户限购数量
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        ResponseModel<int> RollbackUserBuyLimit(long tuanId, long userId, int count, string orderId);
        /// <summary>
        /// 创建回滚用户限购数量任务
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <param name="count"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task CreateRollbackUserBuyLimitTaskAsync(long tuanId, long userId, int count, string orderId, OrderStatus expectedStatus);
        /// <summary>
        /// 增加团购销售量
        /// </summary>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        Task<ResponseModel<int>> IncreTuanSaled(long tuanId, int saled, string orderId);

        /// <summary>
        /// 更改开团信息
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        Task<ResponseModel<int>> UpdateOpenGroupInfo(GroupFound group);

        /// <summary>
        /// 更改参团信息
        /// </summary>
        /// <param name="groupItem"></param>
        /// <returns></returns>
        Task<ResponseModel<int>> UpdateOfferedGroupInfo(GroupItem groupItem);

        /// <summary>
        /// 回滚参团人数
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        ResponseModel<int> RollbackOfferedNumber(long groupId, string orderId);
        /// <summary>
        /// 回滚参团人数任务
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="orderId"></param>
        /// <param name="expectedStatus"></param>
        /// <returns></returns>
        Task CreateRollbackOfferedNumberTaskAsync(long groupId, string orderId, OrderStatus expectedStatus);

        /// <summary>
        /// 参团失败处理
        /// </summary>
        /// <param name="groupItem"></param>
        /// <returns></returns>
        ResponseModel<int> DisposeOfferedGroupFailedResult(GroupItem groupItem);
        /// <summary>
        /// 添加参团失败任务
        /// </summary>
        /// <param name="groupId"></param>
        /// <param name="tuanId"></param>
        /// <param name="orderId"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        Task CreateOfferedGroupFailedTaskAsync(long groupId, long tuanId, string orderId, long mallId);


        /// <summary>
        /// 新增用户营销活动购买记录
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        Task<ResponseModel<int>> InsertRecordAsync(TuanMarketRecord record);
        /// <summary>
        /// 更改营销活动用户购买记录
        /// </summary>
        /// <param name="id"></param>
        /// <param name="tuanId"></param>
        /// <param name="count"></param>
        /// <param name="isUpdate"></param>
        /// <returns></returns>
        Task<ResponseModel<int>> UpdateRecordAsync(long id, long tuanId, int count, bool isUpdate = false);

        /// <summary>
        /// 回滚营销活动用户团购购买数
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <param name="count"></param>
        /// <param name="orderId"></param>
        /// <param name="activityId"></param>
        /// <returns></returns>
        ResponseModel<int> RollbackActivityUserBuyCount(long tuanId, long userId, int count, string orderId, long activityId);

        /// <summary>
        /// 异步回滚营销活动用户团购购买数
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <param name="count"></param>
        /// <param name="orderId"></param>
        /// <param name="activityId"></param>
        /// <returns></returns>
        Task CreateRollbackActivityBuyCountTaskAsync(long tuanId, long userId, int count, string orderId, long activityId);
        /// <summary>
        /// 同步新增已售数量
        /// </summary>
        /// <param name="id"></param>
        /// <param name="saledNumber"></param>
        ResponseModel<int> AddSaledNumberSync(long tuanId, string orderId, int saledNumber);

        /// <summary>
        /// 回滚营销活动订单
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <param name="mallId"></param>
        /// <param name="orderId"></param>
        /// <returns></returns>
        Task CreateRollbackActivityOrderAsync(long tuanId, long userId, long mallId, string orderId, bool isAbnormalOrder = false);
        /// <summary>
        /// 获取用户团购限购
        /// </summary>
        /// <param name="tuan"></param>
        /// <param name="userId"></param>
        /// <param name="eventTimes"></param>
        /// <returns></returns>
        Task<API.ContractModel.TuanBuyLimitDto> GetTuanUserBuyLimitAsync(TuanOffer tuan, long userId, List<KeyValuePair<string, DateTime>> eventTimes = null);

        /// <summary>
        /// 扣用户购买次数
        /// </summary>
        /// <param name="tuan"></param>
        /// <param name="userId"></param>
        /// <param name="count"></param>
        /// <param name="buyLimitType"></param>
        /// <param name="createTime"></param>
        /// <returns></returns>
        Task<ResponseModel<int>> DecreTuanUserBuyLimitAsync(TuanOffer tuan, long userId, int count, BuyLimitType buyLimitType, DateTime createTime);

        /// <summary>
        /// 同步回滚团购周期性用户购买数量
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <param name="count"></param>
        /// <param name="orderId"></param>
        /// <param name="buyLimitType"></param>
        /// <param name="createTime"></param>
        /// <returns></returns>
        ResponseModel<int> RollbackTuanCyclicUserBuyLimit(long tuanId, long userId, int count, string orderId, BuyLimitType buyLimitType, DateTime createTime);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <param name="count"></param>
        /// <param name="orderId"></param>
        /// <param name="expectedStatus"></param>
        /// <param name="buyLimitType"></param>
        /// <returns></returns>
        Task CreateRollbackCyclicUserBuyLimitTaskAsync(long tuanId, long userId, int count, string orderId, OrderStatus expectedStatus, BuyLimitType buyLimitType);
        /// <summary>
        /// 定制--获取团购列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<TuanListResponseModel> GetTuanList(GetTuanListRequest request, List<CategoryDto> categoryDtos);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<TuanByShopResponse> GetTuanByShop(GetTuanByShopRequest request);
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<GetRemindResponse> GetIsNeedSignRecordRemind(GetRemindRequest request, long userId);
        /// <summary>
        /// 标记
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<Mc.Tuan.API.ContractModel.ResponseModel> Read(GetRemindRequest request, long userId);
    }
}
