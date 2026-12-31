package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.request.xtd3.*;
import com.jd.mallcoo.custom.mp.contract.response.xtd3.*;
import com.jd.mallcoo.custom.mpcore.service.custom.XTD3MpService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RestController;

/**
 * 新天地V3 会员权益管理后台接口
 */
@RestController
@Api(tags = "新天地V3 会员权益管理后台接口")
public class XTD3MpController extends BaseController {

    @Autowired
    private XTD3MpService xtd3MpService;

    // ============ 权益分类 ============

    @ApiOperation("分类列表")
    @PostMapping("/Xtd3RightsCategory/QueryList")
    @CheckPermission(PermissionList.XTD3_RIGHTS_VIEW)
    public BizResult<Xtd3CategoryListResponse> queryCategoryList(@RequestBody Xtd3QueryCategoryListRequest request) {
        return getResult(x -> xtd3MpService.queryCategoryList(x), request);
    }

    @ApiOperation("新增/编辑分类")
    @PostMapping("/Xtd3RightsCategory/Save")
    @CheckPermission(PermissionList.XTD3_RIGHTS_CATEGORY_MANAGE)
    public BizResult<Boolean> saveCategory(@RequestBody Xtd3SaveCategoryRequest request) {
        return getResult(x -> xtd3MpService.saveCategory(x), request);
    }

    @ApiOperation("分类启用/停用")
    @PostMapping("/Xtd3RightsCategory/ChangeStatus")
    @CheckPermission(PermissionList.XTD3_RIGHTS_CATEGORY_MANAGE)
    public BizResult<Boolean> changeCategoryStatus(@RequestBody Xtd3ChangeStatusRequest request) {
        return getResult(x -> xtd3MpService.changeCategoryStatus(x), request);
    }

    @ApiOperation("分类删除")
    @PostMapping("/Xtd3RightsCategory/Delete")
    @CheckPermission(PermissionList.XTD3_RIGHTS_CATEGORY_MANAGE)
    public BizResult<Boolean> deleteCategory(@RequestBody Xtd3DeleteRequest request) {
        return getResult(x -> xtd3MpService.deleteCategory(x), request);
    }

    // ============ 权益主表 ============

    @ApiOperation("权益分页查询")
    @PostMapping("/Xtd3Rights/QueryPage")
    @CheckPermission(PermissionList.XTD3_RIGHTS_VIEW)
    public BizResult<Xtd3RightsPageResponse> queryRightsPage(@RequestBody Xtd3QueryRightsPageRequest request) {
        return getResult(x -> xtd3MpService.queryRightsPage(x), request);
    }

    @ApiOperation("新增/编辑权益")
    @PostMapping("/Xtd3Rights/Save")
    @CheckPermission(PermissionList.XTD3_RIGHTS_MANAGE)
    public BizResult<Boolean> saveRights(@RequestBody Xtd3SaveRightsRequest request) {
        return getResult(x -> xtd3MpService.saveRights(x), request);
    }

    @ApiOperation("权益启用/停用")
    @PostMapping("/Xtd3Rights/ChangeStatus")
    @CheckPermission(PermissionList.XTD3_RIGHTS_MANAGE)
    public BizResult<Boolean> changeRightsStatus(@RequestBody Xtd3ChangeStatusRequest request) {
        return getResult(x -> xtd3MpService.changeRightsStatus(x), request);
    }

    @ApiOperation("权益精选切换")
    @PostMapping("/Xtd3Rights/ChangeFeatured")
    @CheckPermission(PermissionList.XTD3_RIGHTS_MANAGE)
    public BizResult<Boolean> changeRightsFeatured(@RequestBody Xtd3ChangeFeaturedRequest request) {
        return getResult(x -> xtd3MpService.changeRightsFeatured(x), request);
    }

    @ApiOperation("权益详情（编辑回显）")
    @PostMapping("/Xtd3Rights/Get")
    @CheckPermission(PermissionList.XTD3_RIGHTS_VIEW)
    public BizResult<Xtd3RightsDetailResponse> getRights(@RequestBody Xtd3GetRightsRequest request) {
        return getResult(x -> xtd3MpService.getRights(x), request);
    }

    // ============ 卡级背景图全局配置 ============

    @ApiOperation("全局配置回显")
    @PostMapping("/Xtd3CardLevelBg/Get")
    @CheckPermission(PermissionList.XTD3_RIGHTS_GLOBAL_CONFIG_MANAGE)
    public BizResult<Xtd3CardLevelBgResponse> getCardLevelBg(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> xtd3MpService.getCardLevelBg(x), request);
    }

    @ApiOperation("保存卡级背景图配置")
    @PostMapping("/Xtd3CardLevelBg/Save")
    @CheckPermission(PermissionList.XTD3_RIGHTS_GLOBAL_CONFIG_MANAGE)
    public BizResult<Boolean> saveCardLevelBg(@RequestBody Xtd3SaveCardLevelBgRequest request) {
        return getResult(x -> xtd3MpService.saveCardLevelBg(x), request);
    }
}
