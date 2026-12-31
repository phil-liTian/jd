package com.jd.mallcoo.host.service.controller.v1;

import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.SendCouponModel;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.UseCouponModel;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.CheckVCodeModel;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.CancelVerifiModel;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.CancelVerifiCheckModel;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.SendCouponParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.SendCouponLineParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.UseCouponParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.CheckVCodeParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.MergeParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.PasswordUseParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.CancelVerifiParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.FreezeAndThawParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.CancelByVCodesParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.CheckCancelByBusinessIDParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.CheckCancelByBusinessIDsParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.CouponDataSyncParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.CancelByBusinessIDModel;
import com.jd.mallcoo.service.contract.dto.v1.putin.param.PutInCouponsParam;
import com.jd.mallcoo.service.contract.dto.v1.putin.model.PutInCouponBatchModel;
import com.jd.mallcoo.service.contract.dto.v1.rule.param.ThirdVCodeBatchAddParam;
import com.jd.mallcoo.service.contract.dto.v1.rule.model.ThirdVCodeBatchAddModel;
import com.jd.mallcoo.service.contract.dto.v1.rule.param.SaveVerificationRuleParam;
import com.jd.mallcoo.service.contract.dto.v1.rule.model.SaveVerificationRuleModel;
import com.jd.mallcoo.service.contract.dto.v1.donation.param.CreateDonationParam;
import com.jd.mallcoo.service.contract.dto.v1.donation.model.CreateDonationModel;
import com.jd.mallcoo.service.contract.dto.v1.donation.param.ReceiveDonationParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.CheckUseDistParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.CheckUseDistModel;
import com.jd.mallcoo.service.core.service.coupon.send.SendCouponService;
import com.jd.mallcoo.service.core.service.coupon.send.SendCouponLineService;
import com.jd.mallcoo.service.core.service.coupon.UseService;
import com.jd.mallcoo.service.core.service.coupon.FreezeService;
import com.jd.mallcoo.service.core.service.coupon.InvalidService;
import com.jd.mallcoo.service.core.service.coupon.OperatingCouponService;
import com.jd.mallcoo.service.core.service.coupon.ThirdPartyVCodeService;
import com.jd.mallcoo.service.core.service.coupon.CouponCheckService;
import com.jd.mallcoo.service.core.service.basic.CouponConfigService;
import com.jd.mallcoo.service.core.service.rule.PutInService;
import com.jd.mallcoo.service.core.service.rule.VerificationRuleService;
import com.jd.mallcoo.service.core.service.coupon.DonationService;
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
 * 券操作Controller
 */
@RestController
@RequestMapping("Coupon/Operating/v1")
@Api(tags = "券操作Controller")
public class OperatingV1Controller {

    // 服务注入
    @Autowired
    private SendCouponService sendCouponService;
    @Autowired
    private SendCouponLineService sendCouponLineService;
    @Autowired
    private UseService useService;
    @Autowired
    private FreezeService freezeService;
    @Autowired
    private InvalidService invalidService;
    @Autowired
    private OperatingCouponService operatingCouponService;
    @Autowired
    private ThirdPartyVCodeService thirdVCodeService;
    @Autowired
    private CouponCheckService couponCheckService;
    @Autowired
    private CouponConfigService couponConfigService;
    @Autowired
    private VerificationRuleService verificationRuleService;
    @Autowired
    private DonationService donationService;

    @Autowired
    private PutInService putInService;

    @Value("${couponcenter.sendCouponMaxCount:100}")
    private int sendCouponMaxCount;

    /**
     * 发券
     * 可能会返回的Code有：1、3、7、625、638、670、671、70001
     */
    @PostMapping("Send")
    @ApiOperation(value = "发券")
    public APIResponse<List<SendCouponModel>> sendCoupon(@RequestBody SendCouponParam param) {
        return sendCouponService.sendCoupon(param, sendCouponMaxCount);
    }

