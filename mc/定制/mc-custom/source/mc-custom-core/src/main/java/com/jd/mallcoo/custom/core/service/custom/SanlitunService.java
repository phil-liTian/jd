package com.jd.mallcoo.custom.core.service.custom;

import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.PayNotifyRequest;
import com.jd.mallcoo.custom.contract.base.RefundNotifyDto;
import com.jd.mallcoo.custom.contract.dto.sanlitun.*;
import com.jd.mallcoo.custom.contract.dto.yidigang.PayNotifyResponse;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.core.client.paycenter.ClientPay;
import com.jd.mallcoo.custom.core.client.paycenter.PaymentBaseResponse;
import com.jd.mallcoo.custom.core.client.paycenter.dto.CombineOrderStateQueryRequest;
import com.jd.mallcoo.custom.core.client.paycenter.dto.*;
import com.jd.mallcoo.custom.core.client.thirdapi.TrdHttpClient;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyHttpRequest;
import com.jd.mallcoo.custom.core.repository.mongo.sanlitun.SanlitunMedalRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.util.ArrayList;
import java.util.List;

/**
 * 支付封装出去的接口，可能会
 */
@Service
public class SanlitunService extends ServiceBase {
    private final int APPTARGET = 30;

    @Autowired
    private SanlitunMedalRepository sanlitunMedalRepository;

    @Autowired
    private ClientPay clientPay;
    @Autowired
    private TrdHttpClient trdHttpClient;

    public List<MedaConfigResponse> medaConfig(BaseMallIDRequest request) {
        return sanlitunMedalRepository.query(Criteria.where("MallID").is(request.getMallID()), MedaConfigResponse.class);
    }

    /**
     * 创建支付合单订单
     *
     * @param param
     * @return
     */
    public CreatePayOrderResponse createCombinePayOrder(CreatePayOrderRequest param) {
        CombineCreateOrderRequest request = JSON.parseObject(JSON.toJSONString(param), CombineCreateOrderRequest.class);
        request.setPayTarget(APPTARGET);
        request.setUserId(0);
        request.setAmount(request.getTotalAmount());
        request.setOrderNo(request.getCombineOrderNo());
        request.getPaymentOrderList().stream().forEach(l -> {
            var shareExtend = new CombineCreateOrderRequest.SubPaymentOrder.SharingDataExtend();
            shareExtend.setNeedFreeze(true);
            shareExtend.setSharingData(new ArrayList<>());
            l.setSharingDataExtend(shareExtend);
        });
        //兼容错误参数
        request.setExpireMintues(param.getExpireMinutes());
        PaymentBaseResponse<CombinePayOrderResponse> createResponse = clientPay.CombineCreateOrder(request);
        //检查response
        checkResponse(createResponse);

        CreatePayOrderResponse result = JSON.parseObject(JSON.toJSONString(createResponse.getData()), CreatePayOrderResponse.class);
        //去掉订单前缀
        result.setCombineOrderId(createResponse.getData().getPayOrderId());
        return result;
    }


    /**
     * 查询支付订单状态
     *
     * @param param
     * @return
     */
    public OrderStateQueryResponse combineOrderStateQuery(OrderStateQueryRequest param) {
        CombineOrderStateQueryRequest request = JSON.parseObject(JSON.toJSONString(param), CombineOrderStateQueryRequest.class);
        var orderStateQueryResponse = clientPay.CombineOrderStateQuery(request);
        //检查response
        checkResponse(orderStateQueryResponse);
        OrderStateQueryResponse result = JSON.parseObject(JSON.toJSONString(orderStateQueryResponse.getData()), OrderStateQueryResponse.class);
        result.getSubPayOrderStatus().stream().forEach(l -> {
            l.setExpireTime(convertUtcDateTimeNoTimeZone(l.getExpireTime()));
            l.setPaymentTime(convertUtcDateTimeNoTimeZone(l.getPaymentTime()));
        });
        return result;
    }


    /**
     * 创建合并退款单
     *
     * @param param
     * @return
     */
    public CreateRefundOrderResponse createCombineOrderRefund(CreateRefundOrderRequest param) {
        CombineCreateRefundRequest request = JSON.parseObject(JSON.toJSONString(param), CombineCreateRefundRequest.class);
        request.setOperatorName("开放平台");
        request.setOperatorUserId(0L);
        PaymentBaseResponse<CombineCreateRefundResponse> response = clientPay.CombineCreateRefund(request);
        //检查response
        checkResponse(response);
        response.getData().setApplyTime(convertUtcDateTime((response.getData().getApplyTime())));
        response.getData().setRefundTime(convertUtcDateTime((response.getData().getRefundTime())));
        CreateRefundOrderResponse result = JSON.parseObject(JSON.toJSONString(response.getData()), CreateRefundOrderResponse.class);
        return result;
    }

