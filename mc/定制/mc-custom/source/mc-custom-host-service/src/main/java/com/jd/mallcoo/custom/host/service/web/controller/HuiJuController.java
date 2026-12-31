package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.response.hj.HJReceiveServiceItemResponse;
import com.jd.mallcoo.custom.contract.base.PayNotifyRequest;
import com.jd.mallcoo.custom.contract.base.RefundNotifyDto;
import com.jd.mallcoo.custom.contract.base.mq.*;
import com.jd.mallcoo.custom.contract.dto.hj.HJGetUserRequest;
import com.jd.mallcoo.custom.contract.dto.hj.HJUpdateMallCardRequest;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.MQConsumeBonus;
import com.jd.mallcoo.custom.contract.request.hj.*;
import com.jd.mallcoo.custom.contract.response.hj.HJMerchantImageItemResponse;
import com.jd.mallcoo.custom.contract.response.hjactivity.HJGetGreenEnergyResponse;
import com.jd.mallcoo.custom.contract.dto.yidigang.PayNotifyResponse;
import com.jd.mallcoo.custom.contract.request.hjLease.LeaseOrderNotifyRequest;
import com.jd.mallcoo.custom.contract.request.hjLease.HJQueryLeaseItemsRequest;
import com.jd.mallcoo.custom.contract.request.hjEnergy.GetPreClearEnergyRequest;
import com.jd.mallcoo.custom.contract.response.hjenergy.GetPreClearEnergyResponse;
import com.jd.mallcoo.custom.contract.response.hjpark.GetParkPromotionConfigResponse;
import com.jd.mallcoo.custom.contract.response.hjpointsmall.HJRedeemableGiftResponse;
import com.jd.mallcoo.custom.core.client.custom.dto.LeaseItemModel;
import com.jd.mallcoo.custom.core.client.user.dto.UserCModel;
import com.jd.mallcoo.custom.core.service.custom.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.core.task.TaskRejectedException;
import org.springframework.scheduling.concurrent.ThreadPoolTaskExecutor;
import org.springframework.web.bind.annotation.*;

import javax.validation.Valid;
import java.util.List;

@RestController
@RequestMapping("/HuiJu")
@Api(tags = "荟聚服务")
public class HuiJuController extends BaseContoller {

    private static final Logger logger = LoggerFactory.getLogger(HuiJuController.class);

    @Autowired
    private HJService hjService;

    @Autowired
    private HJParkService hjParkService;

    @Autowired
    private HJBonusService hjBonusService;

    @Autowired
    private HJLeaseService hjLeaseService;

    @Autowired
    private HJEnergyService energyService;
    @Autowired
    private HJEnergyRankService energyRankService;
    @Autowired
    private HJEnergyClearService energyClearService;
    @Autowired
    private HJEnergyApiService energyApiService;

    /**
     * 联名双卡（支付宝碰一碰开卡升级联名会员）
     */
    @Autowired
    private HJDoubleCardService hjDoubleCardService;

    /**
     * 绿能清零任务专用线程池(hjEnergyClearExecutor)，与在线业务共享的 threadPoolExecutor 隔离：
     * 清零 Calc 为小时级长任务，若与社区内容审核/储值卡支付确认等在请求线程上同步等待的子任务共池，
     * 会拖慢甚至阻塞在线接口。专用池 core=max=4 + 有界队列，拒绝时抛异常走失败返回。
     */
    @Autowired
    @Qualifier("hjEnergyClearExecutor")
    private ThreadPoolTaskExecutor hjEnergyClearExecutor;

    /**
     * 更新会员信息
     * @return
     */
    @PostMapping(value = "/UpdateMallCard")
    @ApiOperation("更新会员信息")
    public BizResult<Boolean> updateMallCard(@RequestBody HJUpdateMallCardRequest request)
    {
        return hjService.updateMallCard(request);
    }

    /**
     * 更新会员信息
     * @return
     */
    @PostMapping(value = "/GetUser")
    @ApiOperation("查询会员信息")
    public BizResult<UserCModel> getUser(@RequestBody HJGetUserRequest request)
    {
        return hjService.getUser(request);
    }

    /**
     * 车场车位信息通知
     * @return
     */
    @PostMapping(value = "/ParkingSpaceNotice")
    @ApiOperation("车场车位信息通知")
    public BizResult<Boolean> parkingSpaceNotice(@RequestBody HJParkingSpaceRequest request)
    {
        return hjParkService.parkingSpaceNotice(request);
    }

