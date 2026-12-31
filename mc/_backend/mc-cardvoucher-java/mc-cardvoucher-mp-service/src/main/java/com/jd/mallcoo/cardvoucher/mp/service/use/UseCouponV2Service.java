package com.jd.mallcoo.cardvoucher.mp.service.use;

import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.common.utils.TimeUtil;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.use.VerifiCouponModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.use.VerificationModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.verification.MallVerificationV2Request;
import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.UseCoupon_Input;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.UseCoupon_Out;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.UseCouponModel;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.UseCouponParam;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangePlatformV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleV2Repository;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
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
import java.util.stream.Collectors;

/**
 * 后台券核销（V2）
 */
@Service
public class UseCouponV2Service {

    private static final DateTimeFormatter DATE_TIME_FORMATTER = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");

    @Autowired
    private CouponClient couponClient;

    @Autowired
    private CardVoucherRuleV2Repository cvrV2Repository;

    public BizResult<VerificationModel> mallVerification(MallVerificationV2Request req) {
        if (req == null || req.getNodeId() == null || req.getNodeId() <= 0
                || req.getNodeType() == null
                || StringUtils.isBlank(req.getNodeName())
                || req.getVcodeList() == null || req.getVcodeList().isEmpty()) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }

        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (currentUser == null) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }
        List<Long> orgIdList = currentUser.getOrgIdList();
        if (orgIdList == null || !orgIdList.contains(req.getNodeId())) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), "核销主体不在当前账号可操作范围内");
        }

        List<String> vcodeList = normalizeVCodes(req.getVcodeList());
        if (vcodeList.isEmpty()) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }

        UseCouponParam param = new UseCouponParam();
        param.setNodeID(req.getNodeId());
        param.setChangeChannel(CouponChangeChannelV2.MP.getCode());
        param.setChangePlatform(CouponChangePlatformV2.Web.getCode());
        param.setIsAllSuccess(true);
        param.setOperatorID(currentUser.getId());
        param.setOperatorName(currentUser.getName());
        param.setUseInfoList(new ArrayList<>(vcodeList.size()));
        for (String vcode : vcodeList) {
            UseCoupon_Input input = new UseCoupon_Input();
            input.setVCode(vcode);
            param.getUseInfoList().add(input);
        }

        CouponResult<UseCouponModel> apiResult = couponClient.use(param);
        if (apiResult == null) {
            return BizResultUtil.fail("核销失败");
        }
        if (apiResult.getCode() != Code.Success.getCode()) {
            return BizResultUtil.fail(apiResult.getCode(), apiResult.getMessage());
        }
        if (apiResult.getData() == null || apiResult.getData().getUseInfoList() == null
                || apiResult.getData().getUseInfoList().isEmpty()) {
            return BizResultUtil.fail(Code.DataError.getCode(), Code.DataError.getDesc());
        }

        VerificationModel model = buildVerificationModel(apiResult.getData(), req.getNodeName());
        if (model == null) {
            return BizResultUtil.fail(Code.DataError.getCode(), Code.DataError.getDesc());
        }
        return BizResultUtil.success(model);
    }

    private static List<String> normalizeVCodes(List<String> vcodeList) {
        return vcodeList.stream()
                .filter(StringUtils::isNotBlank)
                .map(v -> v.trim().replace(" ", ""))
                .filter(StringUtils::isNotBlank)
                .distinct()
                .collect(Collectors.toList());
    }

    private VerificationModel buildVerificationModel(UseCouponModel useModel, String nodeName) {
        List<UseCoupon_Out> successItems = useModel.getUseInfoList().stream()
                .filter(item -> item.getCode() != null && item.getCode() == Code.Success.getCode())
                .collect(Collectors.toList());
        if (successItems.isEmpty()) {
            return null;
        }

        VerificationModel model = new VerificationModel();
        Long cvrId = successItems.get(0).getCvrID();
        if (cvrId != null && cvrId > 0) {
            CardVoucherRuleV2 rule = cvrV2Repository.getById(cvrId);
            if (rule != null) {
                model.setRuleNo(rule.getRuleNo());
                model.setName(rule.getName());
                CardVoucherType typeEnum = CommonEnum.getEnum(rule.getType(), CardVoucherType.class);
                model.setTypeDesc(typeEnum != null ? typeEnum.getDesc() : "");
                model.setDesc(CouponBusiness.generateCouponDesc(rule));
            }
        }
        if (StringUtils.isBlank(model.getName()) && successItems.get(0).getCvrNo() != null) {
            model.setRuleNo(successItems.get(0).getCvrNo());
        }

        model.setCouponList(new ArrayList<>(successItems.size()));
        for (UseCoupon_Out item : successItems) {
            VerifiCouponModel couponModel = new VerifiCouponModel();
            couponModel.setVCode(item.getVCode());
            couponModel.setOperatorBodyName(StringUtils.defaultIfBlank(item.getUseNodeName(), nodeName));
            couponModel.setOperatorName(item.getOperatorName());
            couponModel.setOperatorTimeDesc(item.getOperatorTime() != null
                    && item.getOperatorTime().isAfter(TimeUtil.getLocalDateTimeMin())
                    ? item.getOperatorTime().format(DATE_TIME_FORMATTER) : "");
            UseCouponState useState = CommonEnum.getEnum(item.getUseState(), UseCouponState.class);
            couponModel.setUseStateDesc(useState != null ? useState.getDesc() : "");
            model.getCouponList().add(couponModel);
        }
        return model;
    }
}
