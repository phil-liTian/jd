package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.ResultBuilder;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cancellation.CancelRecordParam;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cancellation.SelCancelRecordParam;
import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.CouponInfoCancelVerifi;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.CouponInfoCancelVerifiCheck;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.CancelVerifiCheckModel;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.CancelVerifiModel;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.CancelVerifiParam;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.CouponInfo_CancelVerifiParam;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangePlatformV2;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskStatus;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CardVoucherInfoService;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CardVoucherRuleService;
import com.jd.mallcoo.cardvoucher.mp.service.basic.UserExportTaskService;
import com.jd.mallcoo.cardvoucher.mp.website.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import com.alibaba.fastjson.JSONObject;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * 撤销核销控制器
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/Cancellation/")
@Tag(name = "撤销核销管理")
@Deprecated
public class CancellationController extends BaseController {

//    @Autowired
//    private CardVoucherRuleService cvrRuleService;
//
//    @Autowired
//    private CardVoucherInfoService cvrInfoService;
//
//    @Autowired
//    private UserExportTaskService uetService;
//
//
//    @Autowired
//    private CouponClient couponClient;
//
//    @Value("${search_minute}")
//    private String search_minute;



    /**
     * 撤销核销列表
     *
     * @param mallId  商场ID
     * @param jsFunc  方法
     * @param param   查询参数
     * @return 分页结果
     */
//    @GetMapping("CancelListView")
//    @Operation(summary = "撤销核销列表")
//    public Result cancelListView(
//            @RequestParam Long mallId,
//            @RequestParam String jsFunc,
//            com.jd.mallcoo.cardvoucher.contract.dto.mp.SelCancelRecordParam param) {
//
//
//        return Result.success();
//    }

//    /**
//     * 判断券码是否已经被使用
//     *
//     * @param mallId 商场ID
//     * @param vcode  券码
//     * @return 检查结果
//     */
//    @PostMapping("CheckCoupon")
//    @Operation(summary = "判断券码是否已经被使用")
//    @CheckPermission(PermissionList.CV_CANCEL_WRITE_OFF)
//    public Result checkCoupon(@RequestParam Long mallId, @RequestParam String vcode) {
//        var findInfoEn = cvrInfoService.getCVIIDByVCode(mallId, vcode);
//
//        if (findInfoEn == null) {
//            return ResultBuilder.fail("卡券和商场不匹配");
//        }
//        var currentUser = AuthContextUtil.getCurrentUser();
//        // 构建撤销核销检查参数
//        var param = new CancelVerifiParam();
//        param.setChangeChannel(CouponChangeChannelV2.MP.getCode());
//        param.setChangePeople(currentUser != null ? currentUser.getName() : "");
//        param.setChangePeopleID(currentUser != null ? currentUser.getId() : 0L);
//        param.setChangePlatform(CouponChangePlatformV2.Web.getCode());
//        param.setIsAllowCouponConfig(true);
//
//        CouponInfo_CancelVerifiParam couponInfoParam = new CouponInfo_CancelVerifiParam();
//        couponInfoParam.setCancelDesc("");
//        couponInfoParam.setMallID(mallId);
//        couponInfoParam.setShopID(0L);
//        couponInfoParam.setVCode(vcode);
//
//        param.setCouponInfoList(List.of(couponInfoParam));
//        CouponResult<CancelVerifiCheckModel> res = couponClient.cancelVerifiCheck(param);
//        if (res.getCode() == Code.Success.getCode() && res.getData() != null && res.getData().getCouponInfoList() != null) {
//            CouponInfoCancelVerifiCheck cancelResult = res.getData().getCouponInfoList().stream().findFirst().orElse(new CouponInfoCancelVerifiCheck());
//            if (cancelResult.getCode() == Code.Success.getCode()) {
//                return ResultBuilder.success(findInfoEn);
//            }
//            return ResultBuilder.fail(Code.Failure.getCode(), cancelResult.getMsg());
//
//        }
//        return ResultBuilder.fail(Code.Failure.getCode(), res.getMessage());
//    }

