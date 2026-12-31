package com.jd.mallcoo.cardvoucher.coupon.api.service.operating;

import com.jd.mallcoo.cardvoucher.clientcode.enums.APIClientCode;
import com.jd.mallcoo.cardvoucher.contract.APIResponse;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.record.CardVoucherInfoV2Repository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.rule.CardVoucherRuleOrgRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.service.objmapping.BindUserByVCodeMapping;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.BindUserByVCodeModel;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.BindUserByVCodeParam;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleOrg;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.Collections;
import java.util.List;

/**
 * 导出券码绑定用户服务
 */
@Service
public class BindUserByVCodeService {

    @Autowired
    private CardVoucherInfoV2Repository cardVoucherInfoV2Repository;

    @Autowired
    private CardVoucherRuleOrgRepository cardVoucherRuleOrgRepository;

    /**
     * 导出券码绑定用户
     * <p>
     * 按券码查 CardVoucherInfoV2，校验券可用（未使用、未过期、未绑定用户），
     * 通过后原子将用户ID绑定到券上，返回券ID与发券方节点ID。
     *
     * @param param 券码 + 用户ID
     * @return 绑定结果（券ID / 发券方NodeID）
     */
    public APIResponse<BindUserByVCodeModel> bindUserByVCode(BindUserByVCodeParam param) {
        APIResponse<BindUserByVCodeModel> response = new APIResponse<>();

        if (param == null || param.getUserID() == null || param.getUserID() <= 0
                || param.getNodeID() == null || param.getNodeID() <= 0
                || param.getVCode() == null || param.getVCode().trim().isEmpty()) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        long couponID = cardVoucherInfoV2Repository.getIDByVCode(param.getVCode());
        if (couponID <= 0) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage("券码不存在");
            return response;
        }

        CardVoucherInfoV2 coupon = cardVoucherInfoV2Repository.getByUserAndIdOrVCode(0, couponID, null);
        if (coupon == null) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage("券码不存在");
            return response;
        }

        // 券使用状态必须是未使用（getByUserAndIdOrVCode 已做惰性过期处理）
        if (coupon.getUseState() != UseCouponState.Normal.getCode()) {
            if (coupon.getUseState() == UseCouponState.Used.getCode()) {
                response.setCode(APIClientCode.Used.getCode());
                response.setMessage("券已被使用，无法绑定用户");
            } else if (coupon.getUseState() == UseCouponState.Expire.getCode()) {
                response.setCode(APIClientCode.Expire.getCode());
                response.setMessage("券已过期，无法绑定用户");
            } else {
                response.setCode(APIClientCode.UseStateException.getCode());
                response.setMessage("券使用状态异常，无法绑定用户");
            }
            return response;
        }

        // 券到期时间必须在当前时间之后
        if (coupon.getOverdueTime() == null || !coupon.getOverdueTime().isAfter(LocalDateTime.now())) {
            response.setCode(APIClientCode.Expire.getCode());
            response.setMessage("券已过期，无法绑定用户");
            return response;
        }

        // 券上还没有绑定用户
        if (coupon.getUserID() > 0) {
            response.setCode(APIClientCode.DataError.getCode());
            response.setMessage("券已绑定用户，无法重复绑定");
            return response;
        }

        // 校验 NodeID 是否为券模板的可发放方（CardVoucherRuleOrg，OrgType=Send，CCRuleID=券模板ID）
        List<CardVoucherRuleOrg> sendNodes = cardVoucherRuleOrgRepository.getSendNodes(
                Collections.singletonList(coupon.getCardVoucherRuleID()));
        boolean nodeMatched = sendNodes.stream()
                .anyMatch(o -> o.getNodeId() != null && o.getNodeId().equals(param.getNodeID()));
        if (!nodeMatched) {
            response.setCode(APIClientCode.DataError.getCode());
            response.setMessage("组织节点不是该券的可发放方，无法绑定用户");
            return response;
        }

        // 原子绑定（CAS 兜底并发）
        CardVoucherInfoV2 updated = cardVoucherInfoV2Repository.bindUser(couponID, param.getUserID());
        if (updated == null) {
            response.setCode(APIClientCode.Failure.getCode());
            response.setMessage("绑定失败，券状态已变更");
            return response;
        }

        BindUserByVCodeModel model = BindUserByVCodeMapping.INSTANCE.toModel(updated);
        response.setData(model);
        return response;
    }
}
