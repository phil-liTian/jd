package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3community.Xtd3CommunityBuildingImportRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3community.Xtd3CommunityConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3community.Xtd3CommunitySortRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3community.Xtd3CommunityStatusRequest;
import com.jd.mallcoo.custom.mp.contract.response.xtd3community.Xtd3CommunityBuildingListResponse;
import com.jd.mallcoo.custom.mp.contract.response.xtd3community.Xtd3CommunityConfigListResponse;
import com.jd.mallcoo.custom.mpcore.service.custom.Xtd3CommunityConfigMpService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RestController;

/**
 * 新天地V3 社区认证页配置 — 管理后台接口
 *
 * 复用 XTD3ServiceView（查看）/ XTD3ServiceManage（管理）权限点
 */
@RestController
@Api(tags = "新天地V3 社区认证页配置后台接口")
public class Xtd3CommunityConfigMpController extends BaseController {

    @Autowired
    private Xtd3CommunityConfigMpService xtd3CommunityConfigMpService;

    // ========== 配置卡片 ==========

    @ApiOperation("配置卡片列表")
    @PostMapping("/Xtd3CommunityConfig/GetList")
    @CheckPermission(PermissionList.XTD3_SERVICE_VIEW)
    public BizResult<Xtd3CommunityConfigListResponse> getList(@RequestBody IdRequest request) {
        return getResult(x -> xtd3CommunityConfigMpService.getConfigList(x), request);
    }

    @ApiOperation("新建/编辑配置卡片")
    @PostMapping("/Xtd3CommunityConfig/Save")
    @CheckPermission(PermissionList.XTD3_SERVICE_MANAGE)
    public BizResult<Boolean> save(@RequestBody Xtd3CommunityConfigRequest request) {
        return getResult(x -> xtd3CommunityConfigMpService.saveConfig(x), request);
    }

    @ApiOperation("删除配置卡片")
    @PostMapping("/Xtd3CommunityConfig/Delete")
    @CheckPermission(PermissionList.XTD3_SERVICE_MANAGE)
    public BizResult<Boolean> delete(@RequestBody IdRequest request) {
        return getResult(x -> xtd3CommunityConfigMpService.deleteConfig(x), request);
    }

    @ApiOperation("切换配置卡片启停")
    @PostMapping("/Xtd3CommunityConfig/ChangeStatus")
    @CheckPermission(PermissionList.XTD3_SERVICE_MANAGE)
    public BizResult<Boolean> changeStatus(@RequestBody Xtd3CommunityStatusRequest request) {
        return getResult(x -> xtd3CommunityConfigMpService.changeConfigStatus(x), request);
    }

    @ApiOperation("拖拽排序配置卡片")
    @PostMapping("/Xtd3CommunityConfig/Sort")
    @CheckPermission(PermissionList.XTD3_SERVICE_MANAGE)
    public BizResult<Boolean> sort(@RequestBody Xtd3CommunitySortRequest request) {
        return getResult(x -> xtd3CommunityConfigMpService.sortConfig(x), request);
    }

    // ========== 楼宇 ==========

    @ApiOperation("楼宇列表")
    @PostMapping("/Xtd3CommunityConfig/GetBuildingList")
    @CheckPermission(PermissionList.XTD3_SERVICE_VIEW)
    public BizResult<Xtd3CommunityBuildingListResponse> getBuildingList(@RequestBody IdRequest request) {
        return getResult(x -> xtd3CommunityConfigMpService.getBuildingList(x), request);
    }

    @ApiOperation("导入楼宇（覆盖式）")
    @PostMapping("/Xtd3CommunityConfig/ImportBuildings")
    @CheckPermission(PermissionList.XTD3_SERVICE_MANAGE)
    public BizResult<Boolean> importBuildings(@RequestBody Xtd3CommunityBuildingImportRequest request) {
        return getResult(x -> xtd3CommunityConfigMpService.importBuildings(x), request);
    }

    @ApiOperation("删除楼宇")
    @PostMapping("/Xtd3CommunityConfig/DeleteBuilding")
    @CheckPermission(PermissionList.XTD3_SERVICE_MANAGE)
    public BizResult<Boolean> deleteBuilding(@RequestBody IdRequest request) {
        return getResult(x -> xtd3CommunityConfigMpService.deleteBuilding(x), request);
    }
}
