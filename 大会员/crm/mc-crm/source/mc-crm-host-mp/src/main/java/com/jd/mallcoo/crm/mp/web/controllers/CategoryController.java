package com.jd.mallcoo.crm.mp.web.controllers;

import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.contract.request.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule.CategorySimple;
import com.jd.mallcoo.crm.mp.contract.response.dto.CategoryLevelSimpleDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.CategoryWrapperDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.CategoryLevelSimple;
import com.jd.mallcoo.crm.mp.domain.CategoryWrapper;
import com.jd.mallcoo.crm.mp.objmapping.CategoryMapping;
import com.jd.mallcoo.crm.mp.service.CategoryService;
import com.jd.mallcoo.crm.mp.web.core.PermissionList;
import com.jd.mallcoo.crm.mp.web.interceptor.FileType;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.multipart.MultipartFile;

import java.io.IOException;
import java.io.InputStream;
import java.util.List;

/**
 * 业态管理
 *
 * @author gelian
 * @date 2020/9/18 20:29
 */
@RestController
@Api(tags = "业态管理")
@CheckMaint("XTCRM3.0")
public class CategoryController {
    @Autowired
    private CategoryService categoryService;

    /**
     * 获取项目下所有可用的业态列表
     *
     * @param request
     * @return
     */
    @PostMapping("/category/getbaselist")
    @CheckPermission
    @ApiOperation("获取项目下所有可用的业态列表")
    public BizResult<List<CategorySimple>> getList(@RequestBody @Validated GetCategoryListRequest request) {
        return categoryService.getList(request);
    }

    /**
     * 新增业态
     *
     * @param request 新增参数
     * @return
     */
    @PostMapping("/category/insert")
    @CheckPermission(PermissionList.CATEGORY_EDIT)
    @ApiOperation("新增业态")
    public BizResult<Boolean> insert(@RequestBody @Validated CategoryInsertRequest request) {
        boolean success = categoryService.insert(request);
        return new BizResult(success);
    }

    /**
     * 更新业态
     *
     * @param request 更新参数
     * @return
     */
    @PostMapping("/category/update")
    @CheckPermission(PermissionList.CATEGORY_EDIT)
    @ApiOperation("更新业态")
    public BizResult<Boolean> update(@RequestBody @Validated CategoryUpdateRequest request) {
        boolean success = categoryService.update(request.getId(), request.getName(), request.getThirdCategoryId());
        return new BizResult(success);
    }

    /**
     * 更新状态
     *
     * @param request 参数
     * @return
     */
    @PostMapping("/category/updatebizstatus")
    @CheckPermission(PermissionList.CATEGORY_EDIT)
    @ApiOperation("更新状态")
    public BizResult<Boolean> updateBizStatus(@RequestBody @Validated CategoryBizStatusUpdateRequest request) {
        boolean success = categoryService.updateBizStatus(request.getId(), request.getBizStatus());
        return new BizResult(success);
    }

    /**
     * 删除业态
     *
     * @param id 业态id
     * @return
     */
    @PostMapping("/category/delete")
    @CheckPermission(PermissionList.CATEGORY_DELETE)
    @ApiOperation("更新状态")
    @ApiImplicitParam(dataType = "query", name = "id", value = "业态id", required = true)
    public BizResult<Boolean> delete(@RequestParam Long id) {
        boolean success = categoryService.updateBizStatus(id, BizStatusEnum.DELETED.getCode());
        return new BizResult(success);
    }

    /**
     * 分页查询业态
     *
     * @param request 参数
     * @return
     */
    @PostMapping("/category/page")
    @CheckPermission(PermissionList.CATEGORY_LIST)
    @ApiOperation("分页查询业态")
    public BizResult<Page<CategoryWrapperDTO>> getPage(@RequestBody @Validated CategoryPageQueryRequest request) {
        Page<CategoryWrapper> data = categoryService.getPage(request);
        Page<CategoryWrapperDTO> dto = CategoryMapping.INSTANCE.toWrapperPageDTO(data);
        return new BizResult<>(dto);
    }

    /**
     * 查询项目下的业态（层级结构）
     *
     * @param groupId   集团id
     * @param projectId 项目id
     * @return
     */
    @GetMapping("/category/levellist")
    @CheckPermission
    @ApiOperation("查询项目下的业态（层级结构）")
    public BizResult<List<CategoryLevelSimpleDTO>> getSimpleList(@RequestParam Long groupId, Long projectId) {
        List<CategoryLevelSimple> list = categoryService.getSimpleList(groupId, projectId);
        List<CategoryLevelSimpleDTO> dto = CategoryMapping.INSTANCE.toLevelSimpleDTOList(list);
        return new BizResult<>(dto);
    }

    /**
     * 查询单个业态
     *
     * @param id 业态id
     * @return
     */
    @GetMapping("/category/getwrapper")
    @CheckPermission(PermissionList.CATEGORY_LIST)
    @ApiOperation("查询单个业态")
    @ApiImplicitParam(dataType = "query", name = "id", value = "业态id", required = true)
    public BizResult<CategoryWrapperDTO> getCategory(@RequestParam Long id) {
        CategoryWrapper category = categoryService.getCategory(id);
        CategoryWrapperDTO dto = CategoryMapping.INSTANCE.toWrapperDTO(category);
        return new BizResult<>(dto);
    }

    @PostMapping("/category/upload")
    @CheckPermission(PermissionList.CATEGORY_IMPORT)
    @FileType({"xlsx", "xls"})
    @ApiOperation("导入业态")
    public BizResult uploadCategory(MultipartFile file, @RequestHeader("groupId") Long groupId, @RequestHeader("projectId") Long projectId) throws IOException {
        if (file == null) {
            throw new BizException(BizCodeEnum.PARAMS_ERROR.getCode(), "请上传文件");
        }

        InputStream inputStream = file.getInputStream();
        categoryService.uploadCategories(groupId, projectId, inputStream);
        return new BizResult();
    }

    /**
     * 导出业态列表
     *
     * @param request 参数
     * @return
     */
    @PostMapping("/category/export")
    @CheckPermission(PermissionList.CATEGORY_EXPORT)
    @ApiOperation("导出业态列表")
    public BizResult ExportCategoryList(@RequestBody @Validated CategoryPageQueryRequest request) {
        var success = categoryService.ExportCategoryList(request);
        return new BizResult(success);
    }

    @PostMapping("/category/sync")
    @CheckPermission(PermissionList.CATEGORY_SYNC)
    @ApiOperation("同步业态至用户中心")
    public BizResult sync2UserCenter(@RequestBody @Validated SyncCategoryRequest request) {
        return categoryService.sync(request);
    }
}
