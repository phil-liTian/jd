package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.common.annotations.IgnoreResponseBodyAdvice;

import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.contract.base.*;
import com.jd.mallcoo.custom.contract.base.mq.MQBindAndUnBindCarRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQUseCancelNotifyRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQUseCouponRequest;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.MQConsumeBonus;
import com.jd.mallcoo.custom.contract.dto.yidigang.PayNotifyResponse;

import com.jd.mallcoo.custom.contract.request.xingheCZK.*;
import com.jd.mallcoo.custom.contract.response.xingheCZK.*;
import com.jd.mallcoo.custom.core.service.custom.XingHeCZKService;
import com.jd.mallcoo.custom.core.service.custom.XingHeService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@RestController
@RequestMapping("/XingHe")
@Api(tags = "星河服务接口")
public class XingHeController extends BaseContoller{
    @Autowired
    XingHeCZKService xingHeCZKService;
    @Autowired
    private XingHeService xingHeService;

    @RequestMapping(value = "/orderExpire", method = RequestMethod.POST)
    @ApiOperation("超时未支付，取消订单")
    public BizResult<Boolean> orderExpire() {
        //超时未支付 定时任务
        xingHeCZKService.orderExpire();

        return new BizResult(true);

    }

    @RequestMapping(value = "/recordExpire", method = RequestMethod.POST)
    @ApiOperation("转赠记录超时取消")
    public BizResult<Boolean> recordExpire() {

        //转赠记录超时取消
        xingHeCZKService.recordExpire();

        return new BizResult(true);
    }

    @PostMapping(value = "/PayNotify")
    @ApiOperation("支付中心回调-支付通知")
    @IgnoreResponseBodyAdvice
    public PayNotifyResponse payNotify(@RequestBody PayNotifyRequest request) {
        return xingHeCZKService.payNotify(request);
    }

    @PostMapping(value = "/RefundNotify")
    @ApiOperation("支付中心回调-退款通知")
    @IgnoreResponseBodyAdvice
    public PayNotifyResponse refundNotify(@RequestBody RefundNotifyDto request) {
        return xingHeCZKService.refundNotify(request);
    }

    @RequestMapping(value = "/InvoiceCenterNotify", method = RequestMethod.POST)
    @ApiOperation("发票状态变更通知")
    public BizResult<Boolean> InvoiceCenterNotify(
            @RequestBody InvoiceCenterNotifyRequest request) {
        return getResult(x -> xingHeCZKService.invoiceCenterNotify(x), request);
    }

    //region 充值、购卡订单 重试查询
    @PostMapping(value = "/ProductSaleOrderJob")
    @ApiOperation("充值/购卡订单定时任务")
    public BizResult<Boolean> ProductSaleOrderJob() {
        xingHeCZKService.productSaleOrderJob();
        return new BizResult(true);
    }
    //endregion


    @PostMapping(value = "/GetPayOrderInfo")
    @ApiOperation("支付订单信息查询可用提货卡")
    public BizResult<GetPayOrderInfoResponse> GetPayOrderInfo(@RequestBody GetPayOrderInfoRequest request) {
//        String orderID = request.getOrderNo();
//        boolean startsWithPOtde = false;
//        if (orderID != null && orderID.length() >= 5) {
//            startsWithPOtde = orderID.startsWith("POtde");
//        }
//        if(startsWithPOtde){
//            //电商订单 V2 支持提货卡
//            return xingHeCZKService.getPayOrderInfoV2(request);
//        }
//        //团购订单 V1 仅通用卡
        return xingHeCZKService.getPayOrderInfo(request);
    }

    @PostMapping(value = "/PayOrderCardConsume")
    @ApiOperation("支付订单 扣款接口")
    public BizResult<Boolean> PayOrderCardConsume(@RequestBody PayOrderCardConsumeRequest request) {
//        String orderID = request.getOrderNo();
//        boolean startsWithPOtde = false;
//        if (orderID != null && orderID.length() >= 5) {
//            startsWithPOtde = orderID.startsWith("POtde");
//        }
//        if(startsWithPOtde){
//            //电商订单 V2 支持提货卡
//            return getResult(x -> xingHeCZKService.payOrderCardConsumeV2(x), request);
//        }
//        //团购订单 V1 仅通用卡
        return getResult(x -> xingHeCZKService.payOrderCardConsume(x), request);
    }

    //region 支付中心调用
    @PostMapping(value = "/culsite/culapp/queryOrderTxn", consumes = "application/x-www-form-urlencoded;charset=UTF-8")
    @ApiOperation("支付订单 查询接口")
    @IgnoreResponseBodyAdvice
    public BaseUpCardResponse<QueryOrderTxnResponse> QueryOrderTxn(@ModelAttribute QueryOrderTxnRequest request) {
        return xingHeCZKService.QueryOrderTxn(request);
    }

    @PostMapping(value = "/culsite/culapp/iprfByOrderId", consumes = "application/x-www-form-urlencoded;charset=UTF-8")
    @ApiOperation("支付订单 退款接口")
    @IgnoreResponseBodyAdvice
    public BaseUpCardResponse<List<IprfByOrderIdResponse>> IprfByOrderId(@ModelAttribute IprfByOrderIdRequest request) {
        return xingHeCZKService.IprfByOrderId(request);
    }

