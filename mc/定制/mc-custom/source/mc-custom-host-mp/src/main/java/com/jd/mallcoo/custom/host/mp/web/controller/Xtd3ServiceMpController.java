package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3service.Xtd3ServiceCategoryRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3service.Xtd3ServiceItemQueryRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3service.Xtd3ServiceItemRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3service.Xtd3ServiceSortRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3service.Xtd3ServiceStatusRequest;
import com.jd.mallcoo.custom.mp.contract.response.xtd3service.Xtd3ServiceCategoryResponse;
import com.jd.mallcoo.custom.mp.contract.response.xtd3service.Xtd3ServiceItemDetailResponse;
import com.jd.mallcoo.custom.mp.contract.response.xtd3service.Xtd3ServiceItemPageResponse;
import com.jd.mallcoo.custom.mpcore.service.custom.Xtd3ServiceMpService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RestController;

/**
 * 新天地V3 服务管理 — 管理后台接口
 */
@RestController
@Api(tags = "新天地V3 服务管理后台接口")
public class Xtd3ServiceMpController extends BaseController {

    @Autowired
    private Xtd3ServiceMpService xtd3ServiceMpService;

    // ========== 服务分类 ==========

    @ApiOperation("服务分类列表")
    @PostMapping("/Xtd3Service/GetCategoryList")
    @CheckPermission(PermissionList.XTD3_SERVICE_VIEW)
    public BizResult<Xtd3ServiceCategoryResponse> getCategoryList(@RequestBody IdRequest request) {
        return getResult(x -> xtd3ServiceMpService.getCategoryList(x), request);
    }

    @ApiOperation("新建/编辑服务分类")
    @PostMapping("/Xtd3Service/SaveCategory")
    @CheckPermission(PermissionList.XTD3_SERVICE_MANAGE)
    public BizResult<Boolean> saveCategory(@RequestBody Xtd3ServiceCategoryRequest request) {
        return getResult(x -> xtd3ServiceMpService.saveCategory(x), request);
    }

    @ApiOperation("删除服务分类")
    @PostMapping("/Xtd3Service/DeleteCategory")
    @CheckPermission(PermissionList.XTD3_SERVICE_MANAGE)
    public BizResult<Boolean> deleteCategory(@RequestBody IdRequest request) {
        return getResult(x -> xtd3ServiceMpService.deleteCategory(x), request);
    }

    @ApiOperation("切换分类启用/禁用")
    @PostMapping("/Xtd3Service/ChangeCategoryStatus")
    @CheckPermission(PermissionList.XTD3_SERVICE_MANAGE)
    public BizResult<Boolean> changeCategoryStatus(@RequestBody Xtd3ServiceStatusRequest request) {
        return getResult(x -> xtd3ServiceMpService.changeCategoryStatus(x), request);
    }

    @ApiOperation("切换分类置顶")
    @PostMapping("/Xtd3Service/ChangeCategoryTop")
    @CheckPermission(PermissionList.XTD3_SERVICE_MANAGE)
    public BizResult<Boolean> changeCategoryTop(@RequestBody Xtd3ServiceStatusRequest request) {
        return getResult(x -> xtd3ServiceMpService.changeCategoryTop(x), request);
    }

    @ApiOperation("拖拽排序分类")
    @PostMapping("/Xtd3Service/SortCategory")
    @CheckPermission(PermissionList.XTD3_SERVICE_MANAGE)
    public BizResult<Boolean> sortCategory(@RequestBody Xtd3ServiceSortRequest request) {
        return getResult(x -> xtd3ServiceMpService.sortCategory(x), request);
    }

    // ========== 服务项 ==========

    @ApiOperation("服务项分页查询")
    @PostMapping("/Xtd3Service/GetItemList")
    @CheckPermission(PermissionList.XTD3_SERVICE_VIEW)
    public BizResult<Xtd3ServiceItemPageResponse> getItemList(@RequestBody Xtd3ServiceItemQueryRequest request) {
        return getResult(x -> xtd3ServiceMpService.getItemList(x), request);
    }

    @ApiOperation("服务项详情")
    @PostMapping("/Xtd3Service/GetItemDetail")
    @CheckPermission(PermissionList.XTD3_SERVICE_VIEW)
    public BizResult<Xtd3ServiceItemDetailResponse> getItemDetail(@RequestBody IdRequest request) {
        return getResult(x -> xtd3ServiceMpService.getItemDetail(x), request);
    }

    @ApiOperation("新建/编辑服务项")
    @PostMapping("/Xtd3Service/SaveItem")
    @CheckPermission(PermissionList.XTD3_SERVICE_MANAGE)
    public BizResult<Boolean> saveItem(@RequestBody Xtd3ServiceItemRequest request) {
        return getResult(x -> xtd3ServiceMpService.saveItem(x), request);
    }

    @ApiOperation("删除服务项")
    @PostMapping("/Xtd3Service/DeleteItem")
    @CheckPermission(PermissionList.XTD3_SERVICE_MANAGE)
    public BizResult<Boolean> deleteItem(@RequestBody IdRequest request) {
        return getResult(x -> xtd3ServiceMpService.deleteItem(x), request);
    }

    @ApiOperation("切换服务项启用/禁用")
    @PostMapping("/Xtd3Service/ChangeItemStatus")
    @CheckPermission(PermissionList.XTD3_SERVICE_MANAGE)
    public BizResult<Boolean> changeItemStatus(@RequestBody Xtd3ServiceStatusRequest request) {
        return getResult(x -> xtd3ServiceMpService.changeItemStatus(x), request);
    }

    @ApiOperation("拖拽排序服务项")
    @PostMapping("/Xtd3Service/SortItem")
    @CheckPermission(PermissionList.XTD3_SERVICE_MANAGE)
    public BizResult<Boolean> sortItem(@RequestBody Xtd3ServiceSortRequest request) {
        return getResult(x -> xtd3ServiceMpService.sortItem(x), request);
    }
}
