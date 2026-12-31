package com.jd.mallcoo.cardvoucher.ts.hostweb.controller;

import com.jd.mallcoo.cardvoucher.client.hangfire.request.JobRequestString;
import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.ts.service.SendCouponService;
import com.jd.mallcoo.cardvoucher.ts.service.UseCouponService;
import com.jd.mallcoo.cardvoucher.ts.service.changecouponsync.ChangeCouponSyncService;
import com.jd.mallcoo.cardvoucher.ts.service.couponusestate.SendOpenApiFailRetryService;
import com.jd.mallcoo.cardvoucher.ts.service.couponusestate.UseStateNotifyQuickTask;
import com.jd.mallcoo.cardvoucher.ts.service.couponusestate.UseStateNotifyTask;
import com.jd.mallcoo.cardvoucher.ts.service.couponcodeexport.CouponCodeExportService;
//import com.jd.mallcoo.cardvoucher.ts.service.expired.CouponBeAboutToExpirePushService;
import com.jd.mallcoo.cardvoucher.ts.service.expired.CouponExpiredTask;
import com.jd.mallcoo.cardvoucher.ts.service.expirednotice.CouponExpiredNoticeService;
//import com.jd.mallcoo.cardvoucher.ts.service.sendcouponinform.SendSuccessService;
import com.jd.mallcoo.cardvoucher.ts.service.taskr.SendAbandonedTaskService;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * 券信息处理 Controller
 * 对应C#中的 CouponController
 *
 * @author mallcoo
 */
@RestController
@Tag(name = "券信息处理")
@RequestMapping("Coupon/v1/")
public class CouponController {

    @Autowired
    private SendCouponService sendCouponService;

    @Autowired
    private ChangeCouponSyncService changeCouponSyncService;

    @Autowired
    private UseCouponService useCouponService;

    @Autowired
    private SendAbandonedTaskService sendAbandonedTaskService;

    @Autowired
    private UseStateNotifyTask useStateNotifyTask;

    @Autowired
    private UseStateNotifyQuickTask useStateNotifyQuickTask;

    @Autowired
    private SendOpenApiFailRetryService sendOpenApiFailRetryService;

//    @Autowired
//    private SendSuccessService sendSuccessService;

    @Autowired
    private CouponExpiredNoticeService couponExpiredNoticeService;

    @Autowired
    private CouponExpiredTask couponExpiredTask;

//    @Autowired
//    private CouponBeAboutToExpirePushService couponBeAboutToExpirePushService;

    @Autowired
    private CouponCodeExportService couponCodeExportService;

    // ==================== 发券接口后续流程处理任务 ====================

    /**
     * 发券接口后续流程塞入Hangfire的周期性任务
     *
     * @return 任务响应
     */
    @PostMapping("SendCoupon/SyncHangfire")
    @Operation(summary = "发券接口后续流程塞入Hangfire的周期性任务")
    public JobResponse<String> sendCouponSyncHangfire() {
        return sendCouponService.sendCouponSyncHangfire();
    }

    /**
     * 发券接口后续流程处理
     *
     * @param request 请求参数
     * @return 任务响应
     */
    @PostMapping("SendCoupon/FollowUp")
    @Operation(summary = "发券接口后续流程处理")
    public JobResponse<String> sendCouponFollowUp(@RequestBody JobRequestString request) {
        return sendCouponService.sendCouponFollowUp(request);
    }

    // ==================== 券变更接口后续流程压入hangfire的周期性任务（核销、口令核销、核销回滚、作废） ====================

    /**
     * 券变更接口后续流程压入hangfire的周期性任务（核销、口令核销、核销回滚、作废）
     *
     * @return 任务响应
     */
    @PostMapping("ChangeCoupon/SyncHangfire")
    @Operation(summary = "券变更接口后续流程压入hangfire的周期性任务")
    public JobResponse<String> changeCouponSyncHangfire() {
        return changeCouponSyncService.changeCouponSyncHangfire();
    }

    // ==================== 核销接口后续步骤补全 ====================

    /**
     * 核销接口后续步骤补全
     *
     * @param request 请求参数
     * @return 任务响应
     */
    @PostMapping("UseCoupon/FollowUp")
    @Operation(summary = "核销接口后续步骤补全")
    public JobResponse<String> useCouponFollowUp(@RequestBody JobRequestString request) {
        return useCouponService.useCouponFollowUp(request);
    }

