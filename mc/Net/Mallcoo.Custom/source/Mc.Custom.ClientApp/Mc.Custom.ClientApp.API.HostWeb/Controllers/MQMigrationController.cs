using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.Coupons;
using Mc.Custom.ClientApp.Service.ContractModel.EC;
using Mc.Custom.ClientApp.Service.ContractModel.Face;
using Mc.Custom.ClientApp.Service.ContractModel.HGY;
using Mc.Custom.ClientApp.Service.ContractModel.JMJT;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Custom.ClientApp.Service.ContractModel.MemberPlus;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.ClientApp.Service.ContractModel.PayCenter;
using Mc.Custom.ClientApp.Service.ContractModel.WeiXin;
using Mc.Custom.ClientApp.Service.ContractModel.XMJZ;
using Mc.Custom.Code;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 接口队列迁移控制器（V2）
    /// <para>背景：旧版 Mc.Custom.MQ.Service 中转服务负责根据 10000 商场研发配置判定 MallType，再以 { MallType, Data } 结构调用 custom 接口。</para>
    /// <para>本控制器将该职责下沉到 custom 接口内部：上游只需投递「真实业务 Data」，由接口自行读取研发配置分发 MallType。</para>
    /// <para>约定：路由 = 原接口路由 + "V2"；入参 = 原 Request.Data 的实际类型；一律返回 MQNoResultResponse{Code=1}，避免 MQ 重投。</para>
    /// </summary>
    public class MQMigrationController : BaseApiController
    {
        #region 公共 - 研发配置分发

        /// <summary>
        /// 读取 10000 商场研发配置（内存缓存 5 分钟），返回命中该 MallID 的全部 MallType
        /// </summary>
        /// <param name="configKey">研发配置 Key，配置值形如 {"xtd":[10763,10764],"bjjrj":[10179]}</param>
        /// <param name="mallID">消息体中的商场 ID</param>
        private static async Task<List<string>> GetMallTypes(string configKey, long mallID)
        {
            var result = new List<string>();
            var cache_key = string.Format("10000_{0}", configKey);
            var memoryModel = MemoryCacheManager.Get<MallExtentionConfigResponse>(cache_key);
            if (memoryModel == null)
            {
                memoryModel = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest
                {
                    MallID = 10000,
                    ConfigKey = configKey
                });
                MemoryCacheManager.Set(cache_key, memoryModel, TimeSpan.FromMinutes(5)); // 内存缓存5分钟
            }

            if (memoryModel == null || memoryModel.Code != 1 || memoryModel.Data == null
                || string.IsNullOrWhiteSpace(memoryModel.Data.ConfigValue))
                return result;

            try
            {
                var typeMallIDs = JsonConvert.DeserializeObject<Dictionary<string, List<long>>>(memoryModel.Data.ConfigValue);
                if (typeMallIDs == null) return result;
                foreach (var typeMallID in typeMallIDs)
                {
                    if (typeMallID.Value != null && typeMallID.Value.Contains(mallID))
                        result.Add(typeMallID.Key);
                }
            }
            catch
            {
                // 脏配置容错：解析失败视为无命中
            }
            return result;
        }

        /// <summary>
        /// 统一分发：按研发配置命中的每个 MallType 串行调用一次原逻辑
        /// </summary>
        private static async Task<MQNoResultResponse> DispatchAsync(string configKey, long mallID, Func<string, Task> handler)
        {
            var mallTypes = await GetMallTypes(configKey, mallID);
            foreach (var mallType in mallTypes)
            {
                await handler(mallType);
            }
            return new MQNoResultResponse() { Code = 1 };
        }

        /// <summary>
        /// 深拷贝请求对象（用于「MallType 在 Data 内部」的接口）
        /// <para>这类接口分发时需要对入参本身赋值 MallType，若在 foreach 中复用同一对象实例，
        /// 一旦下游持有该引用（异步续跑、入队缓存、日志延迟序列化等），后一轮的 MallType 会串写到前一轮，
        /// 造成 MallType 错乱。因此每轮循环克隆一份独立请求对象再赋值。</para>
        /// </summary>
        private static T CloneRequest<T>(T request) where T : class
        {
            if (request == null) return null;
            try
            {
                return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(request));
            }
            catch
            {
                // 克隆失败时退化为原对象，保证主流程不受影响
                return request;
            }
        }

        /// <summary>
        /// 订阅判存（按纯 MallID 列表配置）：判断该 MallID 是否在研发配置中被订阅。
        /// <para>用于「按 MallID 过滤、下游不吃 MallType」的接口：旧 Job（继承 BaseMQSubscribeJob）的
        /// ConvertMallIDs 直接把配置值按逗号分隔解析为 List&lt;long&gt;（配置值形如 11249,11258,10008），
        /// 再以 MallIDs.Contains(MallID) 过滤后单次调用，不循环、不传 MallType。此处忠实还原该解析方式，
        /// 不能复用返回 Dictionary&lt;string,List&lt;long&gt;&gt; 的 GetMallTypes（对纯列表配置会反序列化失败）。</para>
        /// </summary>
        private static async Task<bool> IsSubscribed(string configKey, long mallID)
        {
            var cache_key = string.Format("10000_mallids_{0}", configKey);
            var memoryModel = MemoryCacheManager.Get<MallExtentionConfigResponse>(cache_key);
            if (memoryModel == null)
            {
                memoryModel = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest
                {
                    MallID = 10000,
                    ConfigKey = configKey
                });
                MemoryCacheManager.Set(cache_key, memoryModel, TimeSpan.FromMinutes(5)); // 内存缓存5分钟
            }

            if (memoryModel == null || memoryModel.Code != 1 || memoryModel.Data == null
                || string.IsNullOrWhiteSpace(memoryModel.Data.ConfigValue))
                return false;

            try
            {
                // 旧 Job 行为：configValue.Split(',').Select(long.Parse)
                string[] segs = memoryModel.Data.ConfigValue.Split(',');
                for (int i = 0; i < segs.Length; i++)
                {
                    long id = 0;
                    if (long.TryParse(segs[i].Trim(), out id) && id == mallID)
                    {
                        return true;
                    }
                }
            }
            catch
            {
                // 脏配置容错：解析失败视为无命中
            }
            return false;
        }

        #endregion

        #region Coupon - 券系

        /// <summary>
        /// 消息订阅 - 券核销通知（原：Coupon/MQCouponUseNotify）
        /// </summary>
        [HttpPost]
        [Route("Coupon/MQCouponUseNotifyV2")]
        public async Task<MQNoResultResponse> Coupon_MQCouponUseNotifyV2(MQCouponUseNotifyModel request)
        {
            return await DispatchAsync("Custom_MQ_CouponUseNotify", request.MallID, mallType =>
                CouponService.MQCouponUseNotify(new MQCouponUseNotifyRequest { Data = request, MallType = mallType }));
        }

        /// <summary>
        /// 消息订阅 - 撤销券核销通知（原：Coupon/MQCouponCancelUseNotify）
        /// </summary>
        [HttpPost]
        [Route("Coupon/MQCouponCancelUseNotifyV2")]
        public async Task<MQNoResultResponse> Coupon_MQCouponCancelUseNotifyV2(MQCouponCancelUseNotifyModel request)
        {
            return await DispatchAsync("Custom_MQ_CouponUseCancelNotify", request.MallID, mallType =>
                CouponService.MQCouponCancelUseNotify(new MQCouponCancelUseNotifyRequest { Data = request, MallType = mallType }));
        }

        /// <summary>
        /// 消息订阅 - 券作废通知（原：Coupon/MQCouponInvalidNotify）
        /// </summary>
        [HttpPost]
        [Route("Coupon/MQCouponInvalidNotifyV2")]
        public async Task<MQNoResultResponse> Coupon_MQCouponInvalidNotifyV2(MQCouponInvalidNotifyModel request)
        {
            return await DispatchAsync("Custom_MQ_CouponInvalidNotifyJob", request.MallID, mallType =>
                CouponService.MQCouponInvalidNotify(new MQBaseRequest<MQCouponInvalidNotifyModel> { Data = request, MallType = mallType }));
        }

        /// <summary>
        /// 消息订阅 - 定制券同步失败重试（原：Coupon/MQCustomCouponSyncNotify）
        /// </summary>
        [HttpPost]
        [Route("Coupon/MQCustomCouponSyncNotifyV2")]
        public async Task<MQNoResultResponse> Coupon_MQCustomCouponSyncNotifyV2(MQCouponSyncRequestModel request)
        {
            return await DispatchAsync("Custom_MQ_CouponSyncErrorRetry", request.GetMallID(), mallType =>
                CouponService.MQCustomCouponSyncNotify(new MQCouponSyncRequest { Data = request, MallType = mallType }));
        }

        #endregion

        #region MallCard - 会员卡 / 用户

        /// <summary>
        /// 消息订阅 - 完善会员资料（原：MallCard/MQPerfectUserInfo）
        /// </summary>
        [HttpPost]
        [Route("MallCard/MQPerfectUserInfoV2")]
        public async Task<MQNoResultResponse> MallCard_MQPerfectUserInfoV2(MQPerfectUserInfoModel request)
        {
            return await DispatchAsync("Custom_MQ_PerfectUserInfo", request.GetMallID(), mallType =>
                MallCardService.MQPerfectUserInfo(new MQPerfectUserInfoRequest { Data = request, MallType = mallType }));
        }

        /// <summary>
        /// 消息订阅 - 开卡/绑卡（原：MallCard/MQOpenOrBindingMallCard）
        /// </summary>
        [HttpPost]
        [Route("MallCard/MQOpenOrBindingMallCardV2")]
        public async Task<MQNoResultResponse> MallCard_MQOpenOrBindingMallCardV2(MQOpenOrBindingMallCardModel request)
        {
            return await DispatchAsync("Custom_MQ_OpenOrBindingMallCard", request.MallID, mallType =>
                MallCardService.MQOpenOrBindingMallCard(new MQOpenOrBindingMallCardRequest { Data = request, MallType = mallType }));
        }

        /// <summary>
        /// 消息订阅 - ITC 绑卡（原：MallCard/MQItcBingMallCard）
        /// </summary>
        [HttpPost]
        [Route("MallCard/MQItcBingMallCardV2")]
        public async Task<MQNoResultResponse> MallCard_MQItcBingMallCardV2(MQOpenOrBindingMallCardModel request)
        {
            return await DispatchAsync("Custom_MQ_ItcClearBonusKey", request.MallID, mallType =>
                MallCardService.MQItcBingMallCard(new MQOpenOrBindingMallCardRequest { Data = request, MallType = mallType }));
        }

        /// <summary>
        /// 消息订阅 - 会员等级变更（原：MallCard/MQGradeChange）
        /// </summary>
        [HttpPost]
        [Route("MallCard/MQGradeChangeV2")]
        public async Task<MQNoResultResponse> MallCard_MQGradeChangeV2(MQGradeChangeModel request)
        {
            return await DispatchAsync("Custom_MQ_MallCardGradeChange", request.MallID, mallType =>
                MallCardService.MQGradeChange(new MQGradeChangeRequest { Data = request, MallType = mallType }));
        }

        /// <summary>
        /// 消息订阅 - 消费积分回退（原：MallCard/MQReturnConsumeBonus）
        /// </summary>
        [HttpPost]
        [Route("MallCard/MQReturnConsumeBonusV2")]
        public async Task<MQNoResultResponse> MallCard_MQReturnConsumeBonusV2(MQReturnConsumeBonusModel request)
        {
            return await DispatchAsync("Custom_MQ_ReturnConsumeBonus", request.MallID, mallType =>
                MallCardService.MQReturnConsumeBonus(new MQReturnConsumeBonusRequest { Data = request, MallType = mallType }));
        }

        /// <summary>
        /// 消息订阅 - 会员卡状态变更（原：MallCard/MQMallCardChangeStatus）
        /// </summary>
        [HttpPost]
        [Route("MallCard/MQMallCardChangeStatusV2")]
        public async Task<MQNoResultResponse> MallCard_MQMallCardChangeStatusV2(MQMallCardChangeStatusModel request)
        {
            return await DispatchAsync("Custom_MQ_MallCardChangeStatus", request.MallID, mallType =>
                MallCardService.MQMallCardChangeStatus(new MQMallCardChangeStatusRequest { Data = request, MallType = mallType }));
        }

        /// <summary>
        /// 消息订阅 - 用户状态变更（原：MallCard/MQUserChangeStatus）
        /// </summary>
        [HttpPost]
        [Route("MallCard/MQUserChangeStatusV2")]
        public async Task<MQNoResultResponse> MallCard_MQUserChangeStatusV2(MQUserChangeStatusModel request)
        {
            return await DispatchAsync("Custom_MQ_UserChangeStatus", request.MallID, mallType =>
                MallCardService.MQUserChangeStatus(new MQUserChangeStatusRequest { Data = request, MallType = mallType }));
        }

        /// <summary>
        /// 消息订阅 - 用户注销（原：MallCard/MQUserLoginOff）
        /// </summary>
        [HttpPost]
        [Route("MallCard/MQUserLoginOffV2")]
        public async Task<MQNoResultResponse> MallCard_MQUserLoginOffV2(MQUserLoginOffModel request)
        {
            return await DispatchAsync("Custom_MQ_UserLoginOff", request.MallID, mallType =>
                MallCardService.MQUserLoginOff(new MQUserLoginOffRequest { Data = request, MallType = mallType }));
        }

        /// <summary>
        /// 消息订阅 - 用户手机号变更（原：MallCard/MQUserMobileChange）
        /// </summary>
        [HttpPost]
        [Route("MallCard/MQUserMobileChangeV2")]
        public async Task<MQNoResultResponse> MallCard_MQUserMobileChangeV2(MQUserMobileChangeModel request)
        {
            return await DispatchAsync("Custom_MQ_ChangeUserMobile", request.MallID, mallType =>
                MallCardService.MQUserMobileChange(new MQUserMobileChangeRequest { Data = request, MallType = mallType }));
        }

        #endregion

        #region PayCenter / MemberPlus

        /// <summary>
        /// 消息订阅 - 线下消费通知（原：PayCenter/MQOfflineConsumeNotify）
        /// </summary>
        [HttpPost]
        [Route("PayCenter/MQOfflineConsumeNotifyV2")]
        public async Task<MQNoResultResponse> PayCenter_MQOfflineConsumeNotifyV2(MQOfflineConsumeNotifyModel request)
        {
            return await DispatchAsync("Custom_MQ_OfflineConsumeJob", request.GetMallID(), mallType =>
                PayCenterService.MQOfflineConsumeNotify(new MQOfflineConsumeNotifyRequest { Data = request, MallType = mallType }));
        }

        /// <summary>
        /// 消息订阅 - 付费会员状态变更（原：MemberPlus/MemberPlusChangeStatus）
        /// </summary>
        [HttpPost]
        [Route("MemberPlus/MemberPlusChangeStatusV2")]
        public async Task<MQNoResultResponse> MemberPlus_MemberPlusChangeStatusV2(MemberPlusChangeStatusModel request)
        {
            return await DispatchAsync("Custom_MQ_MemberProMemberPlusChangeStatus", request.GetMallID(), mallType =>
                MemberPlusService.MemberPlusChangeStatus(new MemberPlusChangeStatusRequest { Data = request, MallType = mallType }));
        }

        #endregion

        #region IMS - 营销

        /// <summary>
        /// 消息订阅 - 营销任务（原：IMS/MQMarketingTask）
        /// </summary>
        [HttpPost]
        [Route("IMS/MQMarketingTaskV2")]
        public async Task<MQNoResultResponse> IMS_MQMarketingTaskV2(MarketingTaskRequestModel request)
        {
            return await DispatchAsync("Custom_MQ_MarketingTask", request.GetMallID(), mallType =>
                new MQService().MQMarketingTask(new MQMarketingTaskRequest { Data = request, MallType = mallType }));
        }

        /// <summary>
        /// 消息订阅 - 营销规则激活（原：IMS/MQMarketingRuleActive）
        /// </summary>
        [HttpPost]
        [Route("IMS/MQMarketingRuleActiveV2")]
        public async Task<MQNoResultResponse> IMS_MQMarketingRuleActiveV2(MQMarketingRuleActiveModel request)
        {
            return await DispatchAsync("Custom_MQ_MarketingRule", request.GetMallID(), mallType =>
                new MQService().MQMarketingRule(new MQMarketingRuleActiveRequest { Data = request, MallType = mallType }));
        }

        #endregion

        #region GrouponOrder / SalesOrder

        /// <summary>
        /// 消息订阅 - 团购订单同步（原：GrouponOrder/GrouponOrderSync）
        /// </summary>
        [HttpPost]
        [Route("GrouponOrder/GrouponOrderSyncV2")]
        public async Task<MQNoResultResponse> GrouponOrder_GrouponOrderSyncV2(GrouponOrderSyncModel request)
        {
            return await DispatchAsync("Custom_MQ_GrouponOrder", request.GetMallID(), mallType =>
                Mc.Custom.ClientApp.Service.MQBusiness.GrouponOrderService.GrouponOrderSync(new GrouponOrderSyncRequest { Data = request, MallType = mallType }));
        }

        /// <summary>
        /// 消息订阅 - 电商订单支付成功（原：SalesOrder/SalesOrderPaySuccessNotify）
        /// </summary>
        [HttpPost]
        [Route("SalesOrder/SalesOrderPaySuccessNotifyV2")]
        public async Task<MQNoResultResponse> SalesOrder_SalesOrderPaySuccessNotifyV2(PostSaleToMQTaskModel request)
        {
            return await DispatchAsync("Custom_MQ_PayOrderSuccessNotify", request.GetMallID(), mallType =>
                SalesOrderService.SalesOrderfPaySuccessNotify(new SalesDataSyncRequest { Data = request, MallType = mallType }));
        }

        /// <summary>
        /// 消息订阅 - 电商订单退款成功（原：SalesOrder/SalesOrderRefundSuccessNotify）
        /// </summary>
        [HttpPost]
        [Route("SalesOrder/SalesOrderRefundSuccessNotifyV2")]
        public async Task<MQNoResultResponse> SalesOrder_SalesOrderRefundSuccessNotifyV2(PostReturnSaleToMQTaskModel request)
        {
            return await DispatchAsync("Custom_MQ_PayOrderRefundNotify", request.GetMallID(), mallType =>
                SalesOrderService.SalesOrderfRefundSuccessNotify(new SalesDataReturnSyncRequest { Data = request, MallType = mallType }));
        }

        #endregion

        #region MQ - 车场 / 保级 / BI 事件（复用原 MQController 内部 MallType 分发）

        /// <summary>
        /// 消息订阅 - 车场缴费（原：MQ/MQPayParkFee）
        /// </summary>
        [HttpPost]
        [Route("MQ/MQPayParkFeeV2")]
        public async Task<MQNoResultResponse> MQ_MQPayParkFeeV2(MQPayParkFeeMsgModel request)
        {
            var controller = new MQController();
            return await DispatchAsync("Custom_MQ_ParkPayParkFee", request.GetMallID(), mallType =>
                controller.MQPayParkFee(new MQPayParkFeeRequest { Data = request, MallType = mallType }));
        }

        /// <summary>
        /// 消息订阅 - 车辆出入场（原：MQ/MQParkingEnterOrExitNotify）
        /// </summary>
        [HttpPost]
        [Route("MQ/MQParkingEnterOrExitNotifyV2")]
        public async Task<MQNoResultResponse> MQ_MQParkingEnterOrExitNotifyV2(MQParkingEnterOrExitNotifyData request)
        {
            var controller = new MQController();
            return await DispatchAsync("Custom_MQ_ParkingEnterOrExit", request.GetMallID(), mallType =>
                controller.MQParkingEnterOrExitNotify(new MQParkingEnterOrExitNotifyRequest { Data = request, MallType = mallType }));
        }

        /// <summary>
        /// 消息订阅 - 会员保级成功（原：MQ/MQGradeRetainNotify）
        /// </summary>
        [HttpPost]
        [Route("MQ/MQGradeRetainNotifyV2")]
        public async Task<MQNoResultResponse> MQ_MQGradeRetainNotifyV2(MQGradeRetainNotifyModel request)
        {
            var controller = new MQController();
            return await DispatchAsync("Custom_MQ_UsertopicGraderetainAll", request.GetMallID(), mallType =>
                controller.MQGradeRetainNotify(new MQGradeRetainRequest { Data = request, MallType = mallType }));
        }

        /// <summary>
        /// 消息订阅 - BI 事件 401001 店铺销售V1（原：MQ/MQBIEvent401001）
        /// </summary>
        [HttpPost]
        [Route("MQ/MQBIEvent401001V2")]
        public async Task<MQNoResultResponse> MQ_MQBIEvent401001V2(MQBIEvent401001Data request)
        {
            var controller = new MQController();
            return await DispatchAsync("Custom_MQ_BIEvent401001", request.GetMallID(), mallType =>
                controller.MQBIEvent401001(new MQBIEvent401001Request { Data = request, MallType = mallType }));
        }

        /// <summary>
        /// 消息订阅 - BI 事件 504002 CRM消费积分（原：MQ/MQBIEvent504002）
        /// </summary>
        [HttpPost]
        [Route("MQ/MQBIEvent504002V2")]
        public async Task<MQNoResultResponse> MQ_MQBIEvent504002V2(MQBIEvent504002Data request)
        {
            var controller = new MQController();
            return await DispatchAsync("Custom_MQ_BIEvent504002", request.GetMallID(), mallType =>
                controller.MQBIEvent504002(new MQBIEvent504002Request { Data = request, MallType = mallType }));
        }

        #endregion

        #region Consume - 消费系（特殊：MallType 在 Data 内部）

        /// <summary>
        /// 消息订阅 - 特殊积分规则（原：Consume/ConsumeBonus）
        /// <para>⚠ 与其它接口不同：原接口入参就是 Data 本体（SubMQConsumeBonus），MallType 是 Data 内部的属性，
        /// 而非外层 { MallType, Data } 包装。因此分发时每轮克隆一份请求对象并赋值 MallType 后调用原逻辑，
        /// 与旧版 ConsumeBonusChangeJob 的 foreach(var MallType in MallTypes[requestData.MallID]) 行为一致。</para>
        /// </summary>
        [HttpPost]
        [Route("Consume/ConsumeBonusV2")]
        public async Task<MQNoResultResponse> Consume_ConsumeBonusV2(Mc.Custom.ClientApp.Service.ContractModel.SubMQConsumeBonus request)
        {
            var controller = new ConsumeController();
            return await DispatchAsync("Custom_MQ_ConsumeBonusChange_Special", request.MallID, mallType =>
            {
                // 每轮克隆独立请求对象，避免复用同一实例被下游持有后 MallType 串写
                var itemRequest = CloneRequest(request);
                itemRequest.MallType = mallType;
                return controller.ConsumeBonus(itemRequest);
            });
        }

        /// <summary>
        /// 消息订阅 - 会员卡升级（原：Consume/ConsumeCardUpgrade）
        /// <para>旧版 ConsumeCardUpgradeJob（继承 BaseMQSubscribeJobUseMallType）：反序列化 MQConsumeModel，
        /// 仅以 MallTypes.ContainsKey(MallID) 判存（命中该 MallID 在订阅配置中即可），命中后 <b>单次</b> 调用
        /// ConsumeCardUpgrade；<b>不循环 MallType</b>，下游 ConsumeController.ConsumeCardUpgrade 按 MallID 查
        /// upgradeConfig，不吃 MallType。故此处不用 DispatchAsync（会 foreach 逐个 MallType 重复调用），
        /// 改为 GetMallTypes 判存命中后单次调用，忠实还原旧 Job 行为。</para>
        /// </summary>
        [HttpPost]
        [Route("Consume/ConsumeCardUpgradeV2")]
        public async Task<MQNoResultResponse> Consume_ConsumeCardUpgradeV2(Mc.Custom.ClientApp.Service.ContractModel.MQConsumeModel request)
        {
            if (request != null)
            {
                var mallTypes = await GetMallTypes("Custom_MQ_UserConsumeNotify_CardUpgrade", request.MallID);
                if (mallTypes != null && mallTypes.Count > 0)
                {
                    var controller = new ConsumeController();
                    await controller.ConsumeCardUpgrade(request);
                }
            }
            return new MQNoResultResponse() { Code = 1 };
        }

        #endregion

        #region EC - 电商收货地址变更（特殊：消息体无 MallID，无法按商场匹配）

        /// <summary>
        /// 消息订阅 - 电商收货地址变更（原：SalesOrder/ECommerceAddressChange）
        /// <para>⚠ ECommerceAddressChangeModel 仅含 UserAddressID + Type，没有 MallID，无法按「MallType→MallID列表」配置匹配。</para>
        /// <para>此处兼容旧版 Job 行为：读取研发配置 Custom_MQ_ECommerce_AddressChange 的所有 Key 作为 MallType 逐个下发；
        /// 若配置缺失或解析失败，则回退为旧 Job 中硬编码的"CQDDH"。</para>
        /// </summary>
        [HttpPost]
        [Route("SalesOrder/ECommerceAddressChangeV2")]
        public async Task<MQNoResultResponse> SalesOrder_ECommerceAddressChangeV2(ECommerceAddressChangeModel request)
        {
            var mallTypes = new List<string>();
            var configKey = "Custom_MQ_ECommerce_AddressChange";
            var cache_key = string.Format("10000_{0}", configKey);
            var memoryModel = MemoryCacheManager.Get<MallExtentionConfigResponse>(cache_key);
            if (memoryModel == null)
            {
                memoryModel = await MallExtentionConfigService.GetMallExtentionConfig(new MallExtentionConfigRequest
                {
                    MallID = 10000,
                    ConfigKey = configKey
                });
                MemoryCacheManager.Set(cache_key, memoryModel, TimeSpan.FromMinutes(5));
            }
            if (memoryModel != null && memoryModel.Code == 1 && memoryModel.Data != null
                && !string.IsNullOrWhiteSpace(memoryModel.Data.ConfigValue))
            {
                try
                {
                    var typeMallIDs = JsonConvert.DeserializeObject<Dictionary<string, List<long>>>(memoryModel.Data.ConfigValue);
                    if (typeMallIDs != null) mallTypes.AddRange(typeMallIDs.Keys);
                }
                catch
                {
                    // 脏配置容错
                }
            }
            if (mallTypes.Count == 0) mallTypes.Add("CQDDH"); // 与旧版 ECommerceAddressChangeJob 保持一致

            foreach (var mallType in mallTypes)
            {
                await SalesOrderService.ECommerceAddressChange(new ECommerceAddressChangeRequest
                {
                    Data = request,
                    MallType = mallType
                });
            }
            return new MQNoResultResponse() { Code = 1 };
        }

        #endregion

        #region XMJZ - 积分超上限冻结会员（特殊：MallType 在 Data 内部）

        /// <summary>
        /// 消息订阅 - 积分超上限冻结会员（原：XMJZFreezeMembers/MQFreezeMembers）
        /// <para>⚠ 与 Consume/ConsumeBonusV2 同款：入参 MQBonusLimitRequestSub 本身即 Data，MallType 是其内部属性。
        /// 分发时每轮克隆一份请求对象并赋值 MallType 后调用原逻辑，与旧版 ConsumeUsertopicJob 行为一致。</para>
        /// </summary>
        [HttpPost]
        [Route("XMJZFreezeMembers/MQFreezeMembersV2")]
        public async Task<MQNoResultResponse> XMJZ_MQFreezeMembersV2(MQBonusLimitRequestSub request)
        {
            var controller = new Mc.Custom.ClientApp.API.HostWeb.Controllers.XMJZFreezeMembersController();
            return await DispatchAsync("Custom_MQ_Usertopic_mallIds", request.MallID, mallType =>
            {
                // 每轮克隆独立请求对象，避免复用同一实例被下游持有后 MallType 串写
                var itemRequest = CloneRequest(request);
                itemRequest.MallType = mallType;
                return controller.MQFreezeMembers(itemRequest);
            });
        }

        #endregion

        #region HGY - 花果园（按 MallID 订阅过滤，下游不吃 MallType）

        /// <summary>
        /// 消息订阅 - 开卡送奖励（原：HGY/SendReward）
        /// <para>旧版 OpenMallCardJob：反序列化为 MQMallCard，MallIDs.Contains(MallID) &amp;&amp; UID&gt;0 &amp;&amp; !IsBindCard 时，
        /// 将开卡事件映射为 SendRewardRequest 单次调用；不循环 MallType。</para>
        /// <para>入参对齐旧 Job 真实反序列化类型 MQMallCard。</para>
        /// </summary>
        [HttpPost]
        [Route("HGY/SendRewardV2")]
        public async Task<MQNoResultResponse> HGY_SendRewardV2(MQMallCard request)
        {
            if (request != null && request.UID > 0 && !request.IsBindCard
                && await IsSubscribed("Custom_MQ_OpenMallCard", request.MallID))
            {
                var controller = new HGYController();
                await controller.SendReward(new SendRewardRequest
                {
                    MallID = request.MallID,
                    UID = request.UID,
                    Mobile = request.Mobile
                });
            }
            return new MQNoResultResponse() { Code = 1 };
        }

        /// <summary>
        /// 消息订阅 - 人到场通知VIP客服大使（原：HGY/SendMessageForVIPcustomerService）
        /// <para>旧版 HumanPresenceChangeJob：MallIDs.Contains(MallID) 时，
        /// 将 HumanPresenceModel 映射为 SendMessageRequest 单次调用；不循环 MallType。</para>
        /// </summary>
        [HttpPost]
        [Route("HGY/SendMessageForVIPcustomerServiceV2")]
        public async Task<MQNoResultResponse> HGY_SendMessageForVIPcustomerServiceV2(HumanPresenceModel request)
        {
            if (request != null && await IsSubscribed("Custom_MQ_HumanPresenceChange", request.MallID))
            {
                var controller = new HGYController();
                await controller.SendMessageForVIPcustomerService(new SendMessageRequest
                {
                    MallID = request.MallID,
                    UID = request.UserID,
                    FaceId = request.FaceId,
                    Time = request.Time,
                    DeviceId = request.DeviceId
                });
            }
            return new MQNoResultResponse() { Code = 1 };
        }

        #endregion

        #region Face - 人脸（按 MallID 订阅过滤，下游不吃 MallType）

        /// <summary>
        /// 消息订阅 - 绑定人脸与用户关系事件（原：Face/MQFaceBinduserFace）
        /// <para>旧版 FaceBinduserFaceJob：MallIDs.Contains(MallID) &amp;&amp; Type==1 &amp;&amp; IsSuccess==true 时，
        /// 透传 MQFaceBinduserFaceRequest 单次调用；不循环 MallType。</para>
        /// </summary>
        [HttpPost]
        [Route("Face/MQFaceBinduserFaceV2")]
        public async Task<MQNoResultResponse> Face_MQFaceBinduserFaceV2(MQFaceBinduserFaceRequest request)
        {
            if (request != null && request.Type == 1 && request.IsSuccess
                && await IsSubscribed("Custom_MQ_FaceBinduserFaceMallIDs", request.MallID))
            {
                var controller = new FaceController();
                await controller.MQFaceBinduserFace(request);
            }
            return new MQNoResultResponse() { Code = 1};
        }

        #endregion

        #region JMJT - 集团扫码校验（按 MallID 订阅过滤，下游不吃 MallType）

        /// <summary>
        /// 消息订阅 - 扫码会员校验（原：JMJT/MQJMJTMemberCheck）
        /// <para>旧版 JMJTMemberCheckJob：MallIDs.Contains(MallID) 时透传 JMJTMemberCheckRequest 单次调用；不循环 MallType。</para>
        /// </summary>
        [HttpPost]
        [Route("JMJT/MQJMJTMemberCheckV2")]
        public async Task<MQNoResultResponse> JMJT_MQJMJTMemberCheckV2(JMJTMemberCheckRequest request)
        {
            if (request != null && await IsSubscribed("Custom_MQ_JMJTMemberCheck_mallIds", request.MallID))
            {
                var controller = new Mc.Custom.ClientApp.API.HostWeb.Controllers.JMJTController();
                await controller.MQJMJTMemberCheck(request);
            }
            return new MQNoResultResponse() { Code = 1 };
        }

        #endregion

        #region WeiXin - 微信查看会员卡（特殊：订阅源为微信卡配置全量，非 10000 研发配置）

        /// <summary>
        /// 判断商场是否已配置微信会员卡（内存缓存 5 分钟）
        /// <para>对齐旧 Job WeiXinUserViewCardAllMallJob：订阅源为 WeiXinBusiness.GetAllAsync() 的全量微信卡配置商场 MallID，
        /// 非 10000 研发配置。此处调用 WeiXinService.GetAllConfiguredMallIDsAsync 取全量 MallID 后做 Contains 判存。</para>
        /// </summary>
        private static async Task<bool> IsWeiXinCardConfigured(long mallID)
        {
            const string cache_key = "weixin_configured_mallids";
            var mallIDs = MemoryCacheManager.Get<List<long>>(cache_key);
            if (mallIDs == null)
            {
                mallIDs = await new WeiXinService().GetAllConfiguredMallIDsAsync();
                MemoryCacheManager.Set(cache_key, mallIDs, TimeSpan.FromMinutes(5)); // 内存缓存5分钟，避免每条消息全表扫描
            }
            return mallIDs != null && mallIDs.Contains(mallID);
        }

        /// <summary>
        /// 消息订阅 - 微信查看会员卡（原：WeiXin/UpdateWeiXinMemberCardInfo）
        /// <para>旧版 WeiXinUserViewCardAllMallJob：MallIDs = WeiXinBusiness.GetAllAsync().Select(o=>o.MallID).Distinct()，
        /// MallIDs.Contains(MallID) 时透传 WeiXinUserViewCardRequest 单次调用。</para>
        /// <para>本 V2 通过 IsWeiXinCardConfigured 判存，等价还原旧 Job「按全量微信卡配置商场判存」的行为。</para>
        /// </summary>
        [HttpPost]
        [Route("WeiXin/UpdateWeiXinMemberCardInfoV2")]
        public async Task<MQNoResultResponse> WeiXin_UpdateWeiXinMemberCardInfoV2(WeiXinUserViewCardRequest request)
        {
            if (request != null && await IsWeiXinCardConfigured(request.MallID))
            {
                var controller = new WeiXinController();
                await controller.UpdateWeiXinMemberCardInfo(request);
            }
            return new MQNoResultResponse() { Code = 1 };
        }

        #endregion
    }
}