    @PostMapping(value = "/ParkingSpaceNoticeV2")
    @ApiOperation("车场车位信息通知V2")
    public BizResult<Boolean> parkingSpaceNoticeV2(@RequestBody HJParkingSpaceRequest request)
    {
        return hjParkService.parkingSpaceNoticeV2(request);
    }


    /**
     * 消费积分同步
     */
    @PostMapping("MQ/ConsumeBonusNotify")
    @ApiOperation("消费积分事件")
    @IgnoreResponseBodyAdvice
    public ResultVO<Boolean> consumeBonusNotify(@RequestBody MQConsumeBonus request) {
        return hjBonusService.consumeBonusNotify(request);
    }

    /**
     * 退货退积分
     */
    @PostMapping("MQ/ReturnConsumeBonusNotify")
    @ApiOperation("会员退货退积分事件")
    @IgnoreResponseBodyAdvice
    public ResultVO<Boolean> returnConsumeBonusNotify(@RequestBody MQReturnBonusHistoryBase request) {
        return hjBonusService.returnConsumeBonusNotify(request);
    }

    /**
     * 开票状态变更事件
     */
    @PostMapping("MQ/InvoiceStatusChangeNotify")
    @ApiOperation("开票状态变更事件")
    public BizResult invoiceStatusChangeNotify(@RequestBody InvoiceOrderStatusChangeRequest request) {
        return hjService.invoiceStatusChangeNotify(request);
    }



    /**
     * 物品租借订单状态通知
     * 硬件租借
     */
    @PostMapping("/LeaseOrderNotify")
    @ApiOperation("租借订单完结")
    public BizResult<Boolean> leaseOrderNotify(@RequestBody LeaseOrderNotifyRequest request) {
        return hjLeaseService.leaseOrderNotify(request);
    }



    @RequestMapping(value = "/LeaseOrderTask", method = RequestMethod.POST)
    @ApiOperation("重试订单定时任务")
    public BizResult leaseOrderTask() {
        return hjLeaseService.leaseOrderTask();
    }

    /**
     * 物品租借订单-定时任务-取消未支付押金订单
     */
    @RequestMapping(value = "/LeaseOrderExpire", method = RequestMethod.POST)
    @ApiOperation("超时未支付，取消订单")
    public BizResult leaseOrderExpire() {
        return hjLeaseService.leaseOrderExpire();
    }

    /**
     * 物品租借订单-定时任务-未支付订单发消息
     * 每小时执行
     */
    @RequestMapping(value = "/LeaseOrderMessageTask", method = RequestMethod.POST)
    @ApiOperation("未支付订单，消息提醒")
    public BizResult leaseOrderMessageTask() {
        return hjLeaseService.leaseOrderMessageTask();
    }

    /**
     * 绿能清零-定时任务-清零前提醒【计算】
     * 建议深夜(如 00:00)触发：命中清零日-提前天数的用户重算待清零值并落台账，仅落库不发消息
     * <b>异步执行，接口立即返回成功</b>：全表遍历计算耗时长，同步执行易触发调度端超时重试；
     * 任务内部按用户粒度幂等，异步重复执行不会产生重复数据。
     */
    @RequestMapping(value = "/HJEnergyClearRemindCalcTask", method = RequestMethod.POST)
    @ApiOperation("绿能清零前提醒计算定时任务(深夜)")
    public BizResult hjEnergyClearRemindCalcTask() {
        return runEnergyClearTaskAsync("ClearRemindCalc", energyClearService::runClearRemindCalcTask);
    }

    /**
     * 绿能清零-定时任务-清零前提醒【推送】
     * <b>必须按「每秒」调度</b>：任务内部靠 remindTime 判断时间点是否到达，且单次只消费一批
     * (PUSH_BATCH_PER_TICK 条)后立即返回，剩余记录靠下一秒继续推进。
     * 若改为每日一次触发，remindTime 非零点时当天将完全不推送，且单次只能推一批。
     * <b>异步执行，接口立即返回成功</b>：任务内部有 Redis 分布式锁防重入 + DB 原子占位幂等，
     * 异步重复触发不会重复推送。
     */
    @RequestMapping(value = "/HJEnergyClearRemindPushTask", method = RequestMethod.POST)
    @ApiOperation("绿能清零前提醒推送定时任务(每秒调度)")
    public BizResult hjEnergyClearRemindPushTask() {
        return runEnergyClearTaskAsync("ClearRemindPush", energyClearService::runClearRemindPushTask);
    }

