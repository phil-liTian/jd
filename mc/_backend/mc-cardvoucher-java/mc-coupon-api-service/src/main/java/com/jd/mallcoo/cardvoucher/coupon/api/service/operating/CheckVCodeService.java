package com.jd.mallcoo.cardvoucher.coupon.api.service.operating;

import com.jd.mallcoo.cardvoucher.clientcode.enums.APIClientCode;
import com.jd.mallcoo.cardvoucher.contract.APIResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleOrgDTO;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.CheckVCodeModel;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.CheckVCodeParam;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.CouponInfoCheckVCode;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.record.CardVoucherInfoV2Repository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.couponcenter.CouponAffiliateV2Repository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.rule.CardVoucherRuleOrgRepository;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliateV2;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleOrg;
import com.jd.mallcoo.cardvoucher.enums.Basic.ReceiveState;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;

import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 验证券码 Service
 * 对应 C#: Mc.Coupon.API.Service.Operating.CheckVCodeService
 * <p>
 * V2 迁移：CardVoucherInfo→CardVoucherInfoV2、CouponAffiliate→CouponAffiliateV2、
 * VerificationRule/JoinShop/Shop 商户核销方校验整体移除，改用 CardVoucherRuleOrg 组织架构 + NodeIDList。
 */
@Slf4j
@Service
public class CheckVCodeService {

    @Autowired
    private CardVoucherInfoV2Repository cardVoucherInfoV2Repository;

    @Autowired
    private CouponAffiliateV2Repository couponAffiliateV2Repository;

    @Autowired
    private CardVoucherRuleOrgRepository cardVoucherRuleOrgRepository;

    /**
     * 校验VCode
     *
     * @param request           请求参数
     * @param checkVCodeMaxData 最大返回数据量
     * @return 校验结果
     */
    public APIResponse<CheckVCodeModel> checkVCode(CheckVCodeParam request, int checkVCodeMaxData) {
        // 核销方 NodeIDList（必传，不再回退 ShopID/MallID）
        List<Long> nodeIDList = resolveNodeIDList(request);

        // 基础参数校验
        if (request == null || request.getVCode() == null || request.getVCode().trim().isEmpty()
                || nodeIDList.isEmpty()) {
            return APIResponse.fail(APIClientCode.ParamError.getCode(), APIClientCode.ParamError.getDesc());
        }

        // 根据传入券码获取对应数据（V2 只按 VCode 查，权限靠 NodeIDList+CardVoucherRuleOrg 校验）
        CardVoucherInfoV2 cvi = cardVoucherInfoV2Repository.getForCheckVCode(request.getVCode().trim().replace(" ", ""));
        if (cvi == null) {
            return APIResponse.fail(APIClientCode.MallAndCouponNotMatched.getCode(), APIClientCode.MallAndCouponNotMatched.getDesc());
        }

        // 获取对应券附属模板信息
        CouponAffiliateV2 affiliateTop = couponAffiliateV2Repository.getTopForCheckVCode(cvi.getId());
        if (affiliateTop == null) {
            return APIResponse.fail(APIClientCode.DataError.getCode(), APIClientCode.DataError.getDesc());
        }

        // 核销方组织架构校验 + NodeList 交集：NodeIDList 与该券当前核销版本的可核销方求交集
        List<CardVoucherRuleOrg> verifyNodes = cardVoucherRuleOrgRepository
                .getVerifyNodesByNodeIDs(nodeIDList, cvi.getVerifiRuleVersionID());
        if (verifyNodes.isEmpty()) {
            return APIResponse.fail(APIClientCode.UseShopError.getCode(), APIClientCode.UseShopError.getDesc());
        }

        // 验证当前券是否可使用
        APIResponse<Void> checkCouponResponse = checkCoupon(cvi);
        if (checkCouponResponse.getCode() != APIClientCode.Success.getCode()) {
            return APIResponse.fail(checkCouponResponse.getMessage());
        }

        APIResponse<Void> checkRuleResponse = checkRule(request, affiliateTop);
        if (checkRuleResponse.getCode() != APIClientCode.Success.getCode()) {
            return APIResponse.fail(checkRuleResponse.getMessage());
        }

        // 按照条件查询出来所有可以使用的优惠券（上限 checkVCodeMaxData，且已按入参券的 VrID 过滤）
        List<CardVoucherInfoV2> couponList = getCouponListForCheckVCode(request, checkVCodeMaxData, cvi);

        // 获取其对应的券附属模板信息
        List<Long> couponIDs = couponList.stream().map(CardVoucherInfoV2::getId).collect(Collectors.toList());
        List<CouponAffiliateV2> affiliateList = couponAffiliateV2Repository.getListForCheckVCode(couponIDs);

        // 对所有查询出来的券进行模型整理，返回
        CheckVCodeModel result = getCheckVCodeModel(affiliateTop, verifyNodes);
        result.setRuleNo(cvi.getRuleNo());
        result.setCouponInfos(new ArrayList<>());

        for (CardVoucherInfoV2 coupon : couponList) {
            // 验证当前券是否可使用
            APIResponse<Void> checkCouponResp = checkCoupon(coupon);
            if (checkCouponResp.getCode() != APIClientCode.Success.getCode()) {
                continue;
            }

            CouponAffiliateV2 affiliate = affiliateList.stream()
                    .filter(x -> x.getCouponID() == coupon.getId())
                    .findFirst()
                    .orElse(null);
            if (affiliate == null) {
                continue;
            }

            APIResponse<Void> checkRuleResp = checkRule(request, affiliate);
            if (checkRuleResp.getCode() != APIClientCode.Success.getCode()) {
                continue;
            }

            // 拼接券信息Model
            CouponInfoCheckVCode couponInfo = getCouponInfoCheckModel(coupon, affiliate);
            result.getCouponInfos().add(couponInfo);
        }

        return APIResponse.success(result);
    }

