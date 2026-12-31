package com.jd.mallcoo.coupon.api.hostweb.controller;

import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.donation.model.CreateDonationModel;
import com.jd.mallcoo.cardvoucher.contract.APIResponse;
import com.jd.mallcoo.cardvoucher.coupon.api.service.operating.*;
import com.jd.mallcoo.cardvoucher.coupon.api.service.putin.CouponRulePutInService;
import com.jd.mallcoo.cardvoucher.coupon.api.service.rule.ThirdPartyVCodeService;
import com.jd.mallcoo.cardvoucher.coupon.api.service.send.SendCouponService;
import com.jd.mallcoo.cardvoucher.dto.v1.donation.param.CreateDonationRequest;
import com.jd.mallcoo.cardvoucher.dto.v1.donation.param.ReceiveDonationRequest;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.*;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.*;
import com.jd.mallcoo.cardvoucher.dto.v1.putin.model.PutInCouponBatchModel;
import com.jd.mallcoo.cardvoucher.dto.v1.rule.model.ThirdVCodeBatchAddModel;
import com.jd.mallcoo.cardvoucher.dto.v1.rule.param.ThirdVCodeBatchAddParam;
import com.jd.mallcoo.cardvoucher.dto.v2.operatingcoupon.model.FreezeAndThawV2Model;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

@RestController
@RequestMapping("Coupon/Operating/v1/")
@Tag(name = "券相关接口 V1", description = "券相关接口 V1")
public class OperatingV1Controller extends BaseController {

    private final SendCouponService sendCouponService;
    private final OperatingCouponService operatingCouponService;
//    private final CouponRulePutInService couponRulePutInService;
    private final UseCouponService useCouponService;
    private final CheckVCodeService checkVCodeService;
    private final FreezeAndThawService freezeAndThawService;
    private final ThirdPartyVCodeService thirdPartyVCodeService;
    private final DonationService donationService;
    private final BindUserByVCodeService bindUserByVCodeService;

    @Autowired
    public OperatingV1Controller(SendCouponService sendCouponService,
                                  OperatingCouponService operatingCouponService,
//                                  CouponRulePutInService couponRulePutInService,
                                  UseCouponService useCouponService,
                                  CheckVCodeService checkVCodeService,
                                  FreezeAndThawService freezeAndThawService,
                                  ThirdPartyVCodeService thirdPartyVCodeService,
                                  DonationService donationService,
                                  BindUserByVCodeService bindUserByVCodeService) {
        this.sendCouponService = sendCouponService;
        this.operatingCouponService = operatingCouponService;
        this.useCouponService = useCouponService;
        this.checkVCodeService = checkVCodeService;
        this.freezeAndThawService = freezeAndThawService;
        this.thirdPartyVCodeService = thirdPartyVCodeService;
        this.donationService = donationService;
        this.bindUserByVCodeService = bindUserByVCodeService;
    }


    @Value("${send_coupon_max_count}")
    private int SendCouponMaxCount;
    @Value("${check_vcode_api_maxdata}")
    private String CheckVCode_API_MAXData;
    @Value("${batch_api_max_count}")
    private String BatchAPIMaxCount;
    @Value("${thirdparty_vcode_add_maxcount}")
    private String ThirdPartyVCodeAddMaxCount;

    @Value("${Hangfire_AppID_ReceiveDonationFollowUpTask:bb3fa21bf53333ea}")
    private  String Hangfire_AppID_ReceiveDonationFollowUpTask;

    @Value("${Hangfire_Route_ReceiveDonationFollowUpTask:Donation/v1/ReceiveDonation/FollowUp}")
    private  String Hangfire_Route_ReceiveDonationFollowUpTask;

    @PostMapping("Send")
    @Operation(summary = "发券", description = "发券，可能会返回的Code有：1、3、7、625、638、670、671、70001")
    public APIResponse<List<SendCouponModel>> sendCoupon(@RequestBody SendCouponParam param) {
        return sendCouponService.sendCoupon(param, SendCouponMaxCount);
    }

    @PostMapping("Use")
    @Operation(summary = "券核销", description = "券核销，可能会返回的Code有：1、3、7、615、616、617、626、641、7002、7003、7004")
    public APIResponse<UseCouponModel> useCoupon(@RequestBody UseCouponParam param) {
        return useCouponService.useCoupon(param);
    }

    @PostMapping("CheckVCode")
    @Operation(summary = "校验VCode", description = "校验VCode，可能会返回的Code有：1、3、7、616、617、626、642、7500、7501、7503、7502")
    public APIResponse<CheckVCodeModel> checkVCode(@RequestBody CheckVCodeParam param) {
        return checkVCodeService.checkVCode(param, Integer.valueOf(CheckVCode_API_MAXData));
    }

    // 废弃，不需要此功能。
    /*@PostMapping("Merge")
    @Operation(summary = "券合并", description = "券合并，可能会返回的Code有：1、3")
    public APIResponse<MergeModel> merge(@RequestBody MergeParam param) {
        return operatingCouponService.merge(param);
    }*/

    // 废弃，不需要此功能。
    /*@PostMapping("PasswordUse")
    @Operation(summary = "口令核销", description = "口令核销，可能会返回的Code有：1、2、3、7、615、616、617、626、633、634、641、7002、7004、7005、7006")
    public APIResponse<PasswordUseModel> passwordUse(@RequestBody PasswordUseParam param) {
        return useCouponService.passwordUse(param);
    }*/

