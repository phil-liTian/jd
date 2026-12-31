package com.jd.mallcoo.open.api.web.client.coupon;

import com.jd.mallcoo.open.api.web.client.coupon.request.*;
import com.jd.mallcoo.open.api.web.client.coupon.response.*;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.util.List;
import java.util.function.Supplier;

/**
 * 卡券API客户端封装
 */
@Component
public class CouponClient {

    private static final Logger logger = LoggerFactory.getLogger(CouponClient.class);

    @Resource
    private CouponApiClient couponApiClient;

    private <T> T execute(String methodName, Supplier<ResultVO<T>> supplier) {
        try {
            ResultVO<T> result = supplier.get();
            if (result != null && result.data != null) {
                return result.data;
            } else {
                logger.info("{} failed", methodName);
                return null;
            }
        } catch (Exception e) {
            logger.error("{} exception", methodName, e);
            return null;
        }
    }

    public CouponPageByUIDResult couponPageByUID(CouponPageByUIDParam request) {
        return execute("couponPageByUID", () -> couponApiClient.couponPageByUID(request));
    }

    public CouponDetailModel couponByIDOrVCode(CouponByIDOrVCodeParam request) {
        return execute("couponByIDOrVCode", () -> couponApiClient.couponByIDOrVCode(request));
    }

    public List<GetCouponResult> getMultiCoupon(GetMultiCouponParam request) {
        return execute("getMultiCoupon", () -> couponApiClient.getMultiCoupon(request));
    }

    public GetCouponByUserAndShopModel getCouponByUserAndShop(GetCouponByUserAndShopParam request) {
        return execute("getCouponByUserAndShop", () -> couponApiClient.getCouponByUserAndShop(request));
    }

    public CancelUseCouponResult cancelUseCoupon(CancelUseCouponParam request) {
        return execute("cancelUseCoupon", () -> couponApiClient.cancelUseCoupon(request));
    }

    public GetPICMIDByAPPIDResult getPICMIDByAPPID(GetPICMIDByAPPIDParam request) {
        return execute("getPICMIDByAPPID", () -> couponApiClient.getPICMIDByAPPID(request));
    }

    public List<GetPutInCouponRuleManageModel> getPutInCouponRuleManage(GetPutInCouponRuleManageParam request) {
        return execute("getPutInCouponRuleManage", () -> couponApiClient.getPutInCouponRuleManage(request));
    }

    public List<GetPutInCouponRuleManageModelV2> getPutInCouponRuleManageV2(GetPutInCouponRuleManageParam request) {
        return execute("getPutInCouponRuleManageV2", () -> couponApiClient.getPutInCouponRuleManageV2(request));
    }

    public UseCouponResult useCoupon(UseCouponRequest request) {
        return execute("useCoupon", () -> couponApiClient.useCoupon(request));
    }

    public UseCouponResult useCouponCanNotUsePark(UseCouponRequest request) {
        return execute("useCouponCanNotUsePark", () -> couponApiClient.useCouponCanNotUsePark(request));
    }

    public BatchUseCouponResult batchUseCoupon(BatchUseCouponParam request) {
        return execute("batchUseCoupon", () -> couponApiClient.batchUseCoupon(request));
    }

    public GetCouponByVCodeResult getCouponByVCode(GetCouponByVCodeRequest request) {
        return execute("getCouponByVCode", () -> couponApiClient.getCouponByVCode(request));
    }
}