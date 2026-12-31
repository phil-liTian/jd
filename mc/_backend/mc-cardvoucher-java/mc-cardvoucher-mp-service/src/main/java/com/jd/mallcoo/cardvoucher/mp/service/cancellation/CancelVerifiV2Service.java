package com.jd.mallcoo.cardvoucher.mp.service.cancellation;

import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.common.utils.TimeUtil;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cancellation.CheckCouponV2Request;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cancellation.CheckCouponV2Response;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cancellation.ResetCouponV2Request;
import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.CouponInfoCancelVerifi;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.CouponInfoCancelVerifiCheck;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.CancelVerifiCheckModel;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.CancelVerifiModel;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.CancelVerifiParam;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.CouponInfo_CancelVerifiParam;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangePlatformV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.OrgNodeType;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.mp.repository.info.CardVoucherInfoV2Repository;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 后台撤销核销（V2）
 * <p>
 * 调用 coupon-api CancelVerifiCheck / CancelVerifi；撤销方使用券上 UseNodeID，不再传商场/商户 ID。
 */
@Service
public class CancelVerifiV2Service {

    private static final String DASH = "-";
    private static final DateTimeFormatter DATE_TIME_FORMATTER = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    private static final Map<Integer, String> CHANNEL_DESC_MAP = Arrays.stream(CouponChangeChannelV2.values())
            .collect(Collectors.toMap(CouponChangeChannelV2::getCode, CouponChangeChannelV2::getDesc));

    @Autowired
    private CouponClient couponClient;

    @Autowired
    private CardVoucherInfoV2Repository infoV2Repository;