    /**
     * 解析核销方 NodeIDList：仅取入参 NodeIDList，过滤掉 ≤0 的值（不再回退 ShopID/MallID）
     */
    private List<Long> resolveNodeIDList(CheckVCodeParam request) {
        if (request == null || request.getNodeIDList() == null || request.getNodeIDList().isEmpty()) {
            return new ArrayList<>();
        }
        return request.getNodeIDList().stream()
                .filter(x -> x != null && x > 0)
                .distinct()
                .collect(Collectors.toList());
    }

    /**
     * 获取checkvcode的外层Model
     */
    private CheckVCodeModel getCheckVCodeModel(CouponAffiliateV2 affiliateTop, List<CardVoucherRuleOrg> verifyNodes) {
        CheckVCodeModel model = new CheckVCodeModel();
        model.setName(affiliateTop.getName());
        model.setCardVoucherRuleID(affiliateTop.getPlatformRuleID());
        model.setRuleNo(affiliateTop.getPlatformRuleNo());
        model.setThirdVCode(affiliateTop.getIsThirdVCode());
        model.setTprName(affiliateTop.getTprName());
        model.setSubtitle(affiliateTop.getSubtitle());
        model.setDesc(CouponBusiness.generateCouponDesc(
                CommonEnum.getEnum(affiliateTop.getType(), CardVoucherType.class),
                affiliateTop.getDiscountAmount(),
                affiliateTop.getInsteadMoney(),
                affiliateTop.getInsteadTime(),
                affiliateTop.getDeductible(),
                affiliateTop.getReduceMoney(),
                affiliateTop.getExchangeInfo(),
                affiliateTop.getYouHuiInfo(),
                ""
//                affiliateTop.getDesc()
        ));
        model.setUsePartTime(CouponBusiness.getPartTime(
                affiliateTop.getPartTimeList(),
                affiliateTop.getDptList()
        ));
        model.setConsumerHotline(affiliateTop.getConsumerHotline());
        model.setUseDesc(affiliateTop.getUseDesc());
        // 可核销方节点集合（券可核销方 ∩ 入参 NodeIDList）
        model.setUseNodeList(verifyNodes.stream().map(this::toNodeDTO).collect(Collectors.toList()));
        return model;
    }

