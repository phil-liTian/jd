package com.jd.mallcoo.host.service.controller.v1;

import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.model.*;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.*;
import com.jd.mallcoo.service.contract.dto.v1.querycvr.model.*;
import com.jd.mallcoo.service.contract.dto.v1.querycvr.param.*;
import com.jd.mallcoo.service.contract.dto.v1.rule.model.*;
import com.jd.mallcoo.service.contract.dto.v1.rule.param.*;
import com.jd.mallcoo.service.contract.dto.v1.putin.model.*;
import com.jd.mallcoo.service.contract.dto.v1.putin.param.*;
import com.jd.mallcoo.service.contract.dto.v1.donation.model.*;
import com.jd.mallcoo.service.contract.dto.v1.donation.param.*;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.*;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.*;
import com.jd.mallcoo.service.core.service.coupon.MyCouponService;
import com.jd.mallcoo.service.core.service.rule.CardVoucherRuleService;
import com.jd.mallcoo.service.core.service.coupon.CouponInfoService;
import com.jd.mallcoo.service.core.service.openapi.OpenPutInService;
import com.jd.mallcoo.service.core.service.rule.GetRuleInfoService;
import com.jd.mallcoo.service.core.service.basic.CouponConfigService;
import com.jd.mallcoo.service.core.service.coupon.send.SendCouponService;
import com.jd.mallcoo.service.core.service.coupon.send.SendCouponLineService;
import com.jd.mallcoo.service.core.service.coupon.DonationService;
import com.jd.mallcoo.service.core.service.rule.PutInService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 查询卡券相关功能接口
 */
@RestController
@RequestMapping("Coupon/Query/v1")
@Api(tags = "查询卡券相关功能接口")
public class QueryController {

    /**
     * 应用基础配置：我的券分页最大条数
     */
    @Value("${couponcenter.couponMaxPageSize:100}")
    private int couponMaxPageSize;

    // 服务注入
    @Autowired
    private MyCouponService myCouponService;
    @Autowired
    private CardVoucherRuleService rulesService;
    @Autowired
    private CouponInfoService couponInfoService;
    @Autowired
    private PutInService putInService;
    @Autowired
    private GetRuleInfoService getRuleInfoService;
    @Autowired
    private CouponConfigService couponConfigService;
    @Autowired
    private SendCouponService sendCouponService;
    @Autowired
    private DonationService donationService;
    @Autowired
    private SendCouponLineService sendCouponLineService;

    /**
     * 查询单张券的基本信息
     */
    @PostMapping("QuerySingleCouponBasicMessage")
    @ApiOperation(value = "查询单张券的基本信息")
    public APIResponse<QuerySingleCouponModel> querySingleCouponBasicMessage(@RequestBody QuerySingleCouponParam param) {
        return couponInfoService.querySingleCouponBasicMessage(param);
    }

    /**
     * 根据CouponID或VCode获取指定券的明细
     */
    @PostMapping("CouponByIDOrVCode")
    @ApiOperation(value = "根据CouponID或VCode获取指定券的明细")
    public APIResponse<CouponByIDOrVCodeModel> couponByIDOrVCode(@RequestBody CouponByIDOrVCodeParam request) {
        return couponInfoService.couponByIDOrVCode(request);
    }

    /**
     * 获取当前用户的指定一张卡券详细信息
     */
    @PostMapping("CouponDetail/ByIDAndUser")
    @ApiOperation(value = "获取当前用户的指定一张卡券详细信息")
    public APIResponse<GetCVIDetailByIDAndUserModel> getCVIDetailByIDAndUser(@RequestBody GetCVIDetailByIDAndUserParam request) {
        return couponInfoService.getCVIDetailByIDAndUser(request);
    }

    /**
     * 根据UID查询该用户所有指定的券（分页）
     * 废弃，统一使用我的券列表查询接口
     */
    @Deprecated
    @PostMapping("CouponPageByUID")
    @ApiOperation(value = "根据UID查询该用户所有指定的券（分页）", notes = "废弃，统一使用我的券列表查询接口")
    public APIResponse<CouponPageByUIDModel> couponPageByUID(@RequestBody CouponPageByUIDParam request) {
        return myCouponService.couponPageByUID(request, couponMaxPageSize);
    }

    /**
     * 获取商场关于卡券系统的配置信息
     */
    @PostMapping("MallConfig")
    @ApiOperation(value = "获取商场关于卡券系统的配置信息")
    public APIResponse<CouponConfigModel> getCouponConfig(@RequestBody GetCouponConfigParam param) {
        return couponConfigService.getCouponConfig(param);
    }

