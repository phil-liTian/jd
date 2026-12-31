package com.jd.mallcoo.tuan.service.core.service;

import com.jd.mallcoo.tuan.service.core.client.Coupon2ApiClient;
import com.jd.mallcoo.tuan.service.core.client.request.CancelByBusinessIDParam;
import com.jd.mallcoo.tuan.service.core.client.request.FreezeAndThawParam;
import com.jd.mallcoo.tuan.service.core.client.response.CancelByBusinessIDModel;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.common.exception.BizException;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

@Service
public class Coupon2Service {

    private static final Logger log = LoggerFactory.getLogger(Coupon2Service.class);
    @Autowired
    private Coupon2ApiClient coupon2ApiClient;

    /**
     * 冻结或解冻卡券
     */
    public boolean freezeCouponV2(boolean isFreeze, long mallId, long userId, String orderItemId, long opId, String opName, boolean fromSystem) {
        try {
            if (StringUtils.isBlank(opName)) {
                opName = "user name is null ";
            }

            FreezeAndThawParam param = new FreezeAndThawParam();
            param.setMallId(mallId);
            param.setBussinessId(orderItemId);
            param.setChangeChannel(CouponChangeChannelV2.Groupbuy.getCode());
            param.setChangePeopleId(opId);
            param.setChangePeople(opName);
            param.setChangePlatform(fromSystem ? CouponChangePlatformV2.Other.getCode() : CouponChangePlatformV2.Web.getCode());
            param.setIsFreeze(isFreeze);

            ResponseModel<Void> response = coupon2ApiClient.freezeAndThaw(param);

            if (response == null)
                throw new BizException(CodeEnum.FAIL.getCode(), "freeze coupon response empty");

            APIClientCode anEnum = CommonEnum.getEnum(response.getCode(), APIClientCode.class);
            return switch (anEnum) {
                case Failure -> throw new BizException(CodeEnum.FAIL.getCode(), "failed to freeze coupon");
                case Success, DataIsNull -> true;
                case NotCancelCoupon -> false;
                default ->
                        throw new BizException(CodeEnum.FAIL.getCode(), "invalid freeze coupon code " + response.getCode());
            };
        } catch (Exception e) {
            log.error("", e);
            throw e;
        }
    }


    /**
     * 删除券
     */
    public boolean deleteCouponV2(long mallId, long uid, String businessId, String changePeople, long changePeopleId) {
        CancelByBusinessIDParam param = new CancelByBusinessIDParam();
        param.setMallId(mallId);
        param.setBusinessId(businessId);
        param.setChangeChannel(CouponChangeChannelV2.Groupbuy.getCode());
        param.setChangePeopleId(changePeopleId);
        param.setChangePeople(changePeople);
        param.setChangePlatform(CouponChangePlatformV2.Other.getCode());

        ResponseModel<List<CancelByBusinessIDModel>> res = coupon2ApiClient.cancelByBusinessID(param);
        return res.getCode() == APIClientCode.Success.getCode() || res.getCode() == APIClientCode.NotCancelCoupon.getCode();
    }

}