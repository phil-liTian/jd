package com.jd.mallcoo.cardvoucher.mp.service.use;

import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.verification.CheckVCodeV2Request;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.verification.CheckVCodeV2Response;
import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.CouponInfoCheckVCode;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.CheckVCodeModel;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.CheckVCodeParam;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.Objects;
import java.util.stream.Collectors;

/**
 * 后台核销前校验（V2）
 * <p>
 * 调用 coupon-api CheckVCode，再按 UE 组装后台展示字段。
 */
@Service
public class CheckVCodeV2Service {

    private static final String USE_SOURCE_NAME = "后台核销";
    private static final String DASH = "-";

    @Autowired
    private CouponClient couponClient;

    public BizResult<CheckVCodeV2Response> checkVCode(CheckVCodeV2Request req) {
        if (req == null || StringUtils.isBlank(req.getVCode())) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }

        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        List<Long> orgIdList = currentUser != null ? currentUser.getOrgIdList() : null;
        if (orgIdList == null || orgIdList.isEmpty()) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }

        String vCode = req.getVCode().trim().replace(" ", "");

        CheckVCodeParam param = new CheckVCodeParam();
        param.setVCode(vCode);
        param.setNodeIDList(orgIdList.stream()
                .filter(Objects::nonNull)
                .filter(id -> id > 0)
                .distinct()
                .collect(Collectors.toList()));
        if (param.getNodeIDList().isEmpty()) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }

        CouponResult<CheckVCodeModel> apiResult = couponClient.checkVCode(param);
        if (apiResult == null) {
            return BizResultUtil.fail("校验失败");
        }
        if (apiResult.getCode() != Code.Success.getCode()) {
            return BizResultUtil.fail(apiResult.getCode(), apiResult.getMessage());
        }
        if (apiResult.getData() == null
                || apiResult.getData().getCouponInfos() == null
                || apiResult.getData().getCouponInfos().isEmpty()) {
            return BizResultUtil.fail(Code.DataError.getCode(), Code.DataError.getDesc());
        }

        CheckVCodeModel apiData = apiResult.getData();
        CouponInfoCheckVCode matched = findMatchedCoupon(apiData.getCouponInfos(), vCode);
        if (matched == null) {
            matched = apiData.getCouponInfos().get(0);
        }

        String operatorAccount = currentUser.getName() != null ? currentUser.getName() : DASH;
        CheckVCodeV2Response response = assembleResponse(apiData, matched, operatorAccount);
        return BizResultUtil.success(response);
    }

    static CouponInfoCheckVCode findMatchedCoupon(List<CouponInfoCheckVCode> couponInfos, String vCode) {
        if (couponInfos == null || vCode == null) {
            return null;
        }
        return couponInfos.stream()
                .filter(c -> vCode.equals(c.getVCode()))
                .findFirst()
                .orElse(null);
    }

    /**
     * 将 coupon-api 结果补全为 UE 出参（供单测直接调用）
     */
    static CheckVCodeV2Response assembleResponse(CheckVCodeModel api,
                                                 CouponInfoCheckVCode matched,
                                                 String operatorAccount) {
        CheckVCodeV2Response resp = new CheckVCodeV2Response();

        resp.setRuleNo(StringUtils.defaultIfBlank(api.getRuleNo(), DASH));
        resp.setIsThirdVCode(api.isThirdVCode());
        resp.setCodeSource(api.isThirdVCode() ? "三方券" : "内部券");
        resp.setCreateNodeName(StringUtils.defaultIfBlank(matched.getSendNodeName(), DASH));
        resp.setTprName(StringUtils.defaultIfBlank(api.getTprName(), DASH));

        resp.setName(api.getName());
        resp.setDesc(api.getDesc());
        resp.setUsePartTime(api.getUsePartTime());
        resp.setNodeList(api.getUseNodeList() != null ? api.getUseNodeList() : new ArrayList<>());

        resp.setVCode(matched.getVCode());
        resp.setType(matched.getType());
        CardVoucherType typeEnum = CommonEnum.getEnum(matched.getType(), CardVoucherType.class);
        resp.setTypeName(typeEnum != null ? typeEnum.getDesc() : DASH);
        resp.setState(matched.getState());
        resp.setEnableTime(matched.getEnableTime());
        resp.setOverdueTime(matched.getOverdueTime());
        resp.setNickName(matched.getNickName());
        resp.setMobile(matched.getMobile());
        resp.setUserID(matched.getUserID());
        resp.setUseState(matched.getUseState());

        List<CouponInfoCheckVCode> infos = api.getCouponInfos() != null ? api.getCouponInfos() : List.of();
        resp.setAvailableCount(infos.size());
        resp.setRelatedVCodes(infos.stream()
                .map(CouponInfoCheckVCode::getVCode)
                .filter(Objects::nonNull)
                .collect(Collectors.toList()));

        resp.setUseSourceName(USE_SOURCE_NAME);
        resp.setOperatorAccount(StringUtils.defaultIfBlank(operatorAccount, DASH));
        return resp;
    }
}