    /**
     * CardVoucherRuleOrg → CardVoucherRuleOrgDTO
     */
    private CardVoucherRuleOrgDTO toNodeDTO(CardVoucherRuleOrg org) {
        CardVoucherRuleOrgDTO dto = new CardVoucherRuleOrgDTO();
        dto.setNodeId(org.getNodeId());
        dto.setNodeName(org.getNodeName());
        dto.setNodeType(org.getNodeType());
        dto.setParentId(org.getParentId());
        return dto;
    }

    /**
     * 获取可使用的券信息Model
     */
    private CouponInfoCheckVCode getCouponInfoCheckModel(CardVoucherInfoV2 coupon, CouponAffiliateV2 affiliate) {
        CouponInfoCheckVCode couponInfo = new CouponInfoCheckVCode();
        couponInfo.setType(affiliate.getType());
        couponInfo.setOperatorTime(coupon.getOperatorTime());
        couponInfo.setId(coupon.getId());
        couponInfo.setOverdueTime(coupon.getOverdueTime());
        couponInfo.setVCode(coupon.getVCode());
        couponInfo.setNickName(coupon.getNickName());
        couponInfo.setOperatorName(coupon.getOperatorName());
        couponInfo.setState(coupon.getState());
        couponInfo.setUseState(coupon.getUseState());
        couponInfo.setReceiveState(coupon.getReceiveState());
        couponInfo.setEnableTime(coupon.getEnableTime());
        couponInfo.setMobile(coupon.getMobile());
        couponInfo.setUserID(coupon.getUserID());

        // 券发放方节点（取自券自身 SendNode*）
        couponInfo.setSendNodeType(coupon.getSendNodeType());
        couponInfo.setSendNodeId(coupon.getSendNodeId());
        couponInfo.setSendNodeName(coupon.getSendNodeName());

        // 增加优惠减免信息
        couponInfo.setReduceMoney(affiliate.getReduceMoney());
        couponInfo.setDeductible(affiliate.getDeductible());
        couponInfo.setDiscountAmount(affiliate.getDiscountAmount());
        couponInfo.setInsteadMoney(affiliate.getInsteadMoney());
        couponInfo.setInsteadTime(affiliate.getInsteadTime());
        couponInfo.setSubsidy(affiliate.getSubsidy());

        return couponInfo;
    }

    /**
     * 获取相关的可用券列表
     */
    private List<CardVoucherInfoV2> getCouponListForCheckVCode(CheckVCodeParam request, int checkVCodeMaxData, CardVoucherInfoV2 cvi) {
        // 无用户券（UserID<=0）不做“同用户批量核销”分组，仅返回被扫描的这张券自身
        // （否则会把同模板下互不相关的无用户券误聚为一批）
        if (cvi.getUserID() <= 0) {
            List<CardVoucherInfoV2> single = new ArrayList<>();
            single.add(cvi);
            return single;
        }

        // 取前 checkVCodeMaxData 条（增加 VrID 过滤，保证与入参券共享同一批可核销方）
        List<CardVoucherInfoV2> couponList = cardVoucherInfoV2Repository.getListForCheckVCode(
                cvi.getUserID(), cvi.getCardVoucherRuleID(), cvi.getVerifiRuleVersionID(),
                CouponBusiness.PLATFORMTYPE_VALUE, checkVCodeMaxData);

        CardVoucherInfoV2 queryCoupon = couponList.stream()
                .filter(l -> l.getVCode().equals(request.getVCode()))
                .findFirst()
                .orElse(null);

        if (queryCoupon == null) {
            queryCoupon = cvi;
        }

        final CardVoucherInfoV2 finalQueryCoupon = queryCoupon;
        couponList.removeIf(l -> l.getVCode().equals(request.getVCode()));
        couponList.add(0, finalQueryCoupon);

        return couponList;
    }

