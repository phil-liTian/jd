package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.base.mq.MQGradeChangeModel;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.MQConsumeBonus;
import com.jd.mallcoo.custom.contract.dto.taikoo.*;
import com.jd.mallcoo.custom.contract.request.taikoo.*;
import com.jd.mallcoo.custom.contract.request.tgl.vic.*;
import com.jd.mallcoo.custom.contract.response.taikoo.VicTableProductCategoryRes;
import com.jd.mallcoo.custom.contract.response.taikoo.VicTableProductInfoRes;
import com.jd.mallcoo.custom.contract.response.taikoo.vic.ProductCategoryResponse;
import com.jd.mallcoo.custom.contract.response.taikoo.vic.ProductInfoResponse;
import com.jd.mallcoo.custom.contract.response.taikoo.vic.VicReservationRecordResponse;
import com.jd.mallcoo.custom.contract.response.tgl.vic.AvailableSessionModel;
import com.jd.mallcoo.custom.contract.response.tgl.vic.ReservationOrderModel;
import com.jd.mallcoo.custom.contract.response.tgl.vic.VicReservationTableResult;
import com.jd.mallcoo.custom.contract.response.tgl.vic.VicTableOccupyRes;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardResponse;
import com.jd.mallcoo.custom.core.service.custom.TaikooPocService;
import com.jd.mallcoo.custom.contract.response.tgl.vic.*;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardResponse;
import com.jd.mallcoo.custom.core.service.custom.TaikooService;
import com.jd.mallcoo.custom.core.service.custom.VicReservationService;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic.VicReservationRecord;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@RestController
@RequestMapping("/Taikoo")
@Api(tags = "太古里服务接口")
public class TaikooController extends BaseContoller {

    @Autowired
    private TaikooService taikooService;

    @Autowired
    private TaikooPocService taikooPocService;


    @Autowired
    private VicReservationService vicReservationService;

    @RequestMapping(value = "/MemberSynchronize", method = RequestMethod.POST)
    @ApiOperation("运通卡会员数据同步")
    public BizResult<MemberSynchronizeResponse> memberSynchronize(@RequestBody MemberSynchronizeRequest request) {
        return getResult(()->taikooService.memberSynchronize(request));
    }

    @RequestMapping(value = "/MemberSynchronizeV2", method = RequestMethod.POST)
    @ApiOperation("运通卡会员数据同步V2")
    public BizResult<MemberSynchronizeResponse> memberSynchronizeV2(@RequestBody MemberSynchronizeRequest request) {
        return getResult(()->taikooService.memberSynchronizeV2(request));
    }

    @PostMapping("/MQOpenCardNotify")
    public BizResult<Boolean> MQOpenCardNotify(@RequestBody MQOpenOrBindingMallCardModel request) {
        return getResult(()->taikooService.openAndBindMallCard(request));

    }


    @RequestMapping(value = "/UpdateMemberValidity", method = RequestMethod.POST)
    @ApiOperation("运通卡有效期到期处理")
    public BizResult<Boolean> updateMemberValidity() {
        return getResult(()->taikooService.updateMemberValidity());
    }



    @RequestMapping(value = "/CouponRuleGetAll", method = RequestMethod.POST)
    @ApiOperation("获取商场券模板")
    public BizResult<CouponRuleGetAllResponse> couponRuleGetAll(@RequestBody CouponRuleGetAllRequest request) {
        return getResult(()->taikooService.couponRuleGetAll(request));
    }

    @RequestMapping(value = "/GetWXCouponList", method = RequestMethod.POST)
    @ApiOperation("获取商场微信券模板")
    public BizResult<WXCouponRuleGetAllResponse> getWXCouponList(@RequestBody CouponRuleGetAllRequest request) {
        return getResult(()->taikooService.getWXCouponList(request));
    }

    //region 报表数据 定时任务【模拟手动执行】
    @RequestMapping(value = "/TryUpdateQTMonthlyMemberReport", method = RequestMethod.POST)
    @ApiOperation("定时任务【模拟手动执行】")
    public BizResult<Boolean> TryUpdateQTMonthlyMemberReport() {
        return getResult(()->taikooService.tryUpdateQTMonthlyMemberReport());
    }

    //endregion