    /**
     * 绿能清零-定时任务-执行清零【计算】
     * 建议深夜(如 00:00)触发：当天=清零执行日则扣减余额+写清零明细+置已清零，仅执行不发通知
     * <b>异步执行，接口立即返回成功</b>：清零为资金类批量扣减耗时长，同步执行易触发调度端超时重试；
     * 执行链路有 CLEAR 明细唯一索引幂等锁，异步重复执行不会重复扣减。
     */
    @RequestMapping(value = "/HJEnergyClearExecuteCalcTask", method = RequestMethod.POST)
    @ApiOperation("绿能清零执行计算定时任务(深夜)")
    public BizResult hjEnergyClearExecuteCalcTask() {
        return runEnergyClearTaskAsync("ClearExecuteCalc", energyClearService::runClearExecuteCalcTask);
    }

    /**
     * 绿能清零-定时任务-清零后通知【推送】
     * <b>必须按「每秒」调度</b>：与提醒推送同理，靠 clearedNoticeTime 判断时间点，
     * 单次只消费一批后返回，剩余记录靠下一秒继续推进。
     * <b>异步执行，接口立即返回成功</b>：任务内部有 Redis 分布式锁防重入 + DB 原子占位幂等，
     * 异步重复触发不会重复推送。
     */
    @RequestMapping(value = "/HJEnergyClearedNoticePushTask", method = RequestMethod.POST)
    @ApiOperation("绿能清零后通知推送定时任务(每秒调度)")
    public BizResult hjEnergyClearedNoticePushTask() {
        return runEnergyClearTaskAsync("ClearedNoticePush", energyClearService::runClearedNoticePushTask);
    }

    /**
     * 绿能清零相关定时任务统一异步执行入口：提交线程池后台执行，接口立即返回成功。
     * 目的：清零任务(全表遍历计算/资金类批量扣减/批量推送)耗时长，同步等待易超出调度端的
     * 请求超时时间，被判定失败而反复重试；改为异步后调度端秒级收到成功响应，不再重试。
     * 安全性：计算任务按用户/记录粒度幂等，执行任务有 CLEAR 明细唯一索引兜底，
     * 推送任务有 Redis 锁 + DB 原子占位，异步/重试导致的并发重复触发均不会重复清零或重复推送。
     */
    private BizResult runEnergyClearTaskAsync(String taskName, Runnable task) {
        try {
            hjEnergyClearExecutor.execute(() -> {
                try {
                    task.run();
                } catch (Exception ex) {
                    logger.error("绿能清零任务异步执行异常 task={}", taskName, ex);
                }
            });
        } catch (TaskRejectedException ex) {
            // 专用池线程+有界队列全满：本次提交失败，返回失败让调度端感知并重试(任务均幂等，重试安全)
            logger.error("绿能清零任务提交被拒绝(专用线程池已满)，等待调度端重试 task={}", taskName, ex);
            return BizResultUtil.fail("绿能清零任务提交失败(线程池已满)：" + taskName);
        }
        return BizResultUtil.success(true);
    }


    @PostMapping(value = "/PayNotify")
    @ApiOperation("支付中心回调-支付通知")
    @IgnoreResponseBodyAdvice
    public PayNotifyResponse payNotify(@RequestBody PayNotifyRequest request) {
        if(request.getOrderNo().startsWith("UZJ")){
            //使用费回调
            return hjLeaseService.zjuPayNotify(request);
        }
        return hjLeaseService.zjPayNotify(request);
    }

    @PostMapping(value = "/RefundNotify")
    @ApiOperation("支付中心回调-退款通知")
    @IgnoreResponseBodyAdvice
    public PayNotifyResponse refundNotify(@RequestBody RefundNotifyDto request) {
        return hjLeaseService.refundNotify(request);
    }

    @RequestMapping(value = "/QueryPaymentCenterOrder", method = RequestMethod.POST)
    @ApiOperation("支付中订单查询/三分钟一次")
    public BizResult queryPaymentCenterOrder() {
        return hjLeaseService.queryPaymentCenterOrder();
    }



    //region 绿能 开放平台接口
    @PostMapping(value = "/GetGreenEnergy")
    @ApiOperation("绿能查询")
    public BizResult<HJGetGreenEnergyResponse> GetGreenEnergy(@RequestBody HJGetGreenEnergyRequest request)
    {
        return energyService.getGreenEnergy(request);
    }

    @PostMapping(value = "/ModifyEnergy")
    @ApiOperation("绿能增减")
    public BizResult<Boolean> ModifyEnergy(@RequestBody HJModifyEnergyRequest request)
    {
        return energyService.modifyEnergy(request);
    }