    // 废弃，不需要此功能。
    /*@PostMapping("Delete")
    @Operation(summary = "删除券【逻辑删除】", description = "删除券【逻辑删除】(目前只能删除已过期或者已经使用的，且删除之后C端不会展示出来)。可能会返回的Code有：1、2、3")
    public APIResponse<Void> delete(@RequestBody DeleteParam param) {
        return operatingCouponService.delete(param);
    }*/

    @PostMapping("FreezeAndThaw")
    @Operation(summary = "券冻结与解冻(恢复正常)", description = "券冻结与解冻(恢复正常)【此接口执行的结果要么成功要么失败，不会存在部分成功的情况】，可能会返回的Code有：1、2、3、6、649")
    public APIResponse<FreezeAndThawV2Model> freezeAndThaw(@RequestBody FreezeAndThawParam param) {
        return freezeAndThawService.freezeAndThawAllSuccess(param);
    }

    // 废弃，不需要此功能。
    /*@PostMapping("Receive/ByVCode")
    @Operation(summary = "领取指定券", description = "领取指定券。")
    public APIResponse<Void> receiveByVCode(@RequestBody ReceiveByVCodeParam request) {
        return operatingCouponService.receiveByVCode(request);
    }*/

    @PostMapping("CancelVerifi")
    @Operation(summary = "券撤销核销", description = "券撤销核销")
    public APIResponse<CancelVerifiModel> cancelVerifi(@RequestBody CancelVerifiParam request) {
        return operatingCouponService.cancelVerifi(request, Integer.valueOf(BatchAPIMaxCount));
    }

    @PostMapping("CancelVerifiCheck")
    @Operation(summary = "券撤销核销前的Check接口", description = "券撤销核销前的Check接口")
    public APIResponse<CancelVerifiCheckModel> cancelVerifiCheck(@RequestBody CancelVerifiParam request) {
        return operatingCouponService.cancelVerifiCheck(request, Integer.valueOf(BatchAPIMaxCount));
    }

    @PostMapping("CancelByBusinessID")
    @Operation(summary = "券领取撤销（券作废）【根据BusinessID】", description = "券领取撤销（券作废）【根据BusinessID（三级渠道ID）作废】")
    public APIResponse<List<CancelByBusinessIDModel>> cancelByBusinessID(@RequestBody CancelByBusinessIDParam request) {
        return operatingCouponService.cancelByBusinessID(request);
    }

    @PostMapping("Cancel/ByVCodes")
    @Operation(summary = "券领取撤销（券作废）【根据券码集合批量作废】", description = "券领取撤销（券作废）【根据券码集合批量作废】")
    public APIResponse<List<CancelByBusinessIDModel>> cancelByVCodes(@RequestBody CancelByVCodesParam request) {
        return operatingCouponService.cancelByVCodes(request);
    }

    @PostMapping("CheckCancelByBusinessID")
    @Operation(summary = "检查是否可以做领取撤销（券作废）操作【单BusinessID】", description = "检查是否可以做领取撤销（券作废）操作【单BusinessID】")
    public APIResponse<List<CancelByBusinessIDModel>> checkCancelByBusinessID(@RequestBody CheckCancelByBusinessIDParam request) {
        return operatingCouponService.checkCancelByBusinessID(request);
    }

    @PostMapping("CheckCancel/ByBusinessIDs")
    @Operation(summary = "检查是否可以做领取撤销（券作废）操作【多BusinessID】", description = "检查是否可以做领取撤销（券作废）操作【多BusinessID】")
    public APIResponse<List<CancelByBusinessIDModel>> checkCancelByBusinessIDs(@RequestBody CheckCancelByBusinessIDsParam request) {
        return operatingCouponService.checkCancelByBusinessIDs(request);
    }

    /*@Deprecated
    @PostMapping("PutInCouponBatch")
    @Operation(summary = "投放批量接口(废弃)", description = "投放批量接口，支持新增投放，修改投放，删除投放。废弃，改为券中心直接提供能力。")
    public APIResponse<PutInCouponBatchModel> putInCouponBatch(@RequestBody PutInCouponsParam putinList) {
        return couponRulePutInService.putInCouponBatch(putinList);
    }*/

    @PostMapping("ThirdVCode/BatchAdd")
    @Operation(summary = "批量新增第三方券码到数据库中", description = "批量新增第三方券码到数据库中")
    public APIResponse<ThirdVCodeBatchAddModel> thirdVCodeBatchAdd(@RequestBody ThirdVCodeBatchAddParam request) {
        return thirdPartyVCodeService.thirdVCodeBatchAdd(request, Integer.valueOf(ThirdPartyVCodeAddMaxCount));
    }

    @PostMapping("Donation/Create")
    @Operation(summary = "券生成转赠接口", description = "券生成转赠接口")
    public APIResponse<CreateDonationModel> createDonation(@RequestBody CreateDonationRequest request) {
        return donationService.createDonation(request);
    }

    @PostMapping("Donation/Receive")
    @Operation(summary = "领取转赠接口", description = "领取转赠接口")
    public APIResponse<Void> receiveDonation(@RequestBody ReceiveDonationRequest request) {
        return donationService.receiveDonation(request,
                Hangfire_AppID_ReceiveDonationFollowUpTask,
                Hangfire_Route_ReceiveDonationFollowUpTask);
    }

    @PostMapping("BindUserByVCode")
    @Operation(summary = "导出券码绑定用户", description = "根据券码将用户绑定到券上（券需未使用、未过期、未绑定用户），返回券ID与发券方NodeID")
    public APIResponse<BindUserByVCodeModel> bindUserByVCode(@RequestBody BindUserByVCodeParam param) {
        return bindUserByVCodeService.bindUserByVCode(param);
    }
}