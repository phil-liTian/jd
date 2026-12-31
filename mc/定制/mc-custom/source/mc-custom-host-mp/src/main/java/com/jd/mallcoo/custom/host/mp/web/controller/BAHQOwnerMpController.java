package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.contract.Pager;
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.request.bahq.*;
import com.jd.mallcoo.custom.mp.contract.response.bahq.OwnerVerifyRecordResponse;
import com.jd.mallcoo.custom.mpcore.service.custom.BAHQOwnerService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;


@RestController
@RequestMapping("/BAHQOwner")
@Api(tags = "宝安华强广场后台接口")
public class BAHQOwnerMpController extends BaseController{

    @Autowired
    private BAHQOwnerService bahqOwnerService;

    // ======================= 小区楼栋数据预制相关操作 ↓↓↓ =========================

    @ApiOperation("全量覆盖性初始化小区楼栋信息配置，删除商场相关的所有小区楼栋信息配置，重新导入")
    @PostMapping(value = "/fullInitCommunityBuilding", consumes = "multipart/form-data")
    public BizResult<String> fullInitCommunityBuilding(@ModelAttribute ImportCommunityBuildingRequest request){
        return getResult(x -> bahqOwnerService.fullInitCommunityBuilding(x), request);
    }

    @ApiOperation("增量覆盖小区楼栋信息配置，以商场+小区+楼栋编码为唯一标识，如果存在则覆盖，不存在则新增")
    @PostMapping(value = "/appendCommunityBuilding", consumes = "multipart/form-data")
    public BizResult<String> appendCommunityBuilding(@ModelAttribute ImportCommunityBuildingRequest request){
        return getResult(x -> bahqOwnerService.appendCommunityBuilding(x), request);
    }

    @ApiOperation("修改单条小区楼栋信息配置")
    @RequestMapping(value = "/updateOneCommunityBuilding", method = RequestMethod.POST)
    public BizResult<Boolean> updateOneCommunityBuilding(@RequestBody CommunityBuildingRequest request){
        return getResult(x -> bahqOwnerService.updateOneCommunityBuilding(x), request);
    }

    @ApiOperation("删除单条小区楼栋信息配置")
    @RequestMapping(value = "/delOneCommunityBuilding", method = RequestMethod.POST)
    public BizResult<Boolean> delOneCommunityBuilding(@RequestBody IDRequest request){
        return getResult(x -> bahqOwnerService.delOneCommunityBuilding(x), request);
    }

    // ======================= 小区楼栋数据预制相关操作 ↑↑↑ =========================


    // ======================= 业主认证记录后台相关操作 ↓↓↓ =========================
    @ApiOperation("分页查询认证提交记录列表")
    @RequestMapping(value = "/queryOwnerVerifyRecord", method = RequestMethod.POST)
    @CheckPermission(PermissionList.BAHQ_OWNER_MP)
    public BizResult<Pager<OwnerVerifyRecordResponse>> queryOwnerVerifyRecord(@RequestBody OwnerVerifyRecordRequest request){
        return getResult(x -> bahqOwnerService.queryOwnerVerifyRecord(x), request);
    }

    @ApiOperation("单条认证记录详情")
    @RequestMapping(value = "/getOwnerVerifyRecordDetail", method = RequestMethod.POST)
    @CheckPermission(PermissionList.BAHQ_OWNER_MP)
    public BizResult<OwnerVerifyRecordResponse> getOwnerVerifyRecordDetail(@RequestBody IDRequest request){
        return getResult(x -> bahqOwnerService.getOwnerVerifyRecordDetail(x), request);
    }

    @ApiOperation("单条认证记录审核通过")
    @RequestMapping(value = "/approvalOwnerVerifyRecord", method = RequestMethod.POST)
    @CheckPermission(PermissionList.BAHQ_OWNER_MP)
    public BizResult<Boolean> approvalOwnerVerifyRecord(@RequestBody ApprovalRequest request){
        return getResult(x -> bahqOwnerService.approvalOwnerVerifyRecord(x), request);
    }

    @ApiOperation("单条认证记录审核驳回")
    @RequestMapping(value = "/rejectOwnerVerifyRecord", method = RequestMethod.POST)
    @CheckPermission(PermissionList.BAHQ_OWNER_MP)
    public BizResult<Boolean> rejectOwnerVerifyRecord(@RequestBody ApprovalRequest request){
        return getResult(x -> bahqOwnerService.rejectOwnerVerifyRecord(x), request);
    }

    // 删除认证记录
    @ApiOperation("单条认证记录删除")
    @RequestMapping(value = "/delOwnerVerifyRecord", method = RequestMethod.POST)
    @CheckPermission(PermissionList.BAHQ_OWNER_MP)
    public BizResult<Boolean> delOwnerVerifyRecord(@RequestBody IDRequest request){
        return getResult(x -> bahqOwnerService.delOwnerVerifyRecord(x), request);
    }

    @ApiOperation("认证记录导出")
    @RequestMapping(value = "/exportOwnerVerifyRecord", method = RequestMethod.POST)
    @CheckPermission(PermissionList.BAHQ_OWNER_MP)
    public BizResult<Void> exportOwnerVerifyRecord(@RequestBody OwnerVerifyRecordRequest request){
        return getResult(x -> bahqOwnerService.exportOwnerVerifyRecord(x), request);
    }

    // ======================= 业主认证记录后台相关操作 ↑↑↑ =========================

}