    @ApiOperation("对外查询用户实时待清零绿能值")
    @RequestMapping(value = "/OpenAPI/GetPreClearEnergy", method = RequestMethod.POST)
    public BizResult<GetPreClearEnergyResponse> GetPreClearEnergy(@RequestBody @Valid GetPreClearEnergyRequest request){
        return getResult(x -> energyApiService.getPreClearEnergyForThirdParty(x), request);
    }

    /**
     * 第三方积分商城礼品信息同步
     * 接收第三方积分商城推送的上架礼品信息（初始全量+增量变动）
     * @param request 礼品同步请求
     * @return 是否成功
     */
    @PostMapping(value = "/SyncPointsMallGift")
    @ApiOperation("第三方积分商城礼品信息批量同步")
    public BizResult<Boolean> SyncPointsMallGift(@RequestBody HJSyncPointsMallGiftRequest request)
    {
        return hjService.syncPointsMallGift(request);
    }
    @PostMapping(value = "/SyncPointsMallGiftItem")
    @ApiOperation("第三方积分商城礼品信息同步")
    public BizResult<Boolean> SyncPointsMallGiftItem(@RequestBody HJPointsMallGiftItemRequest request)
    {
        return hjService.syncPointsMallGiftItem(request);
    }

    /**
     * 查询用户可兑换礼品
     * 根据用户卡级和剩余可用积分，筛选可兑换礼品
     * @param request 请求参数，包含UserID和MallID
     * @return 可兑换礼品列表（礼品名称、礼品图片、对应用户卡级的所需积分）
     */
    @PostMapping(value = "/QueryRedeemableGifts")
    @ApiOperation("查询用户可兑换礼品")
    public BizResult<List<HJRedeemableGiftResponse>> queryRedeemableGifts(@RequestBody HJQueryRedeemableGiftRequest request)
    {
        return new BizResult<>(hjService.queryRedeemableGifts(request));
    }
    //endregion

    //region 绿能 服务接口
    //todo 【循环使用】物品租借 V1 订单完成通知： 1使用费付款完成；2用户无使用费订单完结；3猫管家无使用费订单完结；
    //todo 【循环使用】荟聚租借 订单完成通知 ：1订单完结 无使用费； 2支付中心使用费支付成功；3管理员手动完结；4用户直接支付使用费，完结订单；
    //绿色生活分类下的 循环任务：是商场的物品租借任务；
    //荟聚办公分类下的循环任务：是办公楼的物品租借任务
    @PostMapping(value = "/LeaseSuccessNotify")
    @ApiOperation("物品租借归还成功事件")
    public BizResult LeaseSuccessNotify(@RequestBody HJLeaseSuccessNotify request)
    {
        return energyService.leaseSuccessNotify(request);
    }

    //todo 【绿色消费】订阅消费积分成功事件
    @PostMapping("/MQ/ConsumeBonus")
    @ApiOperation("订阅消费积分成功事件")
    public BizResult ConsumeBonus(@RequestBody MQConsumeBonus request){
        return energyService.consumeBonus(request);
    }

    //todo 【参与活动】订阅券核销事件，且入场券核销成功的如由配置中的活动id发放的
    @RequestMapping(value = "/MQ/UseCoupon", method = RequestMethod.POST)
    @ApiOperation("券核销事件")
    public BizResult UseCoupon(@RequestBody MQUseCouponRequest request) {
        return energyService.useCoupon(request);
    }

    //todo 订阅 绑定新能车牌
    @PostMapping("/MQ/ParkBindCar")
    @ApiOperation("车牌绑定事件")
    public BizResult ParkBindCar(@RequestBody MQParkBindCarRequest request){
        return energyService.parkBindCar(request);
    }

    //todo 订阅 新能源车牌缴费
    @PostMapping("/MQ/PayParkFee")
    @ApiOperation("车场缴费事件")
    public BizResult PayParkFee(@RequestBody MQPayParkFeeRequest request){
        return energyService.payParkFee(request);
    }

    //todo 订阅 卡等级变更
    @PostMapping("/MQ/GradeChange")
    @ApiOperation("卡等级变更事件")
    public BizResult GradeChange(@RequestBody MQGradeChangeModel request){
        return energyService.gradeChange(request);
    }

    //todo 订阅 开绑卡事件
    @PostMapping("/MQ/OpenOrBindingMallCard")
    @ApiOperation("开绑卡事件")
    public BizResult OpenOrBindingMallCard(@RequestBody MQOpenOrBindingMallCardModel request){
        return energyService.openOrBindingMallCard(request);
    }

