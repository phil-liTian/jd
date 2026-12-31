package com.jd.mallcoo.coupon.api.hostweb.controller;

import com.jd.mallcoo.cardvoucher.contract.APIResponse;
import com.jd.mallcoo.cardvoucher.coupon.api.service.operating.DonationService;
import com.jd.mallcoo.cardvoucher.coupon.api.service.rule.CardVoucherRuleService;
import com.jd.mallcoo.cardvoucher.coupon.api.service.rule.ThirdPartyVCodeService;
import com.jd.mallcoo.cardvoucher.dto.v1.donation.model.GetDonationInfoByNoModel;
import com.jd.mallcoo.cardvoucher.dto.v1.donation.param.GetDonationInfoByNoRequest;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model.GetRuleListByIDsModel;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model.GetRulesModel;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param.GetRuleListByIDsParam;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param.GetRulesParam;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

@RestController
@RequestMapping("Coupon/Query/v1")
@Tag(name = "查询卡券相关功能接口 V1", description = "查询卡券相关功能接口 V1")
public class QueryController extends BaseController {

    private final CardVoucherRuleService cardVoucherRuleService;
    private final ThirdPartyVCodeService thirdPartyVCodeService;
    private final DonationService donationService;

    @Autowired
    public QueryController(CardVoucherRuleService cardVoucherRuleService,
                           ThirdPartyVCodeService thirdPartyVCodeService,
                           DonationService donationService) {
        this.cardVoucherRuleService = cardVoucherRuleService;
        this.thirdPartyVCodeService = thirdPartyVCodeService;
        this.donationService = donationService;
    }

    @PostMapping("GetRuleList/ByIDs")
    @Operation(summary = "根据券模板ID集合获取对应的券模板完整信息集合", description = "根据券模板ID集合获取对应的券模板完整信息集合")
    public APIResponse<List<GetRuleListByIDsModel>> getRuleListByIDs(@RequestBody GetRuleListByIDsParam request) {
        return cardVoucherRuleService.getListByIDs(request);
    }

    @PostMapping("GetRules")
    @Operation(summary = "根据后台查询条件获取券模板", description = "根据后台查询条件获取券模板")
    public APIResponse<GetRulesModel> getRules(@RequestBody GetRulesParam request) {
        return cardVoucherRuleService.getRules(request);
    }

    // 第三方券码不加前缀，所以可以在CardVoucherInfoV2.VCode中直接查询
    /*
    @PostMapping("GetTPVCodeInfoList/ByVCodes")
    @Operation(summary = "根据第三方券码，批量获取其对应的券ID信息", description = "根据第三方券码，批量获取其对应的券ID信息")
    public APIResponse<List<GetTPVCodeInfoListModel>> getTPVCodeInfoList(@RequestBody GetTPVCodeInfoListParam request) {
        return thirdPartyVCodeService.getTPVCodeInfoList(request);
    }
    */

    @PostMapping("Donation/GetInfo/ByNo")
    @Operation(summary = "获取指定转赠信息", description = "获取指定转赠信息")
    public APIResponse<GetDonationInfoByNoModel> getDonationInfoByNo(@RequestBody GetDonationInfoByNoRequest request) {
        return donationService.getDonationInfoByNo(request);
    }

    // 没有集团券分配给商场的玩法了
    /*
    @PostMapping("Rule/GetDistributionForGroupRule")
    @Operation(summary = "获取指定集团券模板下分配到商场的券模板基础信息", description = "获取指定集团券模板下分配到商场的券模板基础信息")
    public APIResponse<List<GetDistributionForGroupRuleModel>> getDistributionForGroupRule(@RequestBody GetDistributionForGroupRuleRequest request) {
        return cardVoucherRuleService.getDistributionForGroupRule(request);
    }
    */
}