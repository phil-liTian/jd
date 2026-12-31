using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Repository;
using Mc.PayCenter.Repository.PayAccountConfig;
using Mc.PayCenter.Repository.PlatformAccountConfig;
using Mc.PayCenter.Repository.Task;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 商户进件Service
    /// </summary>
    [DependencyIoc(typeof(ShopApplyService))]
    public class ShopApplyService
    {
        static JdaShopApplyMentsInfoRepository _jdaShopApplyMentsInfoRep = GlobalAppContext.ServiceProvider.GetRequiredService<JdaShopApplyMentsInfoRepository>();
        static ShopApplyMentOrderRepository _applyMentOrderRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopApplyMentOrderRepository>();
        static ShopApplyMentsInfoRepository _applyMentsInfoRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopApplyMentsInfoRepository>();

        static JdaShopApplyMentOrderRepository _jdaOrderRep = GlobalAppContext.ServiceProvider.GetRequiredService<JdaShopApplyMentOrderRepository>();

        static ShopApplyMentOrderStateRepository _stateRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ShopApplyMentOrderStateRepository>();

        static SubmitApplyMentOrderTaskRepository _applyMentOrderTaskRep = GlobalAppContext.ServiceProvider.GetRequiredService<SubmitApplyMentOrderTaskRepository>();

        static JdaShopAttachRecordRepository _shopAttachRecordRep = GlobalAppContext.ServiceProvider.GetRequiredService<JdaShopAttachRecordRepository>();

        static JdaShopApplyMentOrderStateRepository _jdaOrderStateRep = GlobalAppContext.ServiceProvider.GetRequiredService<JdaShopApplyMentOrderStateRepository>();

        static AddtionalOpenApplyMentTaskRepository _addtionalApplyTaskRep = GlobalAppContext.ServiceProvider.GetRequiredService<AddtionalOpenApplyMentTaskRepository>();
        static SubmitRelateApplyTaskRepository _relateApplyRep = GlobalAppContext.ServiceProvider.GetRequiredService<SubmitRelateApplyTaskRepository>();

        //微信商圈
        static ShopWxApplyMentsInfoRepository _shopWxApplyMentsInfoRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopWxApplyMentsInfoRepository>();
        static ShopWxApplyMentOrderRepository _shopWxApplyMentOrderRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopWxApplyMentOrderRepository>();

        //电商平台账号
        static PlatformAccountRepository _platformAccountRep = GlobalAppContext.ServiceProvider.GetRequiredService<PlatformAccountRepository>();

        static ShopApplyService _instance;

        public static ShopApplyService Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (typeof(ShopApplyService))
                        _instance = new ShopApplyService();
                }
                return _instance;
            }
        }

        #region 四方聚合进件相关

        /// <summary>
        /// 根据ShopId获取京东聚合支付进件信息
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<JdaShopApplyMentsInfo> GetJdaInfoByShopId(long shopId)
        {
            return await _jdaShopApplyMentsInfoRep.GetInfoByShopId(shopId);
        }
        /// <summary>
        /// 获取京东聚合支付进件信息
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<JdaShopApplyMentsInfo> GetJdaInfoByAccountId(long accountId)
        {
            return await _jdaShopApplyMentsInfoRep.GetInfoByAccountId(accountId);
        }
        /// <summary>
        /// 获取京东进件状态表信息
        /// </summary>
        /// <param name="applyMentOrderId"></param>
        /// <returns></returns>
        public async Task<JdaShopApplyMentOrderState> GetJdaOrderStateByOrderId(string applyMentOrderId)
        {
            return await _jdaOrderStateRep.GetAsync(applyMentOrderId);
        }

        /// <summary>
        /// 获取京东进件工单
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<JdaShopApplyMentOrder> GetJdaOrderByAccountId(long accountId)
        {
            return await _jdaOrderRep.GetOrderByShopAccountId(accountId);
        }
        /// <summary>
        /// 调整京东进件工单
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>

        public async Task EditJdaOrderAsync(JdaShopApplyMentOrder order)
        {
            await _jdaOrderRep.InsertOrUpdateAsync(order);
        }

        /// <summary>
        /// 保存京东进件信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> SaveJdaApplyMentInfo(JdaShopApplyMentsInfo model, List<string> changeKeys)
        {
            return await _jdaShopApplyMentsInfoRep.UpdateJdaApplyMentInfo(model, changeKeys);
        }
        /// <summary>
        /// 新增京东进件信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task InsertJdaApplyMentInfo(JdaShopApplyMentsInfo model)
        {
            await _jdaShopApplyMentsInfoRep.InsertAsync(model);
        }

        /// <summary>
        /// 更新附件
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> UpdateJdaShopAttachRecord(JdaShopAttachRecord model)
        {
            return await _shopAttachRecordRep.UpdateAttachRecordInfo(model);
        }
        /// <summary>
        /// 根据ShopId获取商户所有附件
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<List<JdaShopAttachRecord>> GetJdaShopAttachRecords(long mallId, long shopId)
        {
            return await _shopAttachRecordRep.GetAttachRecordsByShopId(mallId, shopId);
        }


        /// <summary>
        /// 插入进件工单Task
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task InsertSubmitAddtionalApplyTask(AddtionalOpenApplyMentTask task)
        {
            await _addtionalApplyTaskRep.InsertAsync(task);
        }
        /// <summary>
        /// 更新进件渠道
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> UpdateJdaApplyChannels(JdaShopApplyMentsInfo model)
        {
            return await _jdaShopApplyMentsInfoRep.UpdateJdaApplyChannels(model);
        }

        /// <summary>
        /// 获取京东已进件完结工单
        /// </summary>
        /// <param name="malllId"></param>
        /// <param name="keyName"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<List<JdaShopApplyMentOrder>> GetJdaFinishedOrderByMallId(long malllId, string keyName, int pageSize, int pageIndex)
        {
            return await _jdaOrderRep.GetFinishedOrdersByMallId(malllId, keyName, pageSize, pageIndex);
        }

        /// <summary>
        /// 插入关联申请任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async Task InsertRelateApplyTask(SubmitRelateApplyTask task)
        {
            await _relateApplyRep.InsertAsync(task);
        }
        #endregion

        #region 微信电商收付通相关
        /// <summary>
        /// 获取微信进件
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<ShopApplyMentsInfo> GetWxInfoById(long accountId)
        {
            return await _applyMentsInfoRep.GetInfoByShopAccountId(accountId);
        }
        /// <summary>
        /// 获取微信进件工单
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<ShopApplyMentOrder> GetWxOrderById(long accountId)
        {
            return await _applyMentOrderRep.GetOrderByShopAccountId(accountId);
        }
        /// <summary>
        /// 获取微信进件工单状态
        /// </summary>
        /// <param name="applyMentOrderId"></param>
        /// <returns></returns>
        public async Task<ShopApplyMentOrderState> GetWxApplyMentOrderState(string applyMentOrderId)
        {
            return await _stateRepository.GetAsync(applyMentOrderId);
        }
        /// <summary>
        /// 保存微信进件信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> SaveWxApplyMentInfo(ShopApplyMentsInfo model, List<string> changeKeys)
        {
            return await _applyMentsInfoRep.UpdateApplyMentInfo(model, changeKeys);
        }
        /// <summary>
        /// 新增微信进件信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task InsertWxApplyMentInfo(ShopApplyMentsInfo model)
        {
            await _applyMentsInfoRep.InsertAsync(model);
        }


        #endregion

        /// <summary>
        /// 插入进件工单Task
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task InsertSubmitApplyMentOrderTask(SubmitApplyMentOrderTask task)
        {
            await _applyMentOrderTaskRep.InsertAsync(task);
        }


        #region 商圈收付通进件相关
        /// <summary>
        /// 获取商圈收付通进件信息
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="applyCategories"></param>
        /// <returns></returns>
        public async Task<ShopWxApplyMentsInfo> GetWxInfoByAccountIdAndCategories(long accountId, ApplyCategories applyCategories)
        {
            return await _shopWxApplyMentsInfoRep.GetInfoByAccountIdAndCategories(accountId, applyCategories);
        }
        /// <summary>
        /// 获取微信进件信息
        /// </summary>
        /// <param name="applyMentId"></param>
        /// <returns></returns>
        public async Task<ShopWxApplyMentsInfo> GetWxInfoByIdAndCategories(long applyMentId, ApplyCategories applyCategories)
        {
            return await _shopWxApplyMentsInfoRep.GetInfoByIdAndCategories(applyMentId, applyCategories);
        }

        /// <summary>
        /// 修改微信进件信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Dictionary<long, string>> UpdateWxShopApplyMent(ShopWxApplyMentsInfo request)
        {
            Dictionary<long, string> dic = new Dictionary<long, string>();
            await _shopWxApplyMentsInfoRep.UpdateOneAsync(x => x.ID == request.ID, request);
            return dic;
        }

        /// <summary>
        /// 插入进件信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Dictionary<long, string>> InsertWxShopApplyMent(ShopWxApplyMentsInfo request)
        {
            Dictionary<long, string> dic = new Dictionary<long, string>();
            await _shopWxApplyMentsInfoRep.InsertAsync(request);
            return dic;
        }

        /// <summary>
        /// 修改结算信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> UpdateWxSettleMentInfo(ShopWxApplyMentsInfo model)
        {
            return await _shopWxApplyMentsInfoRep.UpdateSettleMentInfo(model);
        }

        /// <summary>
        /// 获取进件工单
        /// </summary>
        /// <param name="accountId"></param>
        /// <param name="applyCategories"></param>
        /// <returns></returns>
        public async Task<ShopWxApplyMentOrder> GetWXOrderByAccountIdAndCategories(long accountId, ApplyCategories applyCategories)
        {
            return await _shopWxApplyMentOrderRep.GetOrderByAccountIdAndCategories(accountId, applyCategories);
        }


        /// <summary>
        /// 根据进件工单ID获取进件工单
        /// </summary>
        /// <param name="applyMentOrderId"></param>
        /// <returns></returns>
        public async Task<ShopWxApplyMentOrder> GetWxOrderByApplyMentOrderId(string applyMentOrderId)
        {
            return await _shopWxApplyMentOrderRep.GetOrderByApplyMentOrderId(applyMentOrderId);
        }


        #endregion



        #region 微信商圈收付通工单

        /// <summary>
        /// 分页获取微信商圈收付通进件工单
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="applyMentOrderId"></param>
        /// <param name="shopName"></param>
        /// <param name="mchId"></param>
        /// <param name="accountType"></param>
        /// <param name="wxMerchantState"></param>
        /// <param name="organizationType"></param>
        /// <param name="applyStartTime"></param>
        /// <param name="applyEndTime"></param>
        /// <param name="applyUserName"></param>
        /// <param name="shopAccountId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<ShopWxApplyMentOrder>, long>> GetWxCircleApplyMOrderPage(long mallId, string applyMentOrderId, string shopName, long shopId, string mchId, string accountType,
            string wxMerchantState, string organizationType, string applyStartTime, string applyEndTime, string applyUserName, string shopAccountId, int pageIndex, int pageSize)
        {
            long platformAccountId = 0;
            var platformAccount = await _platformAccountRep.GetPlatformAccountByMallIdAndType(mallId, ApplyCategories.WxBusinessCircle);

            if (platformAccount != null && platformAccount.ID > 0 && platformAccount.BusinessType == ApplyCategories.WxBusinessCircle)
            {
                platformAccountId = platformAccount.ID;
            }
            return await _shopWxApplyMentOrderRep.GetWxCircleApplyOrderPage(mallId, platformAccountId, applyMentOrderId, shopName,shopId, mchId, accountType, wxMerchantState, organizationType,
                applyStartTime, applyEndTime, applyUserName, ApplyCategories.WxBusinessCircle, shopAccountId, pageIndex, pageSize);
        }


        #endregion
    }
}