    @PostMapping(value = "/culsite/culapp/queryIprfByOrderId/para", consumes = "application/x-www-form-urlencoded;charset=UTF-8")
    @ApiOperation("支付订单 退款订单查询")
    @IgnoreResponseBodyAdvice
    public BaseUpCardResponse<QueryIprfByOrderIdResponse> QueryIprfByOrderId(@ModelAttribute QueryIprfByOrderIdRequest request) {
        return xingHeCZKService.QueryIprfByOrderId(request);
    }

    //定时功能 提货款支付订单 查询退款中的订单？
    @PostMapping(value = "/RefundOrderJob")
    @ApiOperation("退款订单定时任务")
    public BizResult<Boolean> RefundOrderJob() {
        xingHeCZKService.refundOrderJob();
        return new BizResult(true);
    }

    //手动触发 提货款支付订单 超限次 退款失败订单
    @PostMapping(value = "/RefundOrderRetryTask")
    @ApiOperation("退款订单重试操作")
    public BizResult<Boolean> RefundOrderTask(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> xingHeCZKService.refundOrderTask(x), request);

    }


    //定时功能 提货卡订单 奖励发放任务
    @PostMapping(value = "/OrderRewardSendJob")
    @ApiOperation("奖励发放定时任务")
    @IgnoreResponseBodyAdvice
    public ResultVO<Boolean> OrderRewardSendJob() {
        return xingHeCZKService.orderRewardSendJob();
    }

    //endregion



    @PostMapping(value = "/ShoppingCardConfig")
    @ApiOperation("提货卡基础配置")
    public BizResult<String> ShoppingCardConfig(@RequestBody ShoppingCardConfigRequest request) {
        return getResult(x -> xingHeCZKService.shoppingCardConfig(x), request);
    }


    @PostMapping(value = "/GetCardTypeByBinNo")
    @ApiOperation("查询卡类别")
    public BizResult<List<GetCardTypeByBinNoResponse>> GetCardTypeByBinNo(@RequestBody GetCardTypeByBinNoRequest request) {
        return getResult(x -> xingHeCZKService.getCardTypeByBinNo(x), request);
    }

    @RequestMapping(value = "/HasPaymentPassword", method = RequestMethod.POST)
    @ApiOperation("是否已设置支付密码")
    public BizResult<Boolean> HasPaymentPassword(
            @RequestBody GetPayOrderInfoRequest request) {
        var userRequest = new BaseUserIdRequest(request.getUserID(), request.getMallID());
        return xingHeCZKService.hasPaymentPassword(userRequest);
    }

    /**
     * 每日 定时任务
     */
    @RequestMapping(value = "/OrderRewardJob", method = RequestMethod.POST)
    @ApiOperation("订单奖励明细扩展")
    public BizResult<Boolean> orderRewardJob() {
        xingHeCZKService.orderRewardJob();
        return BizResultUtil.success();
    }

    //region  核销券消费积分
    /**
     * 券核销事件
     */
    @RequestMapping(value = "/UseCoupon", method = RequestMethod.POST)
    @ApiOperation("券核销事件")
    public  BizResult  useCoupon(@RequestBody MQUseCouponRequest request) {
        return xingHeService.useCoupon(request);
    }


    /**
     * 撤销核销事件
     */
    @RequestMapping(value = "/UseCancelCoupon", method = RequestMethod.POST)
    @ApiOperation("撤销核销事件")
    public BizResult useCancelCoupon(@RequestBody MQUseCancelNotifyRequest request)
    {
        return xingHeService.useCancelCoupon(request);
    }


    /**
     * 执行消费积分
     * @return
     */
    @PostMapping("/ExecuteConsume")
    @GetMapping("/ExecuteConsume")
    @ApiOperation("执行消费积分")
    public BizResult<Long> executeConsume(){
        return xingHeService.executeConsume();
    }
    //endregion

    /**
     * 消费积分事件for客户经理功能
     */
    @PostMapping("MQ/ConsumeBonusNotify")
    @ApiOperation("消费积分事件for客户经理功能")
    public BizResult consumeBonusNotify(@RequestBody MQConsumeBonus request) {
        return xingHeService.customerManagerNotify(request);
    }

    /**
     * 企微消息发送(tsp定时发送)
     */
    @PostMapping("/weComSend")
    @ApiOperation("企微消息发送(tsp定时发送)")
    public BizResult weComSend() {
        return xingHeService.weComSend();
    }

    //region 绑定车牌通知
    /**
     * 绑定车牌和解绑车牌推送
     * @param request
     * @return
     */
    @PostMapping("/MQBindAndUnBindCar")
    @ApiOperation("车牌绑解通知")
    public BizResult MQBindAndUnBindCar(@RequestBody MQBindAndUnBindCarRequest request) {
        return xingHeService.MQBindAndUnBindCar(request);
    }
    //endregion

    //region 获取预升黑卡数据
    @PostMapping("/PullingPreUpgradeBlackCard")
    @ApiOperation("获取预升黑卡数据")
    public BizResult pullingPreUpgradeBlackCard(@RequestParam("mallId") Long mallId){
        return xingHeService.pullingPreUpgradeBlackCard(mallId);
    }

    @PostMapping("/PullingPreUpgradeBlackCardV2")
    @ApiOperation("获取预升黑卡数据(测试)")
    public BizResult pullingPreUpgradeBlackCardV2(@RequestParam("mallId") Long mallId){
        return xingHeService.pullingPreUpgradeBlackCardV2(mallId);
    }
    //endregion
}
