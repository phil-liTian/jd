package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.ResultBuilder;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.groupbelong.GetRuleDistribPageView;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.groupbelong.OperatingBelongStoreView;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.groupbelong.RuleBelongListView;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.groupbelong.RuleDistribSaveView;
import com.jd.mallcoo.cardvoucher.mp.service.cms.CMSService;
import com.jd.mallcoo.cardvoucher.mp.service.group.GroupBelongService;
import com.jd.mallcoo.cardvoucher.mp.website.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.HashMap;
import java.util.Map;

/**
 * 集团券分配管理 Controller
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/GroupBelong/")
@Tag(name = "集团券分配管理")
@Deprecated
public class GroupBelongController extends BaseController {
//
//    @Autowired
//    private CMSService cmsService;
//
//    @Autowired
//    private GroupBelongService groupBelongService;

//    /**
//     * 集团券分配管理列表页面
//     *
//     * @return 页面基础数据
//     */
//    @GetMapping("List")
//    @Operation(summary = "集团券分配管理列表页面")
//    public Object list() {
//        return Result.success();
//    }

//    /**
//     * 集团券分配管理列表分页查询
//     *
//     * @param param 分页查询入参
//     * @return 分页结果
//     */
//    @GetMapping("ListView")
//    @Operation(summary = "集团券分配管理列表分页查询")
//    @CheckPermission(PermissionList.CV_GROUP_BELONG_LIST)
//    public Result<Map<String, Object>> listView(RuleBelongListView param) {
//        var data = groupBelongService.getBelongListPage(param);
//        Map<String, Object> map=new HashMap<>();
//        map.put("List",data);
//        map.put("PageIndex",param.getPageIndex());
//        map.put("PageSize",param.getPageSize());
//
//        return ResultBuilder.success(map);
//    }
//
//    /**
//     * 操作分配的券模板库存
//     *
//     * @param param 库存操作参数
//     * @return 操作结果
//     */
//    @PostMapping("OperatingBelongStore")
//    @Operation(summary = "操作分配的券模板库存")
//    @CheckPermission(PermissionList.CV_GROUP_BELONG_EDIT)
//    public Result operatingBelongStore(@RequestBody OperatingBelongStoreView param) {
//        var currentUser = AuthContextUtil.getCurrentUser();
//        Long userId = currentUser != null ? currentUser.getId() : 0L;
//        String userName = currentUser != null ? currentUser.getName() : "";
//        return groupBelongService.operatingBelongStore(param, userId, userName);
//    }

//    /**
//     * 集团券分配管理设置页面
//     *
//     * @return 页面基础数据
//     */
//    @GetMapping("Setting")
//    @Operation(summary = "集团券分配管理设置页面")
//    public Object setting() {
//        return Result.success();
//    }

//    /**
//     * 分配设置 - 接受分配商场分页列表
//     *
//     * @param param 查询参数
//     * @return 分页结果
//     */
//    @Operation(summary = "分配设置 - 接受分配商场分页列表")
//    @CheckPermission(PermissionList.CV_GROUP_BELONG_EDIT)
//    @RequestMapping(value = "RuleDistribView",method = {RequestMethod.GET,RequestMethod.POST})
//    public Result<Map<String,Object>> ruleDistribView(@RequestBody GetRuleDistribPageView param) {
//        var data = groupBelongService.getRuleDistribPage(param);
//
//        Map<String, Object> map=new HashMap<>();
//        map.put("List",data);
//        map.put("PageIndex",param.getPageIndex());
//        map.put("PageSize",param.getPageSize());
//
//        return ResultBuilder.success(map);
//    }
//
//    /**
//     * 保存分配
//     *
//     * @param param 保存参数
//     * @return 操作结果
//     */
//    @PostMapping("RuleDistribSave")
//    @Operation(summary = "保存分配")
//    @CheckPermission(PermissionList.CV_GROUP_BELONG_EDIT)
//    public Result ruleDistribSave(@RequestBody RuleDistribSaveView param) {
//        var currentUser = AuthContextUtil.getCurrentUser();
//        Long userId = currentUser != null ? currentUser.getId() : 0L;
//        String userName = currentUser != null ? currentUser.getName() : "";
//        return groupBelongService.ruleDistribSave(param, userId, userName);
//    }
}
