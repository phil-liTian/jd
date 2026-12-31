package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.jd.mallcoo.cardvoucher.common.utils.JsonUtils;
import com.jd.mallcoo.cardvoucher.common.utils.TimeUtil;
import com.jd.mallcoo.cardvoucher.contract.MPResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.ResultBuilder;
import com.jd.mallcoo.cardvoucher.contract.dto.api.couponsstatechange.model.CardVoucherPageModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.grouprule.GetCardVoucherPage;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.AddCardVoucherRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.sysfunction.SysfunctionResModel;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.cardvoucher.enums.Basic.BlevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.CreateLevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.LevelType;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CardVoucherRuleService;
import com.jd.mallcoo.cardvoucher.mp.service.cms.CMSService;
import com.jd.mallcoo.cardvoucher.mp.service.common.RuleHandle;
import com.jd.mallcoo.cardvoucher.mp.service.group.GroupRuleService;
import com.jd.mallcoo.cardvoucher.mp.website.config.WebConfig;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * 集团券模板Controller
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/GroupRule/")
@Tag(name = "集团券模板管理")
@Deprecated
public class GroupRuleController extends BaseController {

//    @Autowired
//    private CardVoucherRuleService cvrService;
//
//    @Autowired
//    private CMSService cmsService;
//
//    @Autowired
//    private GroupRuleService groupRuleService;
//
//    @Autowired
//    private WebConfig webConfig;

