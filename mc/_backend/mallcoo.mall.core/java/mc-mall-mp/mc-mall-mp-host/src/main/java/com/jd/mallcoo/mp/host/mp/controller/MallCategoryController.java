package com.jd.mallcoo.mp.host.mp.controller;

import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.write.style.column.LongestMatchColumnWidthStyleStrategy;
import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.contract.request.mallcategory.MallCategoryIconRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.mallcategory.MallCategoryPageRequest;
import com.jd.mallcoo.mp.host.mp.contract.request.mallcategory.MallCategorySaveRequest;
import com.jd.mallcoo.mp.host.mp.contract.response.mallcategory.*;
import com.jd.mallcoo.mp.host.mp.service.MallCategoryService;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.contract.response.shop.MallCategoryDto;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import jakarta.servlet.http.HttpServletResponse;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.io.IOException;
import java.net.URLEncoder;
import java.nio.charset.StandardCharsets;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;

/**
 * 商场业态接口。入参使用小驼峰命名。
 */
@RestController
@RequestMapping("mallCategory/")
@Tag(name = "商场业态管理")
public class MallCategoryController extends BaseController {
    @Autowired
    private MallCategoryService mallCategoryService;

    /** 查询一级业态。 */
    @GetMapping("listParentMallCategories")
    @CheckPermission(Permission.MALL_CATEGORY_LIST)
    @Operation(summary = "业态列表")
    public ApiResponse<List<MallCategoryDto>> listParentMallCategories(@RequestParam("mallId") Long mallId) {
        return ApiResponse.success(mallCategoryService.listParents(mallId));
    }

    /** 分页查询业态。 */
    @GetMapping("pageMallCategories")
    @CheckPermission(Permission.MALL_CATEGORY_LIST)
    @Operation(summary = "获取业态列表")
    public ApiResponse<Pager<MallCategoryDto>> pageMallCategories(@ModelAttribute MallCategoryPageRequest request) {
        return ApiResponse.success(mallCategoryService.pageByCondition(request));
    }

    /** 获取编辑数据。 */
    @GetMapping("getMallCategoryEditData")
    @CheckPermission(Permission.MALL_CATEGORY_EDIT)
    @Operation(summary = "业态编辑")
    public ApiResponse<MallCategoryEditResponse> getMallCategoryEditData(@RequestParam("mallId") Long mallId,
            @RequestParam(value = "categoryId", required = false) Long categoryId) {
        return ApiResponse.success(mallCategoryService.getEditData(mallId, categoryId));
    }

    /** 保存业态。 */
    @PostMapping("saveMallCategory")
    @CheckPermission(Permission.MALL_CATEGORY_EDIT)
    @Operation(summary = "业态保存")
    public ApiResponse<DoEditResponse> saveMallCategory(@RequestBody MallCategorySaveRequest request) {
        mallCategoryService.save(request, getCurrentUserId(), getCurrentUserName());
        return ApiResponse.success(DoEditResponse.success());
    }

    /** 获取下一个业态编号。 */
    @GetMapping("getNextMallCategoryCode")
    @Operation(summary = "获取最大子级编号")
    public ApiResponse<GetMaxSubCodeResponse> getNextMallCategoryCode(@RequestParam("mallId") Long mallId,
            @RequestParam("parentCode") Integer parentCode,
            @RequestParam(value = "categoryId", required = false) Long categoryId) {
        return ApiResponse.success(mallCategoryService.getNextCode(mallId, parentCode, categoryId));
    }

    /** 修改业态状态。 */
    @PostMapping("changeMallCategoryStatus")
    @CheckPermission(Permission.MALL_CATEGORY_EDIT)
    @Operation(summary = "修改业态状态")
    public ApiResponse<ChangeStatusResponse> changeMallCategoryStatus(@RequestParam("categoryId") Long categoryId,
            @RequestParam("status") Integer status) {
        mallCategoryService.changeStatus(categoryId, status, getCurrentUserId(), getCurrentUserName());
        return ApiResponse.success(ChangeStatusResponse.success());
    }

    /** 检查商场是否存在业态。 */
    @GetMapping("checkMallCategoriesExist")
    @Operation(summary = "检查商场是否有业态")
    public ApiResponse<MallCategoryCheckResponse> checkMallCategoriesExist(@RequestParam("mallId") Long mallId) {
        return ApiResponse.success(mallCategoryService.check(mallId));
    }

    /** 读取“全部”业态图标。 */
    @GetMapping("getAllMallCategoryIcon")
    @CheckPermission(Permission.MALL_CATEGORY_EDIT)
    @Operation(summary = "编辑全部业态图标")
    public ApiResponse<EditAllIconResponse> getAllMallCategoryIcon(@RequestParam("mallId") Long mallId) {
        return ApiResponse.success(mallCategoryService.getAllIcon(mallId));
    }

