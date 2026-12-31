package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.jd.mallcoo.cardvoucher.contract.dto.*;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInCouponRule;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInInfoTRuleInfo;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.SendCoupon.MPPutInState;
import com.jd.mallcoo.cardvoucher.enums.SendCoupon.MpPutInCouponType;
import com.jd.mallcoo.cardvoucher.enums.SendCoupon.MpSendCouponObject;
import com.jd.mallcoo.cardvoucher.mp.business.DataPermissionType;
import com.jd.mallcoo.cardvoucher.mp.business.PrivacyDataBusiness;
import com.jd.mallcoo.cardvoucher.mp.service.sendcoupon.MPPutInCouponService;
import com.jd.mallcoo.cardvoucher.mp.service.sendcoupon.MPPutInInfoTRuleInfoService;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CardVoucherRuleService;
import com.jd.mallcoo.cardvoucher.mp.service.basic.UserExportTaskService;
import com.jd.mallcoo.cardvoucher.mp.website.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.*;

@RestController
@RequestMapping("/MPPutInCoupon/")
@Tag(name = "后台发券管理")
@Deprecated
public class MPPutInCouponController extends BaseController {

//    @Autowired
//    private MPPutInCouponService mppicService;
//
//    @Autowired
//    private MPPutInInfoTRuleInfoService mpInfoService;
//
//    @Autowired
//    private CardVoucherRuleService cvrService;
//
//    @Autowired
//    private UserExportTaskService uetService;

//    @GetMapping("Index")
//    @Operation(summary = "后台券发放模板列表页面")
//    public Result index(@RequestParam(defaultValue = "0") int mppicrID) {
//        return Result.success();
//    }

//    @GetMapping("Edit")
//    @Operation(summary = "后台发券编辑页面")
//    public Result edit(
//            @RequestParam String code,
//            @RequestParam(defaultValue = "MP") int type,
//            @RequestParam(defaultValue = "0") long mppicrID,
//            @RequestParam long mallID,
//            @RequestParam(defaultValue = "") String name) {
//
//        Map<String, Object> result = new HashMap<>();
//        result.put("thirdType", CommonEnum.getEnum( type,MpPutInCouponType.class));
//        var currentUser = AuthContextUtil.getCurrentUser();
//        if (mppicrID == 0) {
//            result.put("title", "新增后台发券");
//
//            if (type == MpPutInCouponType.BI.getCode() || type == MpPutInCouponType.Marketing.getCode()) {
//                MPPutInCouponRule mppicr = new MPPutInCouponRule();
//                mppicr.setCreateID(currentUser != null ? currentUser.getId() : 0L);
//                mppicr.setCreateName(currentUser != null ? currentUser.getRealName() : "");
//                mppicr.setIsRightAway(true);
//                mppicr.setMallID(mallID);
//                mppicr.setPutInObject(MpSendCouponObject.Custom.getCode());
//                mppicr.setPutInState(MPPutInState.Lock.getCode());
//                mppicr.setThirdCode(code);
//                mppicr.setThirdType(type);
//                mppicr.setCreateTime(LocalDateTime.now());
//                mppicr.setUpdateTime(LocalDateTime.now());
//                mppicr.setUpdateID(currentUser != null ? currentUser.getId() : 0L);
//                mppicr.setUpdateName(currentUser != null ? currentUser.getRealName() : "");
//
//                if (type == MpPutInCouponType.Marketing.getCode()) {
//                    mppicr.setTitle(name);
//                }
//
//                // getMPPutInForThird removed from MPPutInCouponService; V1 edit path stubbed for compile
//                // var mppicResult = mppicService.getMPPutInForThird(mppicr);
//                result.put("mpTitle", mppicr.getTitle() != null ? mppicr.getTitle() : "");
//                result.put("mpPutInCouponRuleID", 0L);
//                result.put("mpPutInCouponInfoCount", 0);
//                result.put("desc", "该入口已下线，请使用 V2 后台发券");
//                result.put("state", 0);
//            }
//        } else {
//            result.put("title", "修改后台发券");
//        }
//
//        return ResultBuilder.success(result);
//    }

//    @GetMapping("InfoList")
//    @Operation(summary = "后台发券详情页面")
//    public Result infoList(@RequestParam Long mallId, @RequestParam Long mppicrID) {
//        Map<String, Object> result = new HashMap<>();
//        result.put("title", "后台发券详情");
//        result.put("mallID", mallId);
//        result.put("mppicrID", mppicrID);
//        return Result.success(result);
//    }
//
//    @PostMapping("GetMPPutInCouponRulePageList")
//    @Operation(summary = "后台发券模板分页查询")
//    @CheckPermission(PermissionList.CV_MPPUTIN_COUPON_LIST)
//    public MPResponse<List<MPPutInCouponRule>> getMPPutInCouponRulePageList(
//            @RequestBody GetMPPutInCouponRulePageListParam param) {
//        MPPutInCouponRule mppicr = new MPPutInCouponRule();
//        mppicr.setMallID(param.getMallID());
//        mppicr.setTitle(param.getTitle() != null ? param.getTitle().trim() : null);
//        mppicr.setPutInState(param.getPutInState());
//        mppicr.setThirdType(param.getThirdType());
//
//        MPResponse<List<MPPutInCouponRule>> result = mppicService.getMPPutInCouponRulePageList(
//                mppicr, LocalDateTime.MIN, LocalDateTime.MIN,
//                param.getCouponName() != null ? param.getCouponName().trim() : null,
//                param.getCouponRuleNo() != null ? param.getCouponRuleNo().trim() : null,
//                param.getPutInTimeEnd_Begin(), param.getPutInTimeEnd_End(),
//                param.getPageSize(), param.getPageIndex());
//
//        result.setPage(new Pager().getJumperForAjax(param.getPageIndex(), param.getPageSize(),
//                result.getCount(), "Index.PageSelect({0})"));
//        return result;
//    }
//
//    @PostMapping("GetCouponCountByMPPICR")
//    @Operation(summary = "获取后台发券任务将要发放的券数量")
//    @CheckPermission(PermissionList.CV_MPPUTIN_COUPON_EDIT)
//    public MPResponse<Integer> getCouponCountByMPPICR(
//            @RequestBody GetCouponCountByMPPICRParam request) {
//        return mppicService.getCouponCountByMPPICR(request);
//    }
//
//    @PostMapping("JoinQueue")
//    @Operation(summary = "把任务加入开始投放的队列")
//    @CheckPermission(PermissionList.CV_MPPUTIN_COUPON_EDIT)
//    public MPResponse joinQueue(@RequestBody JoinQueueParam param) {
//        return mppicService.joinQueue(param.getMPPICRID(), identity.getCMSUser().getID(),
//                identity.getCMSUser().getName(), param.getMallID());
//    }
//
//    @PostMapping("GetByMPPutInCouponInfoPageList")
//    @Operation(summary = "后台发券详情集合分页查询")
//    @CheckPermission(PermissionList.CV_MPPUTIN_COUPON_EDIT)
//    public MPResponse<List<MPPutInCouponInfo>> getByMPPutInCouponInfoPageList(
//            @RequestBody GetByMPPutInCouponInfoPageListParam param) {
//        MPPutInCouponInfo mppici = new MPPutInCouponInfo();
//        mppici.setMallID(param.getMallID());
//        mppici.setMPPutInCouponRuleID(param.getMPPICRID());
//
//        MPResponse<List<MPPutInCouponInfo>> result = mppicService.getByMPPutInCouponInfoPageList(
//                mppici, param.getPageSize(), param.getPageIndex());
//        result.setPage(new Pager().getJumperForAjax(param.getPageIndex(), param.getPageSize(),
//                result.getCount(), "Edit.UserInfo_PageSelect({0})"));
//        return result;
//    }
//
//    @PostMapping("DeleteMPPutInCouponInfoByID")
//    @Operation(summary = "删除单个投放用户信息")
//    @CheckPermission(PermissionList.CV_MPPUTIN_COUPON_EDIT)
//    public MPResponse deleteMPPutInCouponInfoByID(
//            @RequestBody DeleteMPPutInCouponInfoByIDParam param) {
//        return mppicService.deleteMPPutInCouponInfoByID(param.getMPPICRID(), param.getUserID(),
//                param.getPhoneNumber(), param.getCardNumber(), param.getMallID(),
//                identity.getCMSUser().getID(), identity.getCMSUser().getName());
//    }
//
//    @PostMapping("DeleteMPPutInCouponInfoAll")
//    @Operation(summary = "删除所有后台发券模板下的投放用户信息")
//    @CheckPermission(PermissionList.CV_MPPUTIN_COUPON_EDIT)
//    public MPResponse deleteMPPutInCouponInfoAll(
//            @RequestBody DeleteMPPutInCouponInfoAllParam param) {
//        return mppicService.deleteMPPutInCouponInfoAll(param.getMPPICRID(), param.getMallID(),
//                param.getTitle(), identity.getCMSUser().getID(), identity.getCMSUser().getName());
//    }
//
//    @PostMapping("SaveMPPutInCoupon")
//    @Operation(summary = "保存后台发券模板信息")
//    @CheckPermission(PermissionList.CV_MPPUTIN_COUPON_EDIT)
//    public MPResponse<List<SaveMPPutInCouponModel>> saveMPPutInCoupon(
//            @RequestBody SaveMPPutInCouponParam param) {
//        param.setTitle(FieldHandle.xssReplace(param.getTitle()));
//
//        MPResponse<List<SaveMPPutInCouponModel>> result = new MPResponse<>();
//
//        if (param.getPutInInfoList() == null || param.getPutInInfoList().isEmpty()) {
//            result.setCount(param.getMPPICRID());
//            result.setCode(Code.PutInCouponNotEmpty);
//            result.setMessage(result.getCode().getDescription());
//            return result;
//        }
//
//        for (var item : param.getPutInInfoList()) {
//            if (item.getEPMaxGet() > 100) {
//                result.setCount(param.getMPPICRID());
//                result.setCode(Code.UpdateEPGetFailure);
//                result.setMessage("每人领取量超出限制[100]");
//                return result;
//            }
//        }
//
//        result.setCount(param.getMPPICRID());
//        result.setCode(Code.Success);
//        result.setMessage(result.getCode().getDescription());
//        return result;
//    }
//
//    @PostMapping("QuitMPPutInCoupon")
//    @Operation(summary = "删除后台发券模板信息")
//    @CheckPermission(PermissionList.CV_MPPUTIN_COUPON_EDIT)
//    public MPResponse quitMPPutInCoupon(
//            @RequestBody DeleteCouponRulePutInParam param) {
//        return mppicService.deleteMPPutInCouponRule(param.getMPPICRID(), param.getMallID());
//    }
//
//    @PostMapping("DeleteCouponRulePutIn")
//    @Operation(summary = "删除单个券模板投放数据")
//    @CheckPermission(PermissionList.CV_MPPUTIN_COUPON_EDIT)
//    public MPResponse deleteCouponRulePutIn(
//            @RequestBody DeleteCouponRulePutInParam param) {
//        return mppicService.deleteCouponRulePutIn(param.getMPPICRID(), param.getPICMID(),
//                param.getMallID(), identity.getCMSUser().getID(), identity.getCMSUser().getName());
//    }
//
//    @PostMapping("GetMPPutInCouponRule")
//    @Operation(summary = "查询单条后台发券模板")
//    @CheckPermission(PermissionList.CV_MPPUTIN_COUPON_EDIT)
//    public MPResponse<GetMPPutInCouponRuleModel> getMPPutInCouponRule(
//            @RequestBody GetMPPutInCouponRuleParam param) {
//        return mppicService.getMPPutInCouponRule(param.getMPPICRID());
//    }
//
//    @PostMapping("Export")
//    @Operation(summary = "导出发券详情")
//    @CheckPermission(PermissionList.CV_MPPUTIN_COUPON_LIST)
//    public MPResponse export(@RequestBody ExportMPPutInCouponParam param) {
//        if (identity.getCMSUser() == null || identity.getCMSUser().getID() <= 0 || param.getMallID() <= 0) {
//            return new MPResponse(Code.Failure, "查询条件错误");
//        }
//
//        String minute = "5";
//        if (!isInt(minute)) {
//            return new MPResponse(Code.Failure, "配置文件分钟设置错误,请联系管理员");
//        }
//
//        int _minute = Integer.parseInt(minute);
//        Document conditions = new Document();
//        conditions.put("MallID", param.getMallID());
//        conditions.put("MPPICRID", param.getMPPICRID());
//
//        if (param.getUserID() != null && param.getUserID() > 0) {
//            conditions.put("UserID", param.getUserID());
//        }
//        if (param.getUserCard() != null && !param.getUserCard().isEmpty()) {
//            conditions.put("CardNumber", param.getUserCard());
//        }
//        if (param.getUserPhone() != null && !param.getUserPhone().isEmpty()) {
//            conditions.put("PhoneNumber", param.getUserPhone());
//        }
//        if (param.getIsException() != null) {
//            conditions.put("IsEnable", param.getIsException());
//        }
//        if (param.getSendStatus() != null) {
//            conditions.put("IsSuccess", param.getSendStatus());
//        }
//
//        boolean flag = uetService.getByTimeSlot(identity.getCMSUser().getID(),
//                conditions.toJson(), _minute, ExportTaskType.MP_PUT_IN_COUPON_LIST);
//
//        if (flag) {
//            return new MPResponse(Code.Success, _minute + "分钟内已下载过");
//        } else {
//            UserExportTask entity = new UserExportTask();
//            entity.setQueryString(conditions.toJson());
//            entity.setMallID(param.getMallID());
//            entity.setUid(identity.getCMSUser().getID());
//            entity.setExportTaskType(ExportTaskType.MP_PUT_IN_COUPON_LIST);
//            entity.setStatus(ExportTaskStatus.Queue);
//            uetService.taskInsert(entity);
//            return new MPResponse(Code.Success, "请等待一段时间后去下载页面下载");
//        }
//    }
//
//    @PostMapping("GetCouponRuleState")
//    @Operation(summary = "得到卡券模板的状态")
//    @CheckPermission(PermissionList.CV_THIRD_PARTY_VCODE_LIST)
//    public MPResponse<Integer> getCouponRuleState(
//            @RequestBody GetCouponRuleStateParam param) {
//        return cvrService.getCouponRuleState(param);
//    }

//    @GetMapping("InfoListView")
//    @Operation(summary = "查询详细信息分页")
//    @CheckPermission(PermissionList.CV_MP_PUT_IN_COUPON_LIST)
//    public Result<Map<String,Object>> infoListView(
//            @RequestParam Long mid,
//            @RequestParam Long mpputRuleID,
//            @RequestParam(required = false) Long userId,
//            @RequestParam(required = false) String userCard,
//            @RequestParam(required = false) String userPhone,
//            @RequestParam(required = false) Boolean isExcptionUser,
//            @RequestParam(required = false) Boolean sendStatus,
//            @RequestParam String jsFunc,
//            @RequestParam(defaultValue = "1") int pageIndex,
//            @RequestParam(defaultValue = "10") int pageSize) {
//        var currentUser = AuthContextUtil.getCurrentUser();
//        var tupleItem = mpInfoService.getList(mid, mpputRuleID, userId, userCard, userPhone,
//                isExcptionUser, sendStatus, pageIndex, pageSize);
//        if (tupleItem.getList() != null && tupleItem.getList().size() > 0)
//        {
//            for (MPPutInInfoTRuleInfo item : tupleItem.getList())
//            {
//                item.setPhoneNumber(PrivacyDataBusiness.replaceMobile(currentUser, item.getPhoneNumber(), DataPermissionType.QUERY));
//            }
//        }
//        Map<String, Object> map=new HashMap<>();
//        map.put("List",tupleItem);
//        map.put("PageIndex",pageIndex);
//        map.put("PageSize",pageSize);
//
//
//        return ResultBuilder.success(map);
//    }

//    private boolean isInt(String value) {
//        return value != null && value.matches("^[+-]?\\d*$");
//    }
}