    /**
     * 分页查询已使用的券
     *
     * @param mallId    商场ID
     * @param vcode     券码
     * @param jsFunc    JS回调函数
     * @param pageIndex 页码
     * @param pageSize  每页数量
     * @return 分页结果
     */
//    @GetMapping("CheckCouponListView")
//    @Operation(summary = "分页查询已使用的券")
//    public Result checkCouponListView(
//            @RequestParam Long mallId,
//            @RequestParam String vcode,
//            @RequestParam String jsFunc,
//            @RequestParam(defaultValue = "1") int pageIndex,
//            @RequestParam(defaultValue = "10") int pageSize) {
//
//        //  实现查询逻辑
//        return Result.success();
//    }

//    /**
//     * 撤销核销
//     *
//     * @param param 撤销参数
//     * @return 操作结果
//     */
//    @PostMapping("ResetCoupon")
//    @Operation(summary = "撤销核销")
//    @CheckPermission(PermissionList.CV_CANCEL_WRITE_OFF)
//    public Result resetCoupon(@RequestBody CancelRecordParam param,@RequestParam(defaultValue = "0") long shopId) {
//        var currentUser = AuthContextUtil.getCurrentUser();
//        var cancelParam = new CancelVerifiParam();
//        cancelParam.setChangeChannel(CouponChangeChannelV2.MP.getCode());
//        cancelParam.setChangePeople(currentUser != null ? currentUser.getName() : "");
//        cancelParam.setChangePeopleID(currentUser != null ? currentUser.getId() : 0L);
//        cancelParam.setChangePlatform(CouponChangePlatformV2.Web.getCode());
//        cancelParam.setIsAllowCouponConfig(true);
//
//        var couponInfoParam = new CouponInfo_CancelVerifiParam();
//        couponInfoParam.setCancelDesc(param.getCancelDesc());
//        couponInfoParam.setCancelTypeList(param.getCancelTypeList());
//        couponInfoParam.setMallID(param.getMallID());
//        couponInfoParam.setShopID(shopId);
//        couponInfoParam.setUserID(param.getUserID());
//        couponInfoParam.setVCode(param.getVCode());
//
//        cancelParam.setCouponInfoList(List.of(couponInfoParam));
//
//        //  调用API撤销核销
//        CouponResult<CancelVerifiModel> res = couponClient.cancelVerifi(cancelParam);
//        if (res.getCode() != Code.Success.getCode()) {
//            return ResultBuilder.fail(Code.Failure.getCode(), res.getMessage());
//        }
//        if (res.getData() != null && res.getData().getCouponInfoList() != null && res.getData().getCouponInfoList().size() > 0) {
//            CouponInfoCancelVerifi cancelResult = res.getData().getCouponInfoList().stream().findFirst().orElse(new CouponInfoCancelVerifi());
//            if (cancelResult.getCode() == Code.Success.getCode()) {
//                return ResultBuilder.success();
//            }
//            return ResultBuilder.fail(Code.Failure.getCode(), cancelResult.getMsg());
//
//        }
//        return ResultBuilder.fail(Code.Failure.getCode(), "撤销核销失败");
//    }

//    /**
//     * 撤销核销列表导出
//     *
//     * @param param 导出参数
//     * @return 导出结果
//     */
//    @PostMapping("CancelListExport")
//    @Operation(summary = "撤销核销列表导出")
//    public Result cancelListExport(@RequestBody SelCancelRecordParam param,@RequestParam Long mallID) {
//        var currentUser = AuthContextUtil.getCurrentUser();
//        if (currentUser == null || currentUser.getId() <= 0 || mallID <= 0) {
//            return ResultBuilder.fail("查询条件错误");
//        }
//
//        String minute = search_minute;
//        if (!isInt(minute)) {
//            return ResultBuilder.fail("配置文件分钟设置错误,请联系管理员");
//        }
//
//        int _minute = Integer.parseInt(minute);
//        JSONObject conditions = new JSONObject();
//
//        // 拼接条件
//        conditions.put("MallID", mallID);
//
//        if (param.getName() != null && !param.getName().isEmpty()) {
//            conditions.put("Name", param.getName());
//        }
//        if (param.getVCode() != null && !param.getVCode().isEmpty()) {
//            conditions.put("VCode", param.getVCode());
//        }
//        if (param.getMobile() != null && !param.getMobile().isEmpty()) {
//            conditions.put("Mobile", param.getMobile());
//        }
//        if (param.getNickName() != null && !param.getNickName().isEmpty()) {
//            conditions.put("NickName", param.getNickName());
//        }
//        if (param.getOperatorName() != null && !param.getOperatorName().isEmpty()) {
//            conditions.put("OperatorName", param.getOperatorName());
//        }
//        if (param.getStartTime() != null && param.getEndTime() != null) {
//            java.util.Date startDate = java.util.Date.from(
//                    param.getStartTime().toLocalDate().atStartOfDay(java.time.ZoneId.systemDefault()).toInstant()
//            );
//            java.util.Date endDate = java.util.Date.from(
//                    param.getEndTime().toLocalDate().plusDays(1).atStartOfDay(java.time.ZoneId.systemDefault()).toInstant()
//            );
//            conditions.put("CreateTime", new JSONObject() {{ put("$gte", startDate); put("$lt", endDate); }});
//        }
//
//        // 查询条件是否在限定时间内再次查询
//        boolean flag = uetService.getByTimeSlot(currentUser.getId(), conditions.toJSONString(), _minute, ExportTaskType.CancelList);
//
//        if (flag) {
//            return ResultBuilder.success(_minute + "分钟内已下载过");
//        } else {
//            UserExportTask entity = new UserExportTask();
//            entity.setQueryString(conditions.toJSONString());
//            entity.setMallID(mallID);
//            entity.setUid(currentUser.getId());
//            entity.setExportTaskType(ExportTaskType.CancelList.getCode());
//            entity.setStatus(ExportTaskStatus.Queue.getCode());
//
//            uetService.taskInsert(entity);
//            return ResultBuilder.success("请等待一段时间后去下载页面下载");
//        }
//    }

    /**
     * 判断是否Int类型
     *
     * @param value 字符串值
     * @return 是否为整数
     */
    private boolean isInt(String value) {
        if (value == null || value.isEmpty()) {
            return false;
        }
        return java.util.regex.Pattern.matches("^[+-]?\\d*$", value);
    }
}