    /**
     * 订阅 开绑卡事件（联名双卡）：
     * 开卡来源为【支付宝NFC(27)】的碰一碰开卡，按商场扩展配置 YJHJDoubleCard 中的 bind
     * 作为 MemberCardConfigID 调用会员卡升级接口，把用户升级为联名会员。
     * 消息体扩展字段 MallList（如 [10228]）限定生效商场；
     * 商场不在 MallList / 开卡来源不符 / 扩展配置不存在 / 已是联名会员（CardTypeID == bind）时直接返回 true。
     */
    @PostMapping("/MQ/DoubleCardOpenOrBindingMallCard")
    @ApiOperation("开绑卡事件（支付宝碰一碰开卡升级联名会员）")
    public BizResult<Boolean> DoubleCardOpenOrBindingMallCard(@RequestBody MQOpenOrBindingMallCardModel request){
        return getResult(x -> hjDoubleCardService.openOrBindingMallCard(x), request);
    }

    //todo 每晚，任务进度 过期 JOB
    @RequestMapping(value = "/TaskProgressExpire", method = RequestMethod.POST)
    @ApiOperation("任务进度待领取能量过期任务/每晚一次")
    public BizResult taskProgressExpire() {
        return energyService.taskProgressExpire();
    }

    @RequestMapping(value = "/TaskProgressActiveReminder", method = RequestMethod.POST)
    @ApiOperation("任务活跃提醒/每晚一次")
    public BizResult taskProgressActiveReminder() {
        return energyService.taskProgressActiveReminder();
    }

    //todo 每小时定时任务
    /**
     * 过期提醒
     */
    @RequestMapping(value = "/TaskProgressHourJob", method = RequestMethod.POST)
    @ApiOperation("任务过期提醒/每小时一次")
    public BizResult TaskProgressHourJob() {
        return energyService.taskProgressHourJob();
    }

    @RequestMapping(value = "/TaskEnergyQuarterlyRankJob", method = RequestMethod.POST)
    @ApiOperation("任务每每日01点执行，获取昨日范围内的正能量值明细进行累加：季度榜单")
    public BizResult TaskEnergyQuarterlyRankJob() {
        return energyRankService.taskEnergyQuarterlyRankJob();
    }


    //endregion

    //region 宜家荟聚 车场优惠配置
    @ApiOperation("查询基础配置")
    @RequestMapping(value = "/GetPromotionConfig", method = RequestMethod.POST)
    public BizResult<GetParkPromotionConfigResponse> GetPromotionConfig(@RequestBody @Valid BaseMallIDRequest request){
        return getResult(x -> hjParkService.getPromotionConfig(x), request);
    }
    //endregion

    //region 荟聚集团 商户图片查询
    @ApiOperation("查询商户已配置图片")
    @RequestMapping(value = "/GetMerchantImage", method = RequestMethod.POST)
    public BizResult<HJMerchantImageItemResponse> getMerchantImage(@RequestBody @Valid HJMerchantImageQueryRequest request) {
        return getResult(x -> hjService.queryMerchantImage(x), request);
    }

    @ApiOperation("批量查询商户已配置图片")
    @RequestMapping(value = "/GetMerchantImageList", method = RequestMethod.POST)
    public BizResult<List<HJMerchantImageItemResponse>> getMerchantImageList(@RequestBody @Valid HJMerchantImageBatchQueryRequest request) {
        return getResult(x -> hjService.queryMerchantImageList(x), request);
    }
    //endregion

    //region 便民服务 物品列表（GOODSCOLLECTION）
    /**
     * 获取便民服务物品列表
     * 对应荟聚分类服务中 ServiceTypeEnum.GOODSCOLLECTION（type=1）的物品列表
     * @param request 请求参数（MallID、PageIndex、PageSize）
     * @return 物品列表
     */
    @ApiOperation("获取便民服务物品列表")
    @RequestMapping(value = "/GetReceiveServiceItemList", method = RequestMethod.POST)
    public BizResult<List<HJReceiveServiceItemResponse>> getReceiveServiceItemList(@RequestBody HJReceiveServiceItemListRequest request) {
        return getResult(x -> hjService.queryReceiveServiceItemList(x), request);
    }
    //endregion

    //region 物品租借查询

    /**
     * 查询物品租借列表
     * 通过 CustomClient 调用 .NET 项目 LeaseItemsByUID 接口，UID 由入参传入，无需 Token
     * @param request 请求参数（MallID、UserId、PageIndex、PageSize）
     * @return 物品列表
     */
    @PostMapping(value = "/QueryLeaseItems")
    @ApiOperation("查询物品租借列表")
    public BizResult<List<LeaseItemModel>> queryLeaseItems(@RequestBody HJQueryLeaseItemsRequest request) {
        return getResult(x -> hjService.queryLeaseItems(x), request);
    }
    //endregion

}