    /**
     * 根据条件查询投放渠道信息
     */
    @PostMapping("GetPutInChannelList")
    @ApiOperation(value = "查询投放渠道信息")
    public APIResponse<List<QueryPutInChannelModel>> getPutInChannelList(@RequestBody QueryPutInChannelParam request) {
        return putInService.getPutInChannelList(request);
    }

    /**
     * 获取券模板集合【券模板ID必须有值，投放ID为选填如果没有投放ID则不查询对应的投放库存信息】
     */
    @PostMapping("CouponRuleList")
    @ApiOperation(value = "获取券模板集合【券模板ID必须有值，投放ID可选】")
    public APIResponse<GetCouponRuleListModel> getCouponRuleList(@RequestBody GetCouponRuleListParam request) {
        return getRuleInfoService.getCouponRuleList(request);
    }

    /**
     * 获取某商场下用户指定的券
     */
    @PostMapping("UserAppointCouponList_Lapp")
    @ApiOperation(value = "获取某商场下用户指定的券")
    public APIResponse<GetUserAppointCouponList_LappModel> getUserAppointCouponListLapp(@RequestBody GetUserAppointCouponList_LappParam request) {
        return couponInfoService.getUserAppointCouponList_Lapp(request);
    }

    /**
     * 通过商场ID+券模板ID批量查询券模板接口
     */
    @PostMapping("CVRByMallIDAndIDs")
    @ApiOperation(value = "通过商场ID+券模板ID批量查询券模板接口")
    public APIResponse<CVRByMallIDAndIDsModel> cvrByMallIDAndIDs(@RequestBody CVRByMallIDAndIDsParam request) {
        return getRuleInfoService.queryCVRByMallIDAndIDs(request);
    }

    /**
     * 获取可以显示在前台的卡券模板集合【C端接口】
     */
    @PostMapping("CouponRuleList_Lapp")
    @ApiOperation(value = "获取可以显示在前台的卡券模板集合【C端接口】")
    public APIResponse<GetCouponRuleList_LappModel> getCouponRuleListLapp(@RequestBody GetCouponRuleList_LappParam request) {
        return getRuleInfoService.getCouponRuleList_Lapp(request);
    }

    /**
     * 根据事务ID集合获取对应的卡券集合
     */
    @PostMapping("CouponList/ByBusinessIDs")
    @ApiOperation(value = "根据事务ID集合获取对应的卡券集合")
    public APIResponse<GetCouponListByBusinessIDsModel> getCouponListByBusinessIDs(@RequestBody GetCouponListByBusinessIDsParam request) {
        return couponInfoService.getCouponListByBusinessIDs(request);
    }

    /**
     * 根据券模板ID获取其对应商户以及业态基本信息
     */
    @PostMapping("Shop/ByCVRID")
    @ApiOperation(value = "根据券模板ID获取其对应商户以及业态基本信息")
    public APIResponse<List<GetShopByCVRIDModel>> getShopByCVRID(@RequestBody GetShopByCVRIDParam request) {
        return getRuleInfoService.getShopByCVRID(request);
    }

    /**
     * 根据券ID获取其对应商户以及业态基本信息
     */
    @PostMapping("Shop/ByCouponID")
    @ApiOperation(value = "根据券ID获取其对应商户以及业态基本信息")
    public APIResponse<List<GetShopByCVRIDModel>> getShopByCouponID(@RequestBody GetShopByCouponIDParam request) {
        return getRuleInfoService.getShopByCouponID(request);
    }

    /**
     * 我的券列表查询（支持多种组合条件，查询某个用户的券列表）
     */
    @PostMapping("MyCouponList/BySearch")
    @ApiOperation(value = "我的券列表查询（支持多种组合条件，查询某个用户的券列表）")
    public APIResponse<List<GetMyCouponListModel>> getMyCouponList(@RequestBody GetMyCouponListParam request) {
        return myCouponService.getMyCouponList(request);
    }

    /**
     * 我的券数量查询（支持多种组合条件，查询某个用户的券数量）
     */
    @PostMapping("MyCouponCount/BySearch")
    @ApiOperation(value = "我的券数量查询（支持多种组合条件，查询某个用户的券数量）")
    public APIResponse<Long> getMyCouponCount(@RequestBody GetMyCouponListBaseParam request) {
        return myCouponService.getMyCouponCount(request);
    }

    /**
     * 获取投放信息集合（根据投放ID集合）
     */
    @PostMapping("GetPutList/ByIDs")
    @ApiOperation(value = "获取投放信息集合（根据投放ID集合）")
    public APIResponse<List<GetPutListByIDsModel>> getPutListByIDs(@RequestBody GetPutListByIDsParam request) {
        return putInService.getPutListByIDs(request);
    }