    @PostMapping("/MQ/GradeChange")
    @ApiOperation("卡等级变更事件")
    public BizResult gradeChange(@RequestBody MQGradeChangeModel request){
        return taikooService.gradeChange(request);
    }

    //region 积分兑券定制需求
    /**
     * 礼品分类接口
     * @param request
     * @return
     */
    @PostMapping("/Gift/CategoryList")
    @ApiOperation("查询积分兑券分类")
    public BizResult<List<GiftCategoryModel>> giftCategoryList(@RequestBody CategoryListRequest request)
    {
        return getResult((x)->taikooService.giftCategoryList(x),request);
    }


    /**
     * 商场联系方式查询
     * @param request
     * @return
     */
    @PostMapping("/Gift/ContractMobiles")
    @ApiOperation("查询商场联系方式查询")
    public BizResult<ContractsModel> contractMobiles(@RequestBody ContractMobilesRequest request)
    {
        return getResult((x)->taikooService.contractMobiles(x),request);
    }

    /**
     * 商场联系方式查询
     * @param request
     * @return
     */
    @PostMapping("/Gift/Contracts")
    @ApiOperation("查询商场联系方式查询")
    public BizResult<ContractsModel> contracts(@RequestBody ContractsRequest request)
    {
        return getResult((x)->taikooService.contracts(x),request);
    }

    /**
     * 合作方查询
     * @param request
     * @return
     */
    @PostMapping("/Gift/PartnerList")
    @ApiOperation("合作方查询")
    public BizResult<List<PartnerModel>> partnerList(@RequestBody BaseMallIDRequest request)
    {
        return getResult((x)->taikooService.partnerList(x),request);
    }

    /**
     * 礼品列表接口
     * @param request
     * @return
     */
    @PostMapping("/Gift/GiftInfoList")
    @ApiOperation("礼品列表接口")
    public BizResult<Pager<GiftInfoModel>> giftInfoList(@RequestBody GiftInfoListRequest request)
    {
        return getResult((x)->taikooService.giftInfoList(x),request);
    }


    /**
     * 礼品详情接口
     * @param request
     * @return
     */
    @PostMapping("/Gift/GiftInfoDetail")
    @ApiOperation("礼品详情接口")
    public BizResult<GiftInfoDetailModel> giftInfoDetail(@RequestBody GiftInfoDetailRequest request)
    {
        return getResult((x)->taikooService.giftInfoDetail(x),request);
    }

    /**
     * 批量查询礼品详情接口
     * @param request
     * @return
     */
    @PostMapping("/Gift/GiftInfoDetailList")
    @ApiOperation("礼品详情接口")
    public BizResult<List<GiftInfoDetailModel>> giftInfoDetailList(@RequestBody GiftInfoDetailListRequest request)
    {
        return getResult((x)->taikooService.giftInfoDetailList(x),request);
    }

    /**
     * 礼品兑换接口(包含用户创建+扣减库存+猫酷券发券)
     * @param request
     * @return
     */
    @PostMapping("/Gift/GiftExchange")
    @ApiOperation("券发送接口(包含用户创建+扣减库存)")
    public BizResult<GiftExchangeModel> giftExchange(@RequestBody GiftExchangeRequest request)
    {
        return getResult((x)->taikooService.giftExchange(x),request);
    }

    /**
     * 订单回滚接口
     * @param request
     * @return
     */
    @PostMapping("/Gift/GiftExchangeCancel")
    @ApiOperation("订单回滚接口")
    public BizResult<Boolean> giftExchangeCancel(@RequestBody GiftExchangeCancelRequest request)
    {
        return getResult((x)->taikooService.giftExchangeCancel(x),request);
    }

    /**
     * 订单同步接口
     * @param request
     * @return
     */
    @PostMapping("/Gift/SyncExchangeOrder")
    @ApiOperation("订单同步接口")
    public BizResult<Boolean> syncExchangeOrder(@RequestBody SyncExchangeOrderRequest request)
    {
        return getResult((x)->taikooService.syncExchangeOrder(x),request);
    }