    /**
     * 异步发券
     * @param request 入参
     * @return APIResponse
     */
    @PostMapping("SendLine")
    @ApiOperation(value = "异步发券")
    public APIResponse sendCouponLine(@RequestBody SendCouponLineParam request) {
        return sendCouponLineService.sendCouponLine(request, sendCouponMaxCount);
    }

    /**
     * 券核销
     * 可能会返回的Code有：1、3、7、615、616、617、626、641、7002、7003、7004
     */
    @PostMapping("Use")
    @ApiOperation(value = "券核销")
    public APIResponse<UseCouponModel> useCoupon(@RequestBody UseCouponParam param) throws Exception {
        return useService.useCoupon(param);
    }

    /**
     * 校验VCode
     * 可能会返回的Code有：1、3、7、616、617、626、642、7500、7501、7503、7502
     */
    @PostMapping("CheckVCode")
    @ApiOperation(value = "校验VCode")
    public APIResponse<CheckVCodeModel> checkVCode(@RequestBody CheckVCodeParam request) throws Exception {
        return couponCheckService.checkVCode(request);
    }

    /**
     * 券合并
     * 可能会返回的Code有：1、3
     */
    @PostMapping("Merge")
    @ApiOperation(value = "券合并")
    public APIResponse<Integer> merge(@RequestBody MergeParam param) {
        return operatingCouponService.merge(param);
    }

    /**
     * 领取指定券
     * 废弃，没有业务需要此能力
     */
    @Deprecated
    @PostMapping("Receive/ByVCode")
    @ApiOperation(value = "领取指定券", notes = "废弃，没有业务需要此能力")
    public APIResponse receiveByVCode(@RequestBody com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.ReceiveByVCodeParam request) {
        return new APIResponse();
    }

    /**
     * 口令核销
     */
    @PostMapping("PasswordUse")
    @ApiOperation(value = "口令核销")
    public APIResponse passwordUse(@RequestBody PasswordUseParam param) throws Exception {
        return useService.passwordUse(param);
    }

    /**
     * 券撤销核销
     */
    @PostMapping("CancelVerifi")
    @ApiOperation(value = "券撤销核销")
    public APIResponse<CancelVerifiModel> cancelVerifi(@RequestBody CancelVerifiParam request) throws Exception {
        return useService.cancelVerifi(request);
    }

    /**
     * 券撤销核销前的Check接口
     */
    @PostMapping("CancelVerifiCheck")
    @ApiOperation(value = "券撤销核销前的Check接口")
    public APIResponse<CancelVerifiCheckModel> cancelVerifiCheck(@RequestBody CancelVerifiParam request) {
        return useService.cancelVerifiCheck(request);
    }

    /**
     * 券冻结与解冻(恢复正常)
     * 此接口执行的结果要么成功要么失败，不会存在部分成功的情况
     * 可能会返回的Code有：1、2、3、6、649
     */
    @PostMapping("FreezeAndThaw")
    @ApiOperation(value = "券冻结与解冻(恢复正常)")
    public APIResponse freezeAndThaw(@RequestBody FreezeAndThawParam param) {
        return freezeService.freezeAndThawAllSuccess(param);
    }

    /**
     * 券领取撤销（券作废）【根据BusinessID（三级渠道ID）作废】
     */
    @PostMapping("CancelByBusinessID")
    @ApiOperation(value = "券领取撤销（券作废）【根据BusinessID（三级渠道ID）作废】")
    public APIResponse<List<CancelByBusinessIDModel>> cancelByBusinessID(@RequestBody com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.CancelByBusinessIDParam request) {
        return invalidService.cancelByBusinessID(request);
    }

    /**
     * 券领取撤销（券作废）【根据券码集合批量作废】
     */
    @PostMapping("Cancel/ByVCodes")
    @ApiOperation(value = "券领取撤销（券作废）【根据券码集合批量作废】")
    public APIResponse<List<CancelByBusinessIDModel>> cancelByVCodes(@RequestBody CancelByVCodesParam request) {
        return invalidService.cancelByVCodes(request);
    }