    /**
     * 获取可用券模板
     */
    @PostMapping("GetRules")
    @ApiOperation(value = "获取可用券模板")
    public APIResponse<GetRulesModel> getRules(@RequestBody GetRulesParam param) {
        return rulesService.getRules(param);
    }

    /**
     * 根据发券订单/券码集合，获取对应的券信息整合
     */
    @PostMapping("GetInfoGroup")
    @ApiOperation(value = "根据发券订单/券码集合，获取对应的券信息整合")
    public APIResponse<List<GetInfoGroupModel>> getInfoGroup(@RequestBody GetInfoGroupParam request) {
        return couponInfoService.getInfoGroup(request);
    }

    /**
     * 获取投放的券模板基本信息列表
     */
    @PostMapping("GetRuleByPutIDs")
    @ApiOperation(value = "获取投放的券模板基本信息列表")
    public APIResponse<List<GetRuleByPutIDsModel>> getRuleByPutIDs(@RequestBody GetRuleByPutIDsParam request) {
        return getRuleInfoService.getRuleByPutIDs(request);
    }

    /**
     * 获取券模板要展示的数据
     */
    @PostMapping("GetRuleTemplate")
    @ApiOperation(value = "获取券模板要展示的数据")
    public APIResponse<CouponRuleTemplateModel> getRuleTemplate(@RequestBody GetRuleTemplateParam request) {
        return getRuleInfoService.getRuleTemplate(request);
    }

    /**
     * 根据券模板ID集合获取其对应的券模板信息集合
     */
    @PostMapping("GetRuleList/ByIDs")
    @ApiOperation(value = "根据券模板ID集合获取其对应的券模板信息集合")
    public APIResponse<List<GetRuleListByIDsModel>> getRuleListByIDs(@RequestBody GetRuleListByIDsParam request) {
        return getRuleInfoService.getRuleListByIDs(request);
    }

    /**
     * 根据券模板ID获取其对应的券模板详细信息
     */
    @PostMapping("GetRuleDetail/ByID")
    @ApiOperation(value = "根据券模板ID获取其对应的券模板详细信息")
    public APIResponse<GetRuleDetailByIDModel> getRuleDetailByID(@RequestBody GetRuleDetailByIDParam request) {
        return getRuleInfoService.getRuleDetailByID(request);
    }

    /**
     * 获取转赠领取信息接口
     */
    @PostMapping("Donation/GetInfo/ByNo")
    @ApiOperation(value = "获取转赠领取信息接口")
    public APIResponse<GetDonationInfoByNoModel> getDonationInfoByNo(@RequestBody GetDonationInfoByNoParam request) throws Exception {
        return donationService.getDonationInfoByNo(request);
    }

    /**
     * 异步发券结果查询
     */
    @PostMapping("GetSendLineResult")
    @ApiOperation(value = "异步发券结果查询")
    public APIResponse<List<GetSendLineResultModel>> getSendLineResult(@RequestBody GetSendLineResultParam request) {
        return sendCouponLineService.getSendLineResult(request);
    }

    /**
     * 获取指定集团券模板下分配到商场的券模板基础信息
     */
    @PostMapping("Rule/GetDistributionForGroupRule")
    @ApiOperation(value = "获取指定集团券模板下分配到商场的券模板基础信息")
    public APIResponse<List<GetDistributionForGroupRuleModel>> getDistributionForGroupRule(@RequestBody GetDistributionForGroupRuleRequest request) throws Exception {
        return getRuleInfoService.getDistributionForGroupRule(request);
    }

    /**
     * 获取一批指定券模板对应的适用商户
     */
    @PostMapping("Rule/GetJoinShopByRules")
    @ApiOperation(value = "获取一批指定券模板对应的适用商户")
    public APIResponse<List<GetJoinShopByRulesModel>> getJoinShopByRules(@RequestBody GetJoinShopByRulesRequest request) {
        return rulesService.getJoinShopByRules(request);
    }

    /**
     * 获取用户最新获得的一批券模板名称
     */
    /*@PostMapping("GetMyCouponLatestRuleList")
    @ApiOperation(value = "获取用户最新获得的一批券模板名称")
    public APIResponse<List<GetMyCouponLatestRuleModel>> getMyCouponLatestRuleList(@RequestBody GetMyCouponLatestRuleListParam request) {
        return myCouponService.getMyCouponLatestRuleList(request);
    }*/
}