    /**
     * 退单同步接口
     * @param request
     * @return
     */
    @PostMapping("/Gift/SyncRefundOrder")
    @ApiOperation("退单同步接口")
    public BizResult syncRefundOrder(@RequestBody SyncRefundOrderRequest request)
    {
        return getResult((x)->taikooService.syncRefundOrder(x), request);
    }

    /**
     * 查询手机号购买的权益
     * @param request
     * @return
     */
    @PostMapping("/Gift/UserOrderList")
    @ApiOperation("查询手机号购买的权益")
    public BizResult<Pager<UserOrderModel>> userOrderList(@RequestBody UserOrderListRequest request)
    {
        return getResult((x)->taikooService.userOrderList(x), request);
    }

    /**
     * 重置礼品库存
     * @param request
     * @return
     */
    @PostMapping("/Gift/ResetStock")
    @ApiOperation("调整礼品库存")
    public BizResult<Boolean> resetStock(@RequestBody ChangeStockRequest request) {
        return getResult((x)->taikooService.resetStock(x), request);
    }
    //endregion

    //region 积分通兑

    /**
     * 积分通兑
     * @param request
     * @return
     */
    @PostMapping("/Bonus/Exchange")
    @ApiOperation("积分通兑")
    public BizResult bonusExchange(@RequestBody BonusExchangeRequest request){
        return getResult((x)->taikooService.bonusExchange(x), request);
    }

    /**
     * 积分通兑退还
     * @param request
     * @return
     */
    @PostMapping("/Bonus/ExchangeRefund")
    @ApiOperation("积分通兑退还")
    public BizResult bonusExchangeRefund(@RequestBody BonusExchangeRefundRequest request){
        return getResult((x)->taikooService.bonusExchangeRefund(x), request);
    }
    //endregion

    //region 商户、业态数据同步,消费积分订阅
    @PostMapping("/Sync/Shop")
    @ApiOperation("商户数据同步")
    public BizResult syncShop(@RequestBody BaseMallIDRequest request){
        return taikooPocService.syncShop(request);
    }

    /**
     * 业态数据同步
     */
    @PostMapping("/Sync/Commercial")
    @ApiOperation("业态数据同步")
    public BizResult syncCommercial(@RequestBody BaseMallIDRequest request){
        return taikooPocService.syncCommercial(request);
    }


    /**
     * 消费积分订阅
     * @param request
     * @return
     */
    @PostMapping("/MQ/consumeBonusNotify")
    @IgnoreResponseBodyAdvice
    public ResultVO consumeBonusNotify(@RequestBody MQConsumeBonus request) {
        return taikooPocService.consumeBonusNotify(request);
    }
    //endregion

    //region 用户OneID、授权登录
    @PostMapping("/OneId/getProjectUser")
    @ApiOperation("查询项目下用户")
    public BizResult<GetMallCardResponse> getProjectUser(@RequestBody OneIdUserRelationRequest request)
    {
        return taikooService.getProjectUser(request);
    }

    @PostMapping("/OneId/bindOneId")
    @ApiOperation("用户授权")
    public BizResult<GetMallCardResponse> bindOneId(@RequestBody UnbindOneIdUserRequest request)
    {
        return taikooService.bindOneId(request);
	}

    //region VIC预约

    /**
     * Vic预约
     * @param request
     * @return
     */
    @PostMapping("/VIC/Reservation")
    @ApiOperation("Vic预约")
    public BizResult<Long> vicReservation(@RequestBody VicReservationRequest request) {
        return getResult(x -> vicReservationService.vicReservation(x), request);
    }

    /**
     * Vic取消预约
     * @param request
     * @return
     */
    @PostMapping("/VIC/CancelReservation")
    @ApiOperation("Vic预约")
    public BizResult<Boolean> cancelVicReservation(@RequestBody VicCancelReservationRequest request) {
        return getResult(x -> vicReservationService.cancelVicReservation(x), request);
    }

    /**
     * 调整预约信息
     * @param request
     * @return
     */
    @PostMapping("/VIC/AdjustReservation")
    @ApiOperation("调整预约信息")
    public BizResult<Boolean> adjustReservation(@RequestBody VicAdjustReservationRequest request) {
        return getResult(x -> vicReservationService.adjustReservation(x), request);
    }