    /**
     * 检查券信息是否可用
     */
    private APIResponse<Void> checkCoupon(CardVoucherInfoV2 cvi) {
        if (cvi.getReceiveState() != ReceiveState.Receive.getCode()) {
            return APIResponse.fail(APIClientCode.NotReceive.getCode(), APIClientCode.NotReceive.getDesc());
        }

        if (cvi.getUseState() == UseCouponState.Used.getCode()) {
            return APIResponse.fail(APIClientCode.Used.getCode(), APIClientCode.Used.getDesc());
        }

        if (cvi.getUseState() == UseCouponState.Expire.getCode()) {
            return APIResponse.fail(APIClientCode.Expire.getCode(), APIClientCode.Expire.getDesc());
        }

        if (cvi.getUseState() == UseCouponState.GroupbuyCancel.getCode()) {
            return APIResponse.fail(APIClientCode.CouponDelete.getCode(), APIClientCode.CouponDelete.getDesc());
        }

        if (cvi.getState() == State.Deleted.getCode()) {
            return APIResponse.fail(APIClientCode.CouponDelete.getCode(), APIClientCode.CouponDelete.getDesc());
        }

        if (cvi.getState() == State.Freezed.getCode()) {
            return APIResponse.fail(APIClientCode.CouponFreezed.getCode(), APIClientCode.CouponFreezed.getDesc());
        }

        // 判断当前券是否已经启动或者已经结束
        if (cvi.getEnableTime().isAfter(java.time.LocalDateTime.now()) ||
                cvi.getOverdueTime().isBefore(java.time.LocalDateTime.now())) {
            return APIResponse.fail(APIClientCode.NotWithinTheTimeOfUse.getCode(), APIClientCode.NotWithinTheTimeOfUse.getDesc());
        }

        return APIResponse.success();
    }

    /**
     * 检查券对应的附属模板信息是否可用
     * <p>
     * V2 移除 Verification/JoinShop 商户核销方校验（核销方一致性由 VrID 查询条件保证），
     * 仅保留使用时段、核销渠道、每日时段限制校验。
     */
    private APIResponse<Void> checkRule(CheckVCodeParam request, CouponAffiliateV2 affiliate) {
        if (affiliate == null) {
            return APIResponse.fail(APIClientCode.DataError.getCode(), APIClientCode.DataError.getDesc());
        }

        if (affiliate.getPartTimeList() != null && !affiliate.getPartTimeList().isEmpty()
                && !affiliate.getPartTimeList().contains(CouponBusiness.getDayOfWeek())) {
            return APIResponse.fail(APIClientCode.NotWithinTheTimeOfUse.getCode(), APIClientCode.NotWithinTheTimeOfUse.getDesc());
        }

        // 核销渠道限制：useChannelList 非空且不含 changeChannel → 拒绝
        if (request.getChangeChannel() != null
                && affiliate.getUseChannelList() != null && !affiliate.getUseChannelList().isEmpty()
                && !affiliate.getUseChannelList().contains(request.getChangeChannel())) {
            return APIResponse.fail(APIClientCode.UseChangeChannelError.getCode(), APIClientCode.UseChangeChannelError.getDesc());
        }

        if (affiliate.getDptList() != null && !affiliate.getDptList().isEmpty()) {
            StringBuilder msg = new StringBuilder();
            if (CouponBusiness.verifyPartTime(affiliate.getDptList(), msg)) {
                return APIResponse.fail(APIClientCode.NotWithinTheTimeOfUse.getCode(),
                        APIClientCode.NotWithinTheTimeOfUse.getDesc() + "，此券只能在" + msg + "时间范围内核销");
            }
        }

        return APIResponse.success();
    }

}
