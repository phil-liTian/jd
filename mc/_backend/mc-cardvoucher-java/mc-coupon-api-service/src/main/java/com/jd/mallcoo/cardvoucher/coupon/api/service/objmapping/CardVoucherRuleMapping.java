package com.jd.mallcoo.cardvoucher.coupon.api.service.objmapping;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleOrgDTO;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.GetRules_Out;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model.GetRuleListByIDsModel;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliate;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliateV2;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleOrg;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface CardVoucherRuleMapping {

    CardVoucherRuleMapping INSTANCE = getMapper(CardVoucherRuleMapping.class);

    /**
     * CardVoucherRuleV2 → GetRuleListByIDsModel
     * <p>
     * 废弃字段处理：
     * - isAllApplyBusiness：V2 中无对应字段，service 中硬编码 false
     * - applyChannelList：映射自 V2 的 useChannelList（可核销业务渠道，语义最接近）
     * - sendNodeList / useNodeList：不在 entity 中，service 从 CardVoucherRuleOrg 装配
     * - 其余废弃字段（color/coverImage/isShareLQLink/verification 等）在 V2 中无同名字段，自动留 null
     */
    @Mapping(target = "isAllApplyBusiness", ignore = true)
    @Mapping(target = "applyChannelList", source = "useChannelList")
    @Mapping(target = "sendNodeList", ignore = true)
    @Mapping(target = "useNodeList", ignore = true)
    @Mapping(target = "ruleID", ignore = true)
    @Mapping(target = "validityDateDesc", ignore = true)
    GetRuleListByIDsModel toGetRuleListByIDsModel(CardVoucherRuleV2 rule);

    /**
     * CardVoucherRuleV2 → GetRules_Out
     * <p>
     * 废弃字段处理：
     * - verification/levelType/createLevelType：V2 中无对应字段，自动留 null
     * - isPwdForVerify：V2 中无对应字段，留 null
     * - sendNodeList/useNodeList：不在 entity 中，service 从 CardVoucherRuleOrg 装配
     * - yxq/desc/typeName：service 中计算赋值
     * - platformName：service 中赋值
     */
    @Mapping(target = "yxq", ignore = true)
    @Mapping(target = "desc", ignore = true)
    @Mapping(target = "typeName", ignore = true)
    @Mapping(target = "platformName", ignore = true)
    @Mapping(target = "verification", ignore = true)
    @Mapping(target = "isPwdForVerify", ignore = true)
    @Mapping(target = "levelType", ignore = true)
    @Mapping(target = "createLevelType", ignore = true)
    @Mapping(target = "sendNodeList", ignore = true)
    @Mapping(target = "useNodeList", ignore = true)
    GetRules_Out toGetRulesOut(CardVoucherRuleV2 rule);

    GetRules_Out toGetRulesOut(CardVoucherRule rule);

    CouponAffiliate toCouponAffiliate(CardVoucherRule rule);

    /**
     * CardVoucherRuleV2 → CouponAffiliateV2
     * <p>
     * 同名字段自动映射（name/type/subtitle/singleCosts/reduceMoney/deductible/discountAmount/desc/
     * consumerHotline/partTimeList/useDesc/insteadMoney/insteadTime/exchangeInfo/youHuiInfo/subsidy/
     * showType/dptList/isAllSendChannel/sendChannelList/useChannelList/donationCount/isUseDist/distKM/
     * jumpButton/expireMsgTime/tprNo/tprName/tprCustomParam/createTime/updateID/updateName/updateTime/
     * isThirdVCode）
     * <p>
     * 以下字段由调用方在 service 中显式赋值：
     * - id：自增主键，DB 生成
     * - couponID/platformCouponID/platformRuleID/platformRuleNo：券ID与模板关联，service 赋值
     * - couponCenterRuleID/couponCenterRuleNo：券中心模板关联，service 赋值
     * - platformType：券平台类别，service 赋值
     * - state：状态，构造函数默认 Normal
     */
    @Mapping(target = "id", ignore = true)
    @Mapping(target = "couponID", ignore = true)
    @Mapping(target = "platformCouponID", ignore = true)
    @Mapping(target = "platformRuleID", ignore = true)
    @Mapping(target = "platformRuleNo", ignore = true)
    @Mapping(target = "couponCenterRuleID", ignore = true)
    @Mapping(target = "couponCenterRuleNo", ignore = true)
    @Mapping(target = "platformType", ignore = true)
    @Mapping(target = "state", ignore = true)
    @Mapping(target = "isPwdForVerify", ignore = true)
    CouponAffiliateV2 toCouponAffiliateV2(CardVoucherRuleV2 rule);

    List<CardVoucherRuleOrgDTO> mapNodeDtos(List<CardVoucherRuleOrg> selectedNodes);
}