    /**
     * 查询可用预约桌台
     * @param request
     * @return
     */
    @PostMapping("/VIC/GetAvailableTables")
    @ApiOperation("查询可用预约桌台")
    public BizResult<List<VicReservationTableResult>> getAvailableTables(@RequestBody VicAvailableTablesQueryRequest request) {
        return getResult(x -> vicReservationService.getRAvailableTables(x), request);
    }

    /**
     * 同步桌台信息
     * @return
     */
    @PostMapping("/VIC/SyncThirdTables")
    @ApiOperation("同步桌台信息")
    public BizResult syncThirdTables() {
        return vicReservationService.syncThirdTables();
    }

    /**
     * 太古里VIC-查询会员预约结果
     * @param request
     * @return
     */
    @PostMapping("/VIC/QueryReservationResult")
    @ApiOperation("太古里VIC-查询会员预约结果")
    public BizResult queryReservationResult(@RequestBody QueryReservationResultRequest request) {
        return vicReservationService.queryReservationResult(request);
    }

    /**
     * 车场出入场通知
     * @param request
     * @return
     */
    @PostMapping("/VIC/EnterNotify")
    @ApiOperation("太古里VIC-车场出入场通知")
    public BizResult enterNotify(@RequestBody EnterOrExitNotifyRequest request) {
        return vicReservationService.enterNotify(request);
    }

    /**
     * 过期未入场及过期关单
     * @return
     */
    @PostMapping("/VIC/ExpiredOrder")
    @ApiOperation("过期未入场及过期关单")
    public BizResult expiredOrder() {
        return vicReservationService.expiredOrder();
    }

    /**
     * 标记离场
     * @param request
     * @return
     */
    @PostMapping("/VIC/MarkLeave")
    @ApiOperation("标记离场")
    public BizResult<Boolean> markLeave(@RequestBody VicMarkLeaveRequest request) {
        return vicReservationService.markLeave(request);
    }

    /**
     * 查询预约场次
     * @param request
     * @return
     */
    @RequestMapping(value = "/VIC/GetAvailableSessions", method = RequestMethod.POST)
    @ApiOperation("查询预约场次")
    public BizResult<List<AvailableSessionModel>> GetAvailableSessions(
            @RequestBody CheckAvailableReservationRequest request) {
        return vicReservationService.getAvailableSessions(request);
    }

    /**
     * 通知点餐系统异常重试job
     * @return
     */
    @PostMapping("/VIC/ReSyncThird")
    @ApiOperation("通知点餐系统异常重试job")
    public BizResult<Boolean> reSyncThird() {
        vicReservationService.reSyncThird();
        return new BizResult<>();
    }

    /**
     * 太古里VIC-查询指定时间范围内的预约单
     * @param request
     * @return
     */
    @PostMapping("/VIC/ReservationOrderList")
    @ApiOperation("太古里VIC-查询会员预约结果")
    public BizResult<List<ReservationOrderModel>> reservationOrderList(@RequestBody QueryReservationOrderListRequest request) {
        return vicReservationService.reservationOrderList(request);
    }

    /**
     * 太古里VIC-查询今日的预约单
     * @return
     */
    @PostMapping("/VIC/TodayReservationOrderList")
    @ApiOperation("查询今日的预约单")
    public BizResult<ReservationOrderCountModel> reservationToDayOrderList(@RequestBody BaseMallIDRequest request) {
        return vicReservationService.reservationToDayOrderList(request);
    }


    /**
     * 桌位占用情况
     * @param request 包含门店id的请求
     * @return 桌位基本信息列表
     */
    @PostMapping("/VIC/GetDeskOccupancy")
    @ApiOperation("桌位占用情况")
    public BizResult<List<VicTableOccupyRes.TableOccupyResult>> getDeskOccupancy(@RequestBody BaseMallIDRequest request) {
        return BizResultUtil.success(vicReservationService.getDeskOccupancy(request));
    }

    /**
     * 桌位基本信息
     * @param request 包含门店id的请求
     * @return 桌位基本信息列表
     */
    @PostMapping("/VIC/GetDeskBasicInfo")
    @ApiOperation("桌位基本信息")
    public BizResult<VicReservationRecordResponse> getDeskBasicInfo(@RequestBody GetDeskBasicInfoRequest request) {
        return vicReservationService.getDeskBasicInfo(request);
    }