    /**
     * 获取合并订单相关信息
     *
     * @param param
     * @return
     */
    public CombineOrderInfoResult getCombineOrderInfo(CombineOrderInfoParam param) {
        CombineOrderInfoRequest request = new CombineOrderInfoRequest();
        request.setMallId(param.getMallID());
        request.setOrderId(param.getOrderId());
        PaymentBaseResponse<CombineOrderInfoResponse> response = clientPay.CombineOrderInfo(request);
        //检查response
        checkResponse(response);

        CombineOrderInfoResult result = JSON.parseObject(JSON.toJSONString(response.getData()), CombineOrderInfoResult.class);
        return result;
    }

    /**
     * 合并订单支付渠道预下单
     *
     * @param param
     * @return
     */
    public CombineOrderPayParamsResult getCombineOrderParams(CombineOrderPayParamsParam param) {
        CombineOrderPayParamsRequest request = JSON.parseObject(JSON.toJSONString(param), CombineOrderPayParamsRequest.class);
        PaymentBaseResponse<CombineOrderPayParamsResponse> response = clientPay.CombineOrderPayParams(request);
        //检查response
        checkResponse(response);

        CombineOrderPayParamsResult result = JSON.parseObject(JSON.toJSONString(response.getData()), CombineOrderPayParamsResult.class);
        return result;
    }

    /**
     * 解冻资金
     *
     * @param param
     * @return
     */
    public SharingFinishOrderResult sharingFinishOrder(SharingFinishOrderParam param) {
        SharingFinishOrderRequest request = JSON.parseObject(JSON.toJSONString(param), SharingFinishOrderRequest.class);
        request.setPayTarget(APPTARGET);
        PaymentBaseResponse<SharingFinishOrderResponse> response = clientPay.CombineSharingFinishOrder(request);
        //检查response
        checkResponse(response);

        SharingFinishOrderResult result = JSON.parseObject(JSON.toJSONString(response.getData()), SharingFinishOrderResult.class);
        return result;
    }


    /**
     * 支付成功通知
     *
     * @param request
     * @return
     */
    public PayNotifyResponse payNotify(PayNotifyRequest request) {
        var SLTPaymentConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(10000L, "SLTPayment"));
        if (SLTPaymentConfig.getCode() == 1) {
            request.setPaymentTime(convertUtcDateTime(request.getPaymentTime()));
            var result = trdHttpClient.Any(new AnyHttpRequest() {{
                setMethod("payNotify");
                setMallID(Long.parseLong(SLTPaymentConfig.getData().getConfigValue()));
                setRequestObjs(new ArrayList<>() {{
                    add(JsonUtil.serialize(request));
                }});
            }});
            if (result.code == 1) {
                return new PayNotifyResponse(1);
            } else {
                return new PayNotifyResponse(result.code, result.Message);
            }
        }
        return new PayNotifyResponse(0, "未找到Mallid配置");
    }

    /**
     * 退款通知
     *
     * @param request
     * @return
     */
    public PayNotifyResponse refundNotify(RefundNotifyDto request) {
        var SLTPaymentConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(10000L, "SLTPayment"));
        if (SLTPaymentConfig.getCode() == 1) {
            request.setRefundTime(convertUtcDateTime(request.getRefundTime()));
            var result = trdHttpClient.Any(new AnyHttpRequest() {{
                setMethod("refundNotify");
                setMallID(Long.parseLong(SLTPaymentConfig.getData().getConfigValue()));
                setRequestObjs(new ArrayList<>() {{
                    add(JsonUtil.serialize(request));
                }});
            }});
            if (result.code == 1) {
                return new PayNotifyResponse(1);
            } else {
                return new PayNotifyResponse(result.code, result.Message);
            }
        }
        return new PayNotifyResponse(0, "未找到Mallid配置");
    }

    //region 私有方法

    /**
     * 检查response
     * 此工具类可以抽象到全局工具类中，但是需要PaymentBaseResponse继承更高级别的response
     *
     * @param response
     * @param <T>
     */
    private <T> void checkResponse(PaymentBaseResponse<T> response) {
        if (response == null) {
            throw new BizException(0, response.getMessage());
        }
        if (response.getCode() != 1) {
            throw new BizException(response.getCode(), response.getMessage());
        }
        if (response.getData() == null) {
            throw new BizException(0, "未知异常");
        }
    }


    /**
     * 转换c#的时间变成一般的格式
     *
     * @param dateTimeString
     * @return
     */
//    private String convertUtcDateTime(String dateTimeString) {
//        //切换时间格式
//        SimpleDateFormat sdf1 = new SimpleDateFormat("yyyy-MM-dd'T'HH:mm:ssXXX");
//        SimpleDateFormat sdf2 = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss");
//        try {
//            return sdf2.format(sdf1.parse(dateTimeString));
//        } catch (ParseException e) {
//            return dateTimeString;
//        }
//    }

    /**
     * 转换c#的时间变成一般的格式
     *
     * @param dateTimeString
     * @return
     */
    private String convertUtcDateTimeNoTimeZone(String dateTimeString) {
        //切换时间格式
        SimpleDateFormat sdf1 = new SimpleDateFormat("yyyy-MM-dd'T'HH:mm:ss");
        SimpleDateFormat sdf2 = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss");
        try {
            return sdf2.format(sdf1.parse(dateTimeString));
        } catch (ParseException e) {
            return dateTimeString;
        }
    }

    //endregion

}
