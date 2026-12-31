package com.jd.mallcoo.tuan.api.core.service;

import com.jd.mallcoo.tuan.api.core.client.Coupon2ApiClient;
import com.jd.mallcoo.tuan.api.core.client.dto.GetCouponListByBusinessIDsOut;
import com.jd.mallcoo.tuan.api.core.client.request.*;
import com.jd.mallcoo.tuan.api.core.client.response.CVRByMallIDAndIDs;
import com.jd.mallcoo.tuan.api.core.client.response.CVRByMallIDAndIDsModel;
import com.jd.mallcoo.tuan.api.core.client.response.GetCouponListByBusinessIDsModel;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.common.exception.BizException;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import reactor.util.function.Tuple3;
import reactor.util.function.Tuples;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;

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
     * 获取券包详情
     */
    public Map<String, List<GetCouponListByBusinessIDsOut>> getCouponList(long mallId, long userId, List<String> orderItemId) {
        try {
            GetCouponListByBusinessIDsParam param = new GetCouponListByBusinessIDsParam();
            param.setBusinessIdList(orderItemId);
            param.setMallId(mallId);

            ResponseModel<GetCouponListByBusinessIDsModel> response = coupon2ApiClient.getCouponListByBusinessIDs(param);
            if (response.getCode() == APIClientCode.Success.getCode() && response.getData() != null && response.getData().getGetCouponListByBusinessIDsDic() != null
                    && !response.getData().getGetCouponListByBusinessIDsDic().isEmpty()) {
                return response.getData().getGetCouponListByBusinessIDsDic();
            }
            return null;
        } catch (Exception ex) {
            log.error("", ex);
            return null;
        }
    }

    /**
     * 获取券包详情
     */
    public List<GetCouponListByBusinessIDsOut> getCouponList(long mallId, long userId, String orderItemId) {
        try {
            GetCouponListByBusinessIDsParam param = new GetCouponListByBusinessIDsParam();
            List<String> businessIdList = new ArrayList<>();
            businessIdList.add(orderItemId);
            param.setBusinessIdList(businessIdList);
            param.setMallId(mallId);

            ResponseModel<GetCouponListByBusinessIDsModel> response = coupon2ApiClient.getCouponListByBusinessIDs(param);
            if (response.getCode() == APIClientCode.Success.getCode() && response.getData() != null && response.getData().getGetCouponListByBusinessIDsDic() != null
                    && !response.getData().getGetCouponListByBusinessIDsDic().isEmpty()) {
                return response.getData().getGetCouponListByBusinessIDsDic().get(orderItemId);
            }
            return null;
        } catch (Exception ex) {
            log.error("", ex);
            return null;
        }
    }

    public List<CVRByMallIDAndIDs> getBatchCVRByMallIDAndID(long mallID, List<Long> cardIds) {
        CVRByMallIDAndIDsParam param = new CVRByMallIDAndIDsParam();
        List<CVRSearch> cVRSearchList = new ArrayList<>();
        cardIds.forEach(cardId -> {
            cVRSearchList.add(new CVRSearch(mallID, cardId));
        });
        param.setCVRSearchList(cVRSearchList);
        ResponseModel<CVRByMallIDAndIDsModel> response = coupon2ApiClient.getBatchCVRByMallIDAndID(param);
        if (response.getCode() == APIClientCode.Success.getCode() && response.getData() != null && response.getData().getCVRModelList() != null
                && !response.getData().getCVRModelList().isEmpty()) {
            return response.getData().getCVRModelList();
        }
        return null;
    }

    public CVRByMallIDAndIDs getCVRByMallIDAndID(long mallID, long crvID) {
        CVRByMallIDAndIDsParam param = new CVRByMallIDAndIDsParam();
        List<CVRSearch> cVRSearchList = new ArrayList<>();
        cVRSearchList.add(new CVRSearch(mallID, crvID));
        param.setCVRSearchList(cVRSearchList);
        ResponseModel<CVRByMallIDAndIDsModel> response = coupon2ApiClient.getBatchCVRByMallIDAndID(param);
        if (response.getCode() == APIClientCode.Success.getCode() && response.getData() != null && response.getData().getCVRModelList() != null
                && !response.getData().getCVRModelList().isEmpty()) {
            return response.getData().getCVRModelList().get(0);
        }
        return null;
    }

    /**
     * 批量判断卡券是否可退
     * 此方法只做弱验证，只有卡券接口返回信息中有卡券被使用时返回不可退，其他情况均返回可退，后台退款审核时强验证
     */
    public List<Tuple3<String, Boolean, String>> batchCanReturnCouponAsyncV2(long mallId, long userId, List<String> orderItemId) {
        //去除UID,支持券转赠
        var res = coupon2ApiClient.checkCancelByBusinessIDs(new CheckCancelByBusinessIDsParam(mallId, orderItemId));
        if (res.getCode() != CodeEnum.SUCCESS.getCode()) {
            return null;
        }
        List<Tuple3<String, Boolean, String>> list = new ArrayList<>();
        res.getData().forEach(c -> {
            list.add(Tuples.of(c.getBusinessId(), c.getCode() == CodeEnum.SUCCESS.getCode(), c.getCodeMsg()));
        });
        return list;
    }
}