    /**
     * 扫描预约信息
     * @param request 会员码
     * @return 预约记录
     */
    @PostMapping("/VIC/GetReservationInfoByScan")
    @ApiOperation("扫描预约信息")
    public BizResult<VicReservationRecordResponse> getReservationInfoByScan(@RequestBody QueryReservationResultRequest request) {
        return vicReservationService.getReservationInfoByScan(request);
    }

    /**
     * 生成临时单
     * @param request 临时单入参
     * @return 预约记录
     */
    @PostMapping("/VIC/CreateVicReservationRecord")
    @ApiOperation("生成临时单")
    public BizResult<VicReservationRecordResponse> createVicReservationRecord(@RequestBody CreateVicReservationRecordRequest request) {
        return vicReservationService.createVicReservationRecord(request);
    }


    /**
     * 商品分类
     * @param request 商品分类查询请求
     * @return 商品分类列表
     */
    @PostMapping("/VIC/GetProductCategory")
    @ApiOperation("商品分类")
    public BizResult<List<ProductCategoryResponse>> getProductCategory(@RequestBody ProductCategoryRequest request) {
        return BizResultUtil.success(vicReservationService.getProductCategory(request));
    }

    /**
     * 商品信息
     * @param request 分类id（可选）
     * @return 商品信息列表
     */
    @PostMapping("/VIC/GetProductInfo")
    @ApiOperation("商品信息")
    public BizResult<List<ProductInfoResponse>> getProductInfo(@RequestBody ProductRequest request) {
        return BizResultUtil.success(vicReservationService.getProductInfo(request));
    }

    /**
     * 保存堂食订单
     * @param request 堂食订单请求
     * @return 保存结果
     */
    @PostMapping("/VIC/CreateOrder")
    @ApiOperation("保存堂食订单")
    public BizResult<String> createOrder(@RequestBody CreateOrderRequest request) {
        return BizResultUtil.success(vicReservationService.createOrder(request));
    }


    /**
     * 转台
     * @param request 转台请求
     * @return 转台结果
     */
    @PostMapping("/VIC/ChangeDesk")
    @ApiOperation("转台")
    public BizResult<String> changeDesk(@RequestBody ChangeDeskRequest request) {
        return BizResultUtil.success(vicReservationService.changeDesk(request));
    }

    /**
     * 结账
     * @param request 结账请求
     * @return 结账结果
     */
    @PostMapping("/VIC/Checkout")
    @ApiOperation("结账")
    public BizResult<Boolean> checkout(@RequestBody CheckoutRequest request) {
        return BizResultUtil.success(vicReservationService.checkout(request));
    }

    /**
     * 出餐状态查询
     * @param request 出餐状态查询请求
     * @return 出餐状态查询结果
     */
    @PostMapping("/VIC/GetOrderServingStatus")
    @ApiOperation("出餐状态查询")
    public BizResult<String> getOrderServingStatus(@RequestBody GetOrderServingStatusRequest request) {
        return BizResultUtil.success(vicReservationService.getOrderServingStatus(request.getMallID(),request.getOrderId()));
    }

    /**
     * 查询当天未出餐状态的订单
     * @return 出餐状态查询结果
     */
    @PostMapping("/VIC/UpdateOrderServingStatus")
    @ApiOperation("查询当天未出餐状态的订单")
    public void updateOrderServingStatus() {
       vicReservationService.updateOrderServingStatus();
    }

    /**
     * 订单总计
     * @param request 入参
     * @return 订单总计结果
     */
    @PostMapping("/VIC/GetReservationInfoOrder")
    @ApiOperation("订单总计")
    public BizResult<VicReservationRecord.VicOrderDish> getReservationInfoOrder(@RequestBody GetDeskBasicInfoOrderRequest request) {
        return vicReservationService.getReservationInfoOrder(request);
    }

    /**
     * 查询会员卡
     * @param request 入参
     * @return 结果
     */
    @PostMapping("/VIC/GetMallCard")
    @ApiOperation("查询会员卡")
    public BizResult<GetMallCardResponse> getMallCard(@RequestBody QueryGetMallCardRequest request) {
        return BizResultUtil.success(vicReservationService.getMallCard(request));
    }
    //endregion
}