    /**
     * 券模板列表页面
     *
     * @return 页面基础数据
     */
//    @GetMapping("CardVoucherList")
//    @Operation(summary = "券模板列表页面")
//    public Result cardVoucherList() {
//        Map<String, Object> result = new HashMap<>();
//        result.put("title", "券模板管理");
//        result.put("isWXCoupon", false);
//        return Result.success(result);
//    }

//    /**
//     * 模板分页查询
//     *
//     * @param request 查询条件
//     * @return 分页结果
//     */
//    @PostMapping("CardVoucherPage")
//    @Operation(summary = "模板分页查询")
//    public MPResponse<List<CardVoucherPageModel>> cardVoucherPage(
//            @RequestBody GetCardVoucherPage request) {
//
//        CardVoucherRule cvr = request.getCvr();
//        int pageIndex = request.getPageIndex();
//        int pageSize = request.getPageSize();
//        boolean isPWDVer = request.isPWDVer();
//        boolean isThirdVCode = request.isThirdVCode();
//        boolean isStock = request.isStock();
//        LocalDateTime createTimeBegin = request.getCreateTimeBegin();
//        LocalDateTime createTimeEnd = request.getCreateTimeEnd();
//        LocalDateTime updateTimeBegin = request.getUpdateTimeBegin();
//        LocalDateTime updateTimeEnd = request.getUpdateTimeEnd();
//        cvr.setState(State.Normal.getCode());
//        // 给结束时间加上23:59:59
//        if (createTimeEnd != null) {
//            createTimeEnd = createTimeEnd.toLocalDate().atTime(23, 59, 59);
//        }
//        if (updateTimeEnd != null) {
//            updateTimeEnd = updateTimeEnd.toLocalDate().atTime(23, 59, 59);
//        }
//
//        var data = cvrService.getPageList3(
//                cvr,
//                createTimeBegin,
//                createTimeEnd,
//                null,
//                pageSize,
//                pageIndex,
//                0L,
//                isStock,
//                isPWDVer,
//                isThirdVCode,
//                BlevelType.Group.getCode(),
//                updateTimeBegin,
//                updateTimeEnd);
//        return data;
//    }
//
//    /**
//     * 券模板删除
//     *
//     * @param id 券模板ID
//     * @return 操作结果
//     */
//    @PostMapping("CardVoucherDelete")
//    @Operation(summary = "券模板删除")
//    public Result cardVoucherDelete(@RequestParam Long id, long mGroupID) {
//        var currentUser = AuthContextUtil.getCurrentUser();
//        Long userId = currentUser != null ? currentUser.getId() : 0L;
//        String userName = currentUser != null ? currentUser.getName() : "";
//        return cvrService.deleteGroupCouponRule(id, userId, userName, mGroupID);
//    }
//
//    /**
//     * 券模板复制
//     *
//     * @param id 卡券模板ID
//     * @return 操作结果
//     */
//    @PostMapping("CardVoucherCopy")
//    @Operation(summary = "券模板复制")
//    public Result cardVoucherCopy(@RequestParam Long id, long mGroupID) {
//        var currentUser = AuthContextUtil.getCurrentUser();
//        Long userId = currentUser != null ? currentUser.getId() : 0L;
//        String userName = currentUser != null ? currentUser.getName() : "";
//
//        // 获取选择的券模板数据
//        Result<CardVoucherRule> cvrResult = cvrService.getByCVRIDAndMallID(id, 0L, mGroupID, 0L);
//        if (cvrResult.getCode() != Code.Success.getCode()) {
//            return cvrResult;
//        }
//
//        CardVoucherRule cvr = cvrResult.getData();
//        cvr.setLevelType(LevelType.Group.getCode());
//        cvr.setCreateLevelType(CreateLevelType.OneSelf.getCode());
//
//        return cvrService.add(cvr, 2, userId, userName, null);
//    }
//
//    /**
//     * 操作券模板库存
//     *
//     * @param id         券模板ID
//     * @param groupID    集团ID
//     * @param storeCount 库存
//     * @return 操作结果
//     */
//    @PostMapping("OperatingCouponRuleStoreCount")
//    @Operation(summary = "操作券模板库存")
//    public Result operatingCouponRuleStoreCount(
//            @RequestParam Long id,
//            @RequestParam Long groupID,
//            @RequestParam int storeCount) {
//        var currentUser = AuthContextUtil.getCurrentUser();
//        Long userId = currentUser != null ? currentUser.getId() : 0L;
//        String userName = currentUser != null ? currentUser.getName() : "";
//
//        var cvr = cvrService.operatingStoreCount(id, storeCount, 0L, groupID, userId, userName);
//
//        Result result = new Result();
//        result.setCode(cvr == null ? Code.Failure.getCode() : Code.Success.getCode());
//        result.setMessage(cvr == null ? Code.Failure.getDesc() : Code.Success.getDesc());
//        return result;
//    }
//
//    /**
//     * 集团券模板查看页面
//     *
//     * @param cvrid    券模板ID
//     * @param cvTypeID 券类型ID
//     * @return 页面数据
//     */
//    @GetMapping("CardVoucherView")
//    @Operation(summary = "集团券模板查看页面")
//    public Result cardVoucherView(@RequestParam Long cvrid, @RequestParam int cvTypeID, long mGroupID) {
//        Map<String, Object> result = new HashMap<>();
//        result.put("title", "券管理");
//        result.put("KLHX", false);
//        result.put("Type", cvTypeID);
//        result.put("BSList", null);
//
//        var mallList = cmsService.getMallBaseInfoList(mGroupID, 0);
//        result.put("Mall", new com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.MallBaseInfoModel());
//        result.put("MallList", JsonUtil.serialize(mallList));
//
//        var shopList = cmsService.getShopVerifyAndHasPwd(mGroupID, 0);
//        result.put("ShopList", JsonUtil.serialize(shopList));
//
//        var rs = cvrService.getByCVRIDAndMallID(cvrid, 0L, mGroupID, 0L);
//        result.put("isPutIn", RuleHandle.isPutIn(rs.getData()));
//        result.put("CVRModel", rs.getData());
//        result.put("Data", JsonUtils.obj2String(rs));
//        result.put("isInfo", true);
//
//        return ResultBuilder.success(result);
//    }
//
//    /**
//     * 集团券模板编辑页面
//     *
//     * @param cvrid    券模板ID
//     * @param cvTypeID 券类型ID
//     * @return 页面数据
//     */
//    @GetMapping("CardVoucherEdit")
//    @Operation(summary = "集团券模板编辑页面")
//    public Result cardVoucherEdit(@RequestParam Long cvrid, @RequestParam int cvTypeID, @RequestParam long mGroupID) {
//        Map<String, Object> result = new HashMap<>();
//        result.put("title", "券管理");
//        result.put("KLHX", false);
//        result.put("Type", cvTypeID);
//        result.put("BSList", null);
//
//        var mallList = cmsService.getMallBaseInfoList(mGroupID, 0);
//        result.put("Mall", new com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.MallBaseInfoModel());
//        result.put("MallList", JsonUtils.obj2String(mallList));
//
//        var shopList = cmsService.getShopVerifyAndHasPwd(mGroupID, 0);
//        result.put("ShopList", JsonUtils.obj2String(shopList));
//        result.put("Data", null);
//
//        // 判断是新增还是修改
//        if (cvrid > 0) {
//            var rs = cvrService.getByCVRIDAndMallID(cvrid, 0L, mGroupID, 0L);
//            result.put("isPutIn", RuleHandle.isPutIn(rs.getData()));
//            result.put("CVRModel", rs.getData());
//            result.put("Data", JsonUtils.obj2String(rs));
//        }
//
//        return ResultBuilder.success(result);
//    }
//
//    /**
//     * 券模板新增
//     *
//     * @param request             卡券模板信息实体
//     * @return 操作结果
//     */
//    @PostMapping("CardVoucherAdd")
//    @Operation(summary = "券模板新增")
//    public Result cardVoucherAdd(
//            @RequestBody AddCardVoucherRequest request) {
//        var currentUser = AuthContextUtil.getCurrentUser();
//        Long userId = currentUser != null ? currentUser.getId() : 0L;
//        String userName = currentUser != null ? currentUser.getName() : "";
//        CardVoucherRule cvr = request.getCvr();
//        SysfunctionResModel sysResInfo = request.getSysResInfo();
//        boolean isJoinShopApply=request.isJoinShopApply();
//        // XSS验证
//        if (!RuleHandle.xssValidate(cvr)) {
//            return ResultBuilder.fail("提交失败，请勿输入html标签或JS脚本！");
//        }
//
//        cvr.setLevelType(LevelType.Group.getCode());
//        cvr.setCreateLevelType(CreateLevelType.OneSelf.getCode());
//
//        return cvrService.add(cvr, 2, userId, userName, sysResInfo);
//    }
//
//    /**
//     * 券模板修改
//     *
//     * @param request             卡券模板信息实体
//     * @return 操作结果
//     */
//    @PostMapping("CardVoucherModify")
//    @Operation(summary = "券模板修改")
//    public Result cardVoucherModify(
//            @RequestBody AddCardVoucherRequest request) {
//        var currentUser = AuthContextUtil.getCurrentUser();
//        Long userId = currentUser != null ? currentUser.getId() : 0L;
//        String userName = currentUser != null ? currentUser.getName() : "";
//        CardVoucherRule cvr = request.getCvr();
//        SysfunctionResModel sysResInfo = request.getSysResInfo();
//        boolean isJoinShopApply=request.isJoinShopApply();
//        // XSS验证
//        if (!RuleHandle.xssValidate(cvr)) {
//            return ResultBuilder.fail("提交失败，请勿输入html标签或JS脚本！");
//        }
//
//        //  WebConfig.Max_GroupRule_Edit_JoinMall_SendCoupon_Count
//        int maxCount = Integer.valueOf(webConfig.getMaxGroupRuleEditJoinMallSendCouponCount());
//        return cvrService.groupModify(cvr, isJoinShopApply, userId, userName, maxCount, sysResInfo);
//    }
//
//    /**
//     * 获取券模板对应的已发券数量
//     *
//     * @param cvrid 券模板ID
//     * @return 已发券数量
//     */
//    @PostMapping("IsJoinMallCanUpdate")
//    @Operation(summary = "获取券模板对应的已发券数量")
//    public Result isJoinMallCanUpdate(@RequestParam Long cvrid, long mGroupID) {
//        //  WebConfig.Max_GroupRule_Edit_JoinMall_SendCoupon_Count
//        int maxCount = Integer.valueOf(webConfig.getMaxGroupRuleEditJoinMallSendCouponCount());
//        ;
//        return groupRuleService.isJoinMallCanUpdate(mGroupID, cvrid, maxCount);
//    }
}
