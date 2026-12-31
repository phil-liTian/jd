package com.jd.mallcoo.service.core.service.rule;

import com.jd.mallcoo.enums.basic.PlatformType;
import com.jd.mallcoo.pojo.entity.JoinMall;
import com.jd.mallcoo.pojo.entity.JoinShop;
import com.jd.mallcoo.pojo.rule.VerificationRule;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.rule.model.SaveVerificationRuleModel;
import com.jd.mallcoo.service.contract.dto.v1.rule.param.SaveVerificationRuleParam;
import com.jd.mallcoo.service.core.objmapping.CouponMapping;
import com.jd.mallcoo.service.core.repository.rule.CouponRuleRepository;
import com.jd.mallcoo.service.core.repository.rule.VerificationRuleRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;

/**
 * 核销规则service
 */
@Service
public class VerificationRuleService {


    /**
     * 核销规则仓储
     */
    @Autowired
    private VerificationRuleRepository verificationRuleRepo;

    /**
     * 券中心 券模板仓储
     */
    @Autowired
    private CouponRuleRepository couponRuleRepo;

    /**
     * 券模板service
     */
    @Autowired
    private CardVoucherRuleService cardVoucherRuleService;



    /**
     * 保存券模板中推送的核销商户信息
     * @param request
     * @return
     */
    public APIResponse<SaveVerificationRuleModel> saveVerificationRule(SaveVerificationRuleParam request) {
        APIResponse<SaveVerificationRuleModel> response = new APIResponse<>();

        // 基础参数校验
        if (request == null || request.getMallID() <= 0 || request.getPlatformID() <= 0 || request.getPlatformType() == PlatformType.None.getCode()
                || request.getJoinMallList() == null || request.getJoinMallList().isEmpty()) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        VerificationRule vr = CouponMapping.INSTANCE.toVerificationRule(request);

        // 数据兼容操作（临时处理，等微信券按照最新调整后就不需要此逻辑了）
        vrCompatible(vr);

        // 保存券核销商户信息
        vr = verificationRuleRepo.saveRule(vr, request.getIsApplyToAll());

        response.setData(new SaveVerificationRuleModel(vr.getId()));
        return response;
    }

    /**
     * 数据兼容操作
     * @param vr
     */
    private void vrCompatible(VerificationRule vr) {
        if (vr.getMallID() == 0) {
            return;
        }

        // 适用商场处理
        if (vr.getJoinMallList() == null || vr.getJoinMallList().isEmpty()) {
            vr.setJoinMallList(new ArrayList<>());
            vr.getJoinMallList().add(new JoinMall(vr.getMallID(), "商场"));
        }

        // 核销商户处理
        if (vr.getJoinShopList() != null && !vr.getJoinShopList().isEmpty()) {
            for (JoinShop joinShop : vr.getJoinShopList()) {
                if (joinShop.getMallID() > 0) {
                    continue;
                }
                joinShop.setMallID(vr.getMallID());
            }
        }
    }
}