    // ==================== 废弃券（代码级别的废弃） ====================

    /**
     * 废弃券（代码级别的废弃）
     * 猫酷券在发放时如果要求全部成功，则仅部分成功时，会将这部分成功的券物理删除，此处用来同步将es中的数据一起删除
     *
     * @return 任务响应
     */
    @PostMapping("AbandonedCoupon")
    @Operation(summary = "废弃券（代码级别的废弃）")
    public JobResponse<String> abandonedCoupon() {
        return sendAbandonedTaskService.abandonedCoupon();
    }

    // ==================== 券状态变更通知任务-普通 ====================

    /**
     * 券状态变更通知任务-普通
     *
     * @return 任务响应
     */
    @PostMapping("UseState/Notify")
    @Operation(summary = "券状态变更通知任务-普通")
    public JobResponse<String> useStateNotify() {
        return useStateNotifyTask.notifyJob();
    }

    // ==================== 券状态变更通知任务-快速 ====================

    /**
     * 券状态变更通知任务-快速
     *
     * @return 任务响应
     */
    @PostMapping("UseState/NotifyQuick")
    @Operation(summary = "券状态变更通知任务-快速")
    public JobResponse<String> useStateNotifyQuick() {
        return useStateNotifyQuickTask.notifyJob();
    }

    // ==================== 券状态变更通知开放平台任务-失败重试 ====================

    /**
     * 券状态变更通知开放平台任务-失败重试
     *
     * @return 任务响应
     */
    @PostMapping("UseState/NotifyOpenapi/Failretry")
    @Operation(summary = "券状态变更通知开放平台任务-失败重试")
    public JobResponse<String> useStateNotifyOpenApiFailRetry() {
        return sendOpenApiFailRetryService.failRetry();
    }

    // ==================== 领取成功后给用户发消息任务 ====================

    /**
     * 领取成功后给用户发消息任务
     *
     * @return 任务响应
     */
//    @PostMapping("SendSuccess/Inform")
//    @Operation(summary = "领取成功后给用户发消息任务")
//    public JobResponse<String> sendSuccessInform() {
//        return sendSuccessService.send();
//    }

    // ==================== 券过期后通知指定业务系统 任务 ====================

    /**
     * 券过期后通知指定业务系统 任务
     *
     * @return 任务响应
     */
    @PostMapping("CouponExpired/Notice")
    @Operation(summary = "券过期后通知指定业务系统任务")
    public JobResponse<String> couponExpiredNotice() {
        return couponExpiredNoticeService.work();
    }

    // ==================== 券自动过期 任务 ====================

    /**
     * 券自动过期 任务（所有业务渠道）
     *
     * @return 任务响应
     */
    @PostMapping("Expire")
    @Operation(summary = "券自动过期任务（所有业务渠道）")
    public JobResponse<String> couponExpire() {
        return couponExpiredTask.expire();
    }

    /**
     * 券自动过期 任务（普通业务渠道通道：非团购、非电商）
     *
     * @return 任务响应
     */
    @PostMapping("Expire/Common")
    @Operation(summary = "券自动过期任务（普通业务渠道通道）")
    public JobResponse<String> couponExpireCommon() {
        return couponExpiredTask.expire(false);
    }

    /**
     * 券自动过期 任务（快速业务渠道通道：团购、电商）
     *
     * @return 任务响应
     */
    @PostMapping("Expire/Fast")
    @Operation(summary = "券自动过期任务（快速业务渠道通道）")
    public JobResponse<String> couponExpireFast() {
        return couponExpiredTask.expire(true);
    }

    // ==================== 券过期前推送通知给用户任务 ====================

    /**
     * 券过期前推送通知给用户任务
     *
     * @return 任务响应
     */
//    @PostMapping("BeAbuoutToExpire/Inform")
//    @Operation(summary = "券过期前推送通知给用户任务")
//    public JobResponse<String> beAbuoutToExpireInform() {
//        return couponBeAboutToExpirePushService.expiredCouponPush(60000);
//    }

    // ==================== 券码导出发券任务处理 ====================

    /**
     * 券码导出发券任务处理（Hangfire 周期触发）
     *
     * @return 任务响应
     */
    @PostMapping("CouponCodeExport/Handle")
    @Operation(summary = "券码导出发券任务处理")
    public JobResponse<String> couponCodeExportHandle() {
        return couponCodeExportService.handle();
    }
}