    /** 保存“全部”业态图标。 */
    @PostMapping("saveAllMallCategoryIcon")
    @CheckPermission(Permission.MALL_CATEGORY_EDIT)
    @Operation(summary = "保存全部业态图标")
    public ApiResponse<DoEditAllIconResponse> saveAllMallCategoryIcon(@RequestBody MallCategoryIconRequest request) {
        mallCategoryService.saveAllIcon(request, getCurrentUserId(), getCurrentUserName());
        return ApiResponse.success(DoEditAllIconResponse.success());
    }

    /** 获取二级业态。 */
    @GetMapping("listChildMallCategoriesByParent")
    @Operation(summary = "获取二级业态列表")
    public ApiResponse<SubCategoryListResponse> listChildMallCategoriesByParent(@RequestParam("mallId") Long mallId,
            @RequestParam("parentCode") Integer parentCode) {
        return ApiResponse.success(mallCategoryService.findListByParent(mallId, parentCode));
    }

    /** 启用业态。 */
    @PostMapping("enableMallCategory")
    @CheckPermission(Permission.MALL_CATEGORY_EDIT)
    @Operation(summary = "启用业态")
    public ApiResponse<ChangeEnabledStatusResponse> enableMallCategory(@RequestParam("categoryId") Long categoryId) {
        mallCategoryService.changeStatus(categoryId, Status.Normal.getCode(), getCurrentUserId(), getCurrentUserName());
        return ApiResponse.success(ChangeEnabledStatusResponse.success());
    }

    /** 禁用业态。 */
    @PostMapping("disableMallCategory")
    @CheckPermission(Permission.MALL_CATEGORY_EDIT)
    @Operation(summary = "禁用业态")
    public ApiResponse<ChangeEnabledStatusResponse> disableMallCategory(@RequestParam("categoryId") Long categoryId) {
        mallCategoryService.changeStatus(categoryId, Status.Freezed.getCode(), getCurrentUserId(), getCurrentUserName());
        return ApiResponse.success(ChangeEnabledStatusResponse.success());
    }

    /** 删除未使用的业态。 */
    @PostMapping("deleteMallCategory")
    @CheckPermission(Permission.MALL_CATEGORY_EDIT)
    @Operation(summary = "删除业态")
    public ApiResponse<DeleteMallCategoryResponse> deleteMallCategory(@RequestParam("categoryId") Long categoryId) {
        mallCategoryService.deleteById(categoryId, getCurrentUserId(), getCurrentUserName());
        return ApiResponse.success(DeleteMallCategoryResponse.success());
    }

    /** 导出业态列表。 */
    @PostMapping("exportMallCategories")
    @CheckPermission(Permission.EXPORT_MALL_CATEGORY_LIST)
    @Operation(summary = "导出业态列表")
    public void exportMallCategories(@RequestParam("mallId") Long mallId,
                                       @RequestParam(value = "status", required = false) Integer status,
                                       @RequestParam(value = "name", required = false) String name,
                                       @RequestParam(value = "parentCode", required = false) Integer parentCode,
                                       @RequestParam(value = "level", required = false) Integer level,
                                       HttpServletResponse response) throws IOException {
        List<MallCategoryExportRow> rows = mallCategoryService.exportRows(mallId, name, parentCode, level, status);
        if (rows.isEmpty()) {
            response.setContentType("text/plain;charset=utf-8");
            response.getWriter().write("没有可以导出的数据");
            return;
        }
        String fileName = URLEncoder.encode("业态列表(" + LocalDateTime.now().format(
                DateTimeFormatter.ofPattern("yyyy_MM_dd_HH_mm_ss")) + ").xlsx", StandardCharsets.UTF_8);
        response.setContentType("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        response.setCharacterEncoding("utf-8");
        response.setHeader("Content-disposition", "attachment;filename=" + fileName);
        EasyExcel.write(response.getOutputStream(), MallCategoryExportRow.class)
                .registerWriteHandler(new LongestMatchColumnWidthStyleStrategy())
                .sheet("业态列表").doWrite(rows);
    }

    /** 修改业态权重。 */
    @PostMapping("changeMallCategoryRank")
    @CheckPermission(Permission.MALL_CATEGORY_EDIT)
    @Operation(summary = "修改业态权重")
    public ApiResponse<ChangeRankResponse> changeMallCategoryRank(@RequestParam("categoryId") Long categoryId,
            @RequestParam("rank") Integer rank) {
        mallCategoryService.changeRank(categoryId, rank, getCurrentUserId(), getCurrentUserName());
        return ApiResponse.success(ChangeRankResponse.success());
    }

    /** 获取业态导入页需要的当前用户信息。 */
    @GetMapping("getMallCategoryImportContext")
    @CheckPermission(Permission.MALL_CATEGORY_EDIT)
    @Operation(summary = "导入业态")
    public ApiResponse<ExcelResponse> getMallCategoryImportContext(@RequestParam("mallId") Long mallId) {
        ExcelResponse result = new ExcelResponse();
        result.setMallId(mallId);
        result.setUserId(getCurrentUserId());
        return ApiResponse.success(result);
    }

}
