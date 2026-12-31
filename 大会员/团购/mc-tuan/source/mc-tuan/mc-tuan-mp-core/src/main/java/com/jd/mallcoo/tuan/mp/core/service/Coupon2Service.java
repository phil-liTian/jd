package com.jd.mallcoo.tuan.mp.core.service;

import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.common.exception.BizException;
import com.jd.mallcoo.tuan.mp.core.client.Coupon2ApiClient;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import com.jd.mallcoo.tuan.mp.core.client.dto.GetCouponListByBusinessIDsOut;
import com.jd.mallcoo.tuan.mp.core.client.dto.PutInEntity;
import com.jd.mallcoo.tuan.mp.core.client.request.*;
import com.jd.mallcoo.tuan.mp.core.client.response.*;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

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


    /**
     * 判断卡券是否可退
     */
    public ResponseModel<Integer> canReturnCoupon(long mallId, long userId, String orderItemId) {
        try {
            CheckCancelByBusinessIDParam param = new CheckCancelByBusinessIDParam();
            param.setMallId(mallId);
            param.setBussinessId(orderItemId);

            ResponseModel<List<CancelByBusinessIDModel>> res = coupon2ApiClient.checkCancelByBusinessID(param);

            if (res.getCode() == APIClientCode.NotCancelCoupon.getCode()
                    || res.getCode() == APIClientCode.HasExecpCoupon.getCode()
                    || res.getCode() == APIClientCode.DataIsNull.getCode()) {
                return new ResponseModel<>(res.getCode(), res.getMessage());
            }

            return new ResponseModel<>(APIClientCode.Success.getCode());

        } catch (Exception ex) {
            log.error("", ex);
            return new ResponseModel<>(APIClientCode.Unknown.getCode(), ex.getMessage());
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

    /**
     * 通过投放ID获取券规则
     *
     * @param mallId    商城ID
     * @param putIdList 投放ID列表
     * @return 券规则列表
     */
    public List<GetRuleByPutIDsModel> getRuleByMallIdAndPutIds(long mallId, List<Long> putIdList) {
        try {
            GetRuleByPutIDsParam param = new GetRuleByPutIDsParam();
            param.setMallId(mallId);
            param.setPicmIdList(new ArrayList<>(putIdList));

            ResponseModel<List<GetRuleByPutIDsModel>> response = coupon2ApiClient.getRuleByPutIds(param);

            if (response.getCode() == APIClientCode.Success.getCode()
                    && response.getData() != null
                    && !response.getData().isEmpty()) {
                return response.getData();
            }
            return null;
        } catch (Exception e) {
            log.error("获取券规则失败, mallId={}, putIds={}", mallId, putIdList, e);
            return null;
        }
    }

    public List<GetCouponRuleListOut> getCouponRuleList(GetCouponRuleListParam param) {
        ResponseModel<GetCouponRuleListModel> response = coupon2ApiClient.getCouponRuleList(param);
        if (response.getCode() == APIClientCode.Success.getCode() && response.getData() != null && response.getData().getGetCouponRuleOutList() != null
                && !response.getData().getGetCouponRuleOutList().isEmpty()) {
            return response.getData().getGetCouponRuleOutList();
        }
        return null;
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

    public Map<String, PutInEntity> initPutInV2(PutInCouponsParam param) {
        ResponseModel<PutInCouponBatchModel> response = coupon2ApiClient.initPutInV2(param);
        if (response.getCode() == APIClientCode.Success.getCode() && response.getData() != null && response.getData().getItemResult() != null
                && !response.getData().getItemResult().isEmpty()) {
            return response.getData().getItemResult();
        }
        return null;
    }

    public List<GetJoinShopByRulesModel> getJoinShopByRules(GetJoinShopByRulesRequest request) {
        ResponseModel<List<GetJoinShopByRulesModel>> response = coupon2ApiClient.getJoinShopByRules(request);
        if (response.getCode() == APIClientCode.Success.getCode() && response.getData() != null && !response.getData().isEmpty()) {
            return response.getData();
        }
        return null;
    }
}