    /**
     * 检查是否可以做领取撤销（券作废）操作【单BusinessID】
     */
    @PostMapping("CheckCancelByBusinessID")
    @ApiOperation(value = "检查是否可以做领取撤销（券作废）操作【单BusinessID】")
    public APIResponse<List<CancelByBusinessIDModel>> checkCancelByBusinessID(@RequestBody CheckCancelByBusinessIDParam request) {
        return invalidService.checkCancelByBusinessID(request);
    }

    /**
     * 检查是否可以做领取撤销（券作废）操作【多BusinessID】
     */
    @PostMapping("CheckCancel/ByBusinessIDs")
    @ApiOperation(value = "检查是否可以做领取撤销（券作废）操作【多BusinessID】")
    public APIResponse<List<CancelByBusinessIDModel>> checkCancelByBusinessIDs(@RequestBody CheckCancelByBusinessIDsParam request) {
        return invalidService.checkCancelByBusinessIDs(request);
    }

    /**
     * 投放批量接口，支持新增投放，修改投放，删除投放
     */
    @PostMapping("PutInCouponBatch")
    @ApiOperation(value = "投放批量接口，支持新增投放，修改投放，删除投放")
    public APIResponse<PutInCouponBatchModel> putInCouponBatch(@RequestBody PutInCouponsParam putinList) {
        return putInService.putInCouponBatch(putinList);
    }

    /**
     * 批量新增第三方券码到数据库中
     */
    @PostMapping("ThirdVCode/BatchAdd")
    @ApiOperation(value = "批量新增第三方券码到数据库中")
    public APIResponse<ThirdVCodeBatchAddModel> thirdVCodeBatchAdd(@RequestBody ThirdVCodeBatchAddParam request) throws Exception {
        return thirdVCodeService.thirdVCodeBatchAdd(request);
    }

    /**
     * 同步发券数据
     * @param request 接口入参
     * @return APIResponse
     */
    @PostMapping("CouponDataSync")
    @ApiOperation(value = "同步发券数据")
    public APIResponse couponDataSync(@RequestBody CouponDataSyncParam request) {
        return sendCouponService.couponDataSync(request);
    }

    /**
     * 操作卡券系统配置
     */
    @PostMapping("CouponConfig/Update")
    @ApiOperation(value = "操作卡券系统配置")
    public APIResponse operatingCouponConfig(@RequestBody com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.OperatingCouponConfigParam request) {
        return couponConfigService.operatingCouponConfig(request);
    }

    /**
     * 保存券模板中推送的核销商户信息
     */
    @PostMapping("CouponRule/SaveVerificationRule")
    @ApiOperation(value = "保存券模板中推送的核销商户信息")
    public APIResponse<SaveVerificationRuleModel> saveVerificationRule(@RequestBody SaveVerificationRuleParam request) {
        return verificationRuleService.saveVerificationRule(request);
    }

    /**
     * 券生成转赠接口
     */
    @PostMapping("Donation/Create")
    @ApiOperation(value = "券生成转赠接口")
    public APIResponse<CreateDonationModel> createDonation(@RequestBody CreateDonationParam request) throws Exception {
        return donationService.createDonation(request);
    }

    /**
     * 领取转赠接口
     */
    @PostMapping("Donation/Receive")
    @ApiOperation(value = "领取转赠接口")
    public APIResponse receiveDonation(@RequestBody ReceiveDonationParam request) throws Exception {
        return donationService.receiveDonation(request);
    }

    /**
     * 用户指定券与商场距离校验
     */
    @PostMapping("CheckUseDist")
    @ApiOperation(value = "用户指定券与商场距离校验")
    public APIResponse<CheckUseDistModel> checkUseDist(@RequestBody CheckUseDistParam request) {
        return couponCheckService.checkUseDist(request);
    }
}