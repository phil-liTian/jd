package com.jd.mallcoo.open.api.web.client.paycenter;

import com.jd.mallcoo.open.api.web.client.paycenter.request.*;
import com.jd.mallcoo.open.api.web.client.paycenter.response.*;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;

/**
 * 支付中心API客户端封装
 */
@Component
public class PayCenterClient {

    private static final Logger logger = LoggerFactory.getLogger(PayCenterClient.class);

    @Resource
    private PayCenterApi payCenterApi;

    public LaResponseData<CreateOrderResponse> lakalaCreate(CreateOrderRequest request) {
        try {
            return payCenterApi.lakalaCreate(request);
        } catch (Exception e) {
            logger.error("lakalaCreate exception", e);
            return null;
        }
    }

    public LaResponse lakalaSyncOrder(SyncOrderRequest request) {
        try {
            return payCenterApi.lakalaSyncOrder(request);
        } catch (Exception e) {
            logger.error("lakalaSyncOrder exception", e);
            return null;
        }
    }

    public LaResponse lakalaSyncPayResult(SyncPayResultRequest request) {
        try {
            return payCenterApi.lakalaSyncPayResult(request);
        } catch (Exception e) {
            logger.error("lakalaSyncPayResult exception", e);
            return null;
        }
    }

    public LaResponseData<OrderQueryResponse> lakalaOrderQuery(OrderQueryRequest request) {
        try {
            return payCenterApi.lakalaOrderQuery(request);
        } catch (Exception e) {
            logger.error("lakalaOrderQuery exception", e);
            return null;
        }
    }

    public LaResponseData<RefundResponse> lakalaRefund(RefundRequest request) {
        try {
            return payCenterApi.lakalaRefund(request);
        } catch (Exception e) {
            logger.error("lakalaRefund exception", e);
            return null;
        }
    }

    public LaResponse lakalaSyncRefundResult(RefundResultRequest request) {
        try {
            return payCenterApi.lakalaSyncRefundResult(request);
        } catch (Exception e) {
            logger.error("lakalaSyncRefundResult exception", e);
            return null;
        }
    }

    public LaResponseData<RefundQueryResponse> lakalaRefundQuery(RefundQueryRequest request) {
        try {
            return payCenterApi.lakalaRefundQuery(request);
        } catch (Exception e) {
            logger.error("lakalaRefundQuery exception", e);
            return null;
        }
    }

    public LaResponse lakalaCancelOrder(CancelOrderRequest request) {
        try {
            return payCenterApi.lakalaCancelOrder(request);
        } catch (Exception e) {
            logger.error("lakalaCancelOrder exception", e);
            return null;
        }
    }
}