    public BizResult<CheckCouponV2Response> checkCoupon(CheckCouponV2Request req) {
        if (req == null || StringUtils.isBlank(req.getVCode())) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }

        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        List<Long> orgIdList = currentUser != null ? currentUser.getOrgIdList() : null;
        if (orgIdList == null || orgIdList.isEmpty()) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }

        String vCode = normalizeVCode(req.getVCode());
        CardVoucherInfoV2 coupon = infoV2Repository.getByVCode(vCode);
        if (coupon == null) {
            return BizResultUtil.fail(Code.DataError.getCode(), "未找到对应券码，请确认后重试");
        }

        long useNodeId = coupon.getUseNodeId();
        if (useNodeId <= 0 || !orgIdList.contains(useNodeId)) {
            return BizResultUtil.fail(Code.VerificationShopError.getCode(), "当前账号无权对该券执行撤销核销");
        }

        CancelVerifiParam param = buildCancelVerifiParam(currentUser, vCode, useNodeId, null, null, null);
        CouponResult<CancelVerifiCheckModel> apiResult = couponClient.cancelVerifiCheck(param);
        if (apiResult == null) {
            return BizResultUtil.fail("校验失败");
        }
        if (apiResult.getCode() != Code.Success.getCode()) {
            return BizResultUtil.fail(apiResult.getCode(), apiResult.getMessage());
        }
        if (apiResult.getData() == null
                || apiResult.getData().getCouponInfoList() == null
                || apiResult.getData().getCouponInfoList().isEmpty()) {
            return BizResultUtil.fail(Code.DataError.getCode(), Code.DataError.getDesc());
        }

        CouponInfoCancelVerifiCheck checkItem = apiResult.getData().getCouponInfoList().stream()
                .filter(item -> vCode.equals(item.getVCode()))
                .findFirst()
                .orElse(apiResult.getData().getCouponInfoList().get(0));
        if (checkItem.getCode() == null || checkItem.getCode() != Code.Success.getCode()) {
            return BizResultUtil.fail(checkItem.getCode() != null ? checkItem.getCode() : Code.Failure.getCode(),
                    StringUtils.defaultIfBlank(checkItem.getMsg(), "校验失败"));
        }

        return BizResultUtil.success(assembleCheckResponse(coupon, checkItem));
    }

    public BizResult<?> resetCoupon(ResetCouponV2Request req) {
        if (req == null || StringUtils.isBlank(req.getVCode())
                || req.getUserID() == null || req.getUserID() <= 0
                || req.getCancelTypeList() == null || req.getCancelTypeList().isEmpty()) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }

        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        List<Long> orgIdList = currentUser != null ? currentUser.getOrgIdList() : null;
        if (orgIdList == null || orgIdList.isEmpty()) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }

        String vCode = normalizeVCode(req.getVCode());
        CardVoucherInfoV2 coupon = infoV2Repository.getByVCode(vCode);
        if (coupon == null) {
            return BizResultUtil.fail(Code.DataError.getCode(), "未找到对应券码，请确认后重试");
        }

        long useNodeId = coupon.getUseNodeId();
        if (useNodeId <= 0 || !orgIdList.contains(useNodeId)) {
            return BizResultUtil.fail(Code.VerificationShopError.getCode(), "当前账号无权对该券执行撤销核销");
        }

        CancelVerifiParam param = buildCancelVerifiParam(
                currentUser, vCode, useNodeId, req.getUserID(), req.getCancelTypeList(), req.getCancelDesc());
        CouponResult<CancelVerifiModel> apiResult = couponClient.cancelVerifi(param);
        if (apiResult == null) {
            return BizResultUtil.fail("撤销核销失败");
        }
        if (apiResult.getCode() != Code.Success.getCode()) {
            return BizResultUtil.fail(apiResult.getCode(), apiResult.getMessage());
        }
        if (apiResult.getData() == null
                || apiResult.getData().getCouponInfoList() == null
                || apiResult.getData().getCouponInfoList().isEmpty()) {
            return BizResultUtil.fail(Code.Failure.getCode(), "撤销核销失败");
        }

        CouponInfoCancelVerifi cancelItem = apiResult.getData().getCouponInfoList().stream()
                .filter(item -> vCode.equals(item.getVCode()))
                .findFirst()
                .orElse(apiResult.getData().getCouponInfoList().get(0));
        if (cancelItem.getCode() == null || cancelItem.getCode() != Code.Success.getCode()) {
            return BizResultUtil.fail(cancelItem.getCode() != null ? cancelItem.getCode() : Code.Failure.getCode(),
                    StringUtils.defaultIfBlank(cancelItem.getMsg(), "撤销核销失败"));
        }
        return BizResultUtil.success();
    }

    static CheckCouponV2Response assembleCheckResponse(CardVoucherInfoV2 coupon, CouponInfoCancelVerifiCheck checkItem) {
        CheckCouponV2Response resp = new CheckCouponV2Response();
        resp.setName(StringUtils.defaultIfBlank(checkItem.getName(), coupon.getName()));
        resp.setVCode(StringUtils.defaultIfBlank(checkItem.getVCode(), coupon.getVCode()));
        resp.setUserID(checkItem.getUserID() != null && checkItem.getUserID() > 0
                ? checkItem.getUserID() : coupon.getUserID());
        resp.setCviiD(checkItem.getCviiD() != null && checkItem.getCviiD() > 0
                ? checkItem.getCviiD() : coupon.getId());
        resp.setNodeId(coupon.getUseNodeId() > 0 ? coupon.getUseNodeId() : checkItem.getNodeID());

        int useNodeType = checkItem.getUseNodeType() > 0 ? checkItem.getUseNodeType() : coupon.getUseNodeType();
        resp.setUseNodeType(useNodeType);
        OrgNodeType nodeType = CommonEnum.getEnum(useNodeType, OrgNodeType.class);
        resp.setUseNodeTypeName(nodeType != null ? nodeType.getDesc() : DASH);
        resp.setUseNodeName(StringUtils.defaultIfBlank(
                StringUtils.defaultIfBlank(checkItem.getUseNodeName(), coupon.getUseNodeName()), DASH));

        int verificationSource = checkItem.getVerificationSource() > 0
                ? checkItem.getVerificationSource() : coupon.getVerificationSource();
        String useSourceName = CHANNEL_DESC_MAP.get(verificationSource);
        resp.setUseSourceName(StringUtils.defaultIfBlank(useSourceName, DASH));

        if (coupon.getOperatorTime() != null
                && coupon.getOperatorTime().isAfter(TimeUtil.getLocalDateTimeMin())) {
            resp.setOperatorTimeDesc(coupon.getOperatorTime().format(DATE_TIME_FORMATTER));
        } else if (checkItem.getOperatorTime() != null
                && checkItem.getOperatorTime().isAfter(TimeUtil.getLocalDateTimeMin())) {
            resp.setOperatorTimeDesc(checkItem.getOperatorTime().format(DATE_TIME_FORMATTER));
        } else {
            resp.setOperatorTimeDesc(DASH);
        }

        resp.setNickName(StringUtils.defaultIfBlank(
                StringUtils.defaultIfBlank(checkItem.getNickName(), coupon.getNickName()), DASH));
        resp.setMobile(StringUtils.defaultIfBlank(
                checkItem.getMobile() != null ? checkItem.getMobile() : coupon.getMobile(), DASH));
        return resp;
    }

    private static String normalizeVCode(String vCode) {
        return vCode.trim().replace(" ", "");
    }

    private static CancelVerifiParam buildCancelVerifiParam(CMSUserDTO currentUser,
                                                            String vCode,
                                                            long nodeId,
                                                            Long userId,
                                                            List<Integer> cancelTypeList,
                                                            String cancelDesc) {
        CancelVerifiParam param = new CancelVerifiParam();
        param.setChangeChannel(CouponChangeChannelV2.MP.getCode());
        param.setChangePeople(currentUser != null ? currentUser.getName() : "");
        param.setChangePeopleID(currentUser != null ? currentUser.getId() : 0L);
        param.setChangePlatform(CouponChangePlatformV2.Web.getCode());
        param.setIsAllowCouponConfig(true);

        CouponInfo_CancelVerifiParam couponInfoParam = new CouponInfo_CancelVerifiParam();
        couponInfoParam.setNodeID(nodeId);
        couponInfoParam.setVCode(vCode);
        if (userId != null) {
            couponInfoParam.setUserID(userId);
        }
        if (cancelTypeList != null) {
            couponInfoParam.setCancelTypeList(cancelTypeList);
        }
        couponInfoParam.setCancelDesc(StringUtils.defaultString(cancelDesc));
        param.setCouponInfoList(List.of(couponInfoParam));
        return param;
    }
}
