package com.jd.mallcoo.tuan.host.mp.controller;

import com.jd.mallcoo.mp.user.auth.enums.CMSUserType;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.Pager;
import com.jd.mallcoo.tuan.common.enums.ExportEnum;
import com.jd.mallcoo.tuan.common.enums.TaskState;
import com.jd.mallcoo.tuan.common.utils.JsonUtil;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.host.mp.Permission;
import com.jd.mallcoo.tuan.mp.contract.model.TuanGoodsStateSubmitModel;
import com.jd.mallcoo.tuan.mp.contract.request.*;
import com.jd.mallcoo.tuan.mp.contract.response.*;
import com.jd.mallcoo.tuan.mp.core.objmapping.CategoryMapping;
import com.jd.mallcoo.tuan.mp.core.objmapping.GoodsInfoMapping;
import com.jd.mallcoo.tuan.mp.core.objmapping.TuanActivityMapping;
import com.jd.mallcoo.tuan.mp.core.objmapping.TuanOfferMapping;
import com.jd.mallcoo.tuan.mp.core.service.OrderBusiness;
import com.jd.mallcoo.tuan.mp.core.service.TuanBusiness;
import com.jd.mallcoo.tuan.pojo.mongo.*;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.apache.commons.lang3.tuple.Triple;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 团购
 */
@RestController
@RequestMapping("Tuan/")
@Tag(name = "团购")
public class TuanController {

    @Autowired
    private TuanBusiness tuanBusiness;

    @Autowired
    private OrderBusiness orderBusiness;

    /**
     * 分类列表视图
     */
    @GetMapping("CategoryListView")
    @Operation(summary = "分类列表视图")
    @CheckPermission(Permission.category_List)
    public ResultVO<Pager<CategoryDto>> categoryListView(@RequestParam(value = "keyword", required = false) String keyword,
                                                         @RequestParam(value = "pageIndex", defaultValue = "1") int pageIndex,
                                                         @RequestParam(value = "pageSize", defaultValue = "10") int pageSize,
                                                         @RequestParam(value = "mallID", required = false) Long mallID) {
        var pager = tuanBusiness.getList(mallID, keyword, pageIndex, pageSize);
        return ResultVOUtil.success(pager);
    }

    /**
     * 获取分类
     *
     * @param mallID 商城ID
     * @return 分类列表
     */
    @GetMapping("GetCategorys")
    @Operation(summary = "获取分类")
    public ResultVO<List<CategoryDto>> getCategorys(@RequestParam(value = "mallID") long mallID) {
        return ResultVOUtil.success(tuanBusiness.getList(mallID));
    }

    /**
     * 分类编辑
     *
     * @param id 分类ID
     * @return 编辑页面或分类信息
     */
    @GetMapping("CategoryEdit")
    @Operation(summary = "分类编辑")
    @CheckPermission(Permission.category_Edit)
    public ResultVO<CategoryDto> categoryEdit(@RequestParam(value = "id", required = false) Long id) {
        return ResultVOUtil.success(tuanBusiness.getCategoryByID(id));
    }

    /**
     * 分类保存
     */
    @PostMapping("DoEditCategory")
    @Operation(summary = "分类保存")
    @CheckPermission(Permission.category_Edit)
    public ResultVO<Boolean> doEditCategory(@RequestBody EditCategoryRequest request) {
        EditCategoryModel categoryModel = JsonUtil.string2Obj(request.getFormData(), EditCategoryModel.class);
        return ResultVOUtil.success(tuanBusiness.doEditCategory(categoryModel));
    }

    /**
     * 修改是否列表内显示
     *
     * @param id     分类ID
     * @param inList 是否在列表内显示
     * @return 操作结果
     */
    @PostMapping("updateInList")
    @Operation(summary = "修改是否列表内显示")
    @CheckPermission(Permission.category_Edit)
    public ResultVO<Boolean> UpdateInList(@RequestParam(value = "id") long id, @RequestParam(value = "inList") int inList) {
        return ResultVOUtil.success(tuanBusiness.updateInList(id, inList));
    }

    /**
     * 修改状态
     *
     * @param id     分类ID
     * @param status 状态
     * @return 操作结果
     */
    @PostMapping("ChangeCategoryStatus")
    @Operation(summary = "修改状态")
    @CheckPermission(Permission.category_Edit)
    public ResultVO<Boolean> changeCategoryStatus(@RequestParam(value = "id") long id, @RequestParam(value = "status") Integer status) {
        return ResultVOUtil.success(tuanBusiness.changeCategoryStatus(id, status, AuthContextUtil.getCurrentUser().getId(), AuthContextUtil.getCurrentUser().getName()));
    }

    /**
     * 验证分类下是否有已上架的团购
     *
     * @param id     分类ID
     * @param status 状态
     * @return 验证结果
     */
    @PostMapping("ValidateTuanOffers")
    @Operation(summary = "验证分类下是否有已上架的团购")
    @CheckPermission(Permission.category_Edit)
    public ResultVO<Boolean> validateTuanOffers(@RequestParam(value = "id") long id, @RequestParam(value = "status") Integer status) {
        return ResultVOUtil.success(tuanBusiness.validateTuanOffers(id, status));
    }

    /**
     * 团购列表视图
     */
    @PostMapping("TuanListView")
    @Operation(summary = "团购列表视图")
    @CheckPermission(Permission.tuan_List)
    public ResultVO<TuanListViewResponse> tuanListView(@RequestBody GetTuanListRequest request) {

        TuanListViewResponse result = tuanBusiness.tuanListView(request);

        return ResultVOUtil.success(result);
    }

    @PostMapping("TuanExport")
    @Operation(summary = "订单导出")
    @CheckPermission(value = Permission.tuan_List_Export)
    public ResultVO<Object> tuanExport(@RequestBody GetTuanListRequest model) {
        try {
            ExportTask task = new ExportTask();
            task.setCreator(AuthContextUtil.getCurrentUser().getNickName());
            task.setExportType(ExportEnum.TuanList.getCode());
            task.setStatus(TaskState.Watting.getCode());
            task.setQueryModel(JsonUtil.obj2String(model));
            task.setCreateTime(LocalDateTime.now());
            task.setNextExeTime(LocalDateTime.now());
            task.setMallId(model.getMallId());
            task.setCreatorId(AuthContextUtil.getCurrentUser().getId());

            orderBusiness.saveTask(task);
            return ResultVOUtil.success("ok");
        } catch (Exception ex) {
            return ResultVOUtil.fail(ex.getMessage());
        }
    }

    /**
     * 团购编辑
     *
     * @param id 团购ID
     * @return 团购编辑数据
     */
    @GetMapping("TuanEdit")
    @Operation(summary = "团购编辑")
    @CheckPermission(Permission.tuan_Edit)
    public ResultVO<TuanEditResponse> tuanEdit(@RequestParam(value = "id", required = false) Long id, @RequestParam(value = "mallID", required = false) Long mallID) {

        TuanEditResponse response = tuanBusiness.tuanEdit(id, mallID);
        return ResultVOUtil.success(response);
    }

    /**
     * 团购编辑
     *
     * @param id 团购ID
     * @return 团购复制页面视图
     */
    @Operation(summary = "团购复制")
    @GetMapping("TuanCopy")
    @CheckPermission(Permission.tuan_Edit)
    public ResultVO<TuanEditResponse> tuanCopy(@RequestParam(value = "id") Long id, @RequestParam(value = "mallID", required = false) Long mallID) {
        TuanEditResponse response = tuanBusiness.tuanCopy(id, mallID);
        return ResultVOUtil.success(response);
    }

    /**
     * 团购保存
     *
     * @param request 团购保存请求
     * @return 保存结果
     */
    @Operation(summary = "团购保存")
    @PostMapping("DoEditTuan")
    @CheckPermission(Permission.tuan_Edit)
    public ResultVO<Void> doEditTuan(@RequestBody DoEditTuanRequest request) {
        request.setTuanOffer(JsonUtil.string2Obj(request.getFormData(), TuanOfferDto.class));
        request.setTuanDetail(JsonUtil.string2Obj(request.getFormData(), TuanDetailDto.class));
        request.setGoodsInfos(JsonUtil.string2Obj(request.getCouponData(), List.class, GoodsInfoDto.class));
        return tuanBusiness.doEditTuan(request);
    }

    /**
     * 修改状态
     */
    @CheckPermission(Permission.tuan_Edit)
    @PostMapping("ChangeStatus")
    @Operation(summary = "修改状态")
    public ResultVO<Boolean> changeStatus(@RequestParam(value = "id") long id, @RequestParam(value = "status") Integer status, @RequestParam(value = "mallID", required = false) Long mallID) {
        boolean flag;

        try {
            var tuanEn = tuanBusiness.getTuanByID(mallID, id);
            if (tuanEn != null && tuanEn.getLeft() != null && tuanEn.getLeft().getId() > 0) {
                if (tuanEn.getLeft().getMallId() != mallID) {
                    return ResultVOUtil.fail("商场与数据不匹配");
                }
            } else {
                return ResultVOUtil.fail("查询团购失败");
            }
            flag = tuanBusiness.changeStatus(id, status, AuthContextUtil.getCurrentUser().getId(), AuthContextUtil.getCurrentUser().getName());
        } catch (Exception ex) {
            return ResultVOUtil.fail(ex.getMessage());
        }

        return ResultVOUtil.success(flag);
    }

    /**
     * 修改上下架状态
     */
    @CheckPermission(Permission.tuan_Edit)
    @PostMapping("ChangeShelfStatus")
    @Operation(summary = "修改上下架状态")
    public ResultVO<Boolean> changeShelfStatus(@RequestParam(value = "ids") List<Long> ids, @RequestParam(value = "status") Integer status) {
        boolean flag = true;
        try {
            List<Long> mallIDList = new ArrayList<>();
            if (AuthContextUtil.getCurrentUser().getUserType() != CMSUserType.InnerUser.getCode()) {
                mallIDList = AuthContextUtil.getCurrentUser().getMallIdList();
            }
            List<String> errList = tuanBusiness.changeShelfStatus(ids, status, AuthContextUtil.getCurrentUser().getId(), AuthContextUtil.getCurrentUser().getName(), mallIDList);
            if (!errList.isEmpty()) {
                String err = "";
                for (String t : errList) {
                    err += String.format("%s<br/>", t);
                }
                return ResultVOUtil.fail(err);
            }
        } catch (Exception ex) {
            return ResultVOUtil.fail(ex.getMessage());
        }

        return ResultVOUtil.success(flag);
    }

    /**
     * 设置团购库存
     */
    @CheckPermission(Permission.tuan_Edit)
    @PostMapping("DoSetStock")
    @Operation(summary = "设置团购库存")
    public ResultVO<Boolean> doSetStock(@RequestBody SetStockRequest request) {
        boolean flag = true;
        try {
            Map<Long, String> dic = tuanBusiness.updateTuanStock(request.getId(), request.getStock(), request.getInitVersion(), AuthContextUtil.getCurrentUser().getId(), AuthContextUtil.getCurrentUser().getName());
            Map<Long, String> failResAdd = dic.entrySet().stream()
                    .filter(x -> !x.getValue().isEmpty())
                    .collect(Collectors.toMap(Map.Entry::getKey, Map.Entry::getValue));
            if (!failResAdd.isEmpty()) {
                String err = "";
                for (Map.Entry<Long, String> t : failResAdd.entrySet()) {
                    err += String.format("投放的团购商品ID(%d)失败：%s；<br/>", t.getKey(), t.getValue());
                }
                return ResultVOUtil.fail(err);
            }
        } catch (Exception ex) {
            return ResultVOUtil.fail(ex.getMessage());
        }
        return ResultVOUtil.success(flag);
    }

    /**
     * 团购编辑
     */
    @CheckPermission(Permission.tuan_Edit)
    @GetMapping("GetCardVoucher")
    @Operation(summary = "团购编辑")
    public ResultVO<GetCardVoucherResponse> getCardVoucher(@RequestParam(value = "id") long id, @RequestParam(value = "mallID", required = false) Long mallID) {
        var res = tuanBusiness.getTuanByID(mallID, id);

        GetCardVoucherResponse response = new GetCardVoucherResponse();
        response.setGoodsInfoList(GoodsInfoMapping.INSTANCE.toDto(res.getRight()));

        return ResultVOUtil.success(response);
    }

    /**
     * 设置排序权重
     */
    @CheckPermission(Permission.tuan_Edit)
    @PostMapping("DoSetWeight")
    @Operation(summary = "设置排序权重")
    public ResultVO<Boolean> doSetWeight(@RequestParam(value = "id") long id, @RequestParam(value = "weight") int weight, @RequestParam(value = "initVersion") int initVersion) {
        boolean flag = tuanBusiness.updateTuanWeight(id, weight, initVersion, AuthContextUtil.getCurrentUser().getId(), AuthContextUtil.getCurrentUser().getName());
        return ResultVOUtil.success(flag);
    }

    /**
     * 全局设置编辑
     */
    @CheckPermission(Permission.globalConfig_Edit)
    @GetMapping("GlobalConfigEdit")
    @Operation(summary = "全局设置编辑")
    public ResultVO<GlobalConfigEditResponse> globalConfigEdit(@RequestParam(value = "id", required = false) Long id, @RequestParam(value = "mallID", required = false) Long mallID) {
        return ResultVOUtil.success(tuanBusiness.globalConfigEdit(id, mallID));
    }

    /**
     * 全局设置保存
     */
    @CheckPermission(Permission.globalConfig_Edit)
    @Operation(summary = "全局设置保存")
    @PostMapping("DoGlobalConfigEdit")
    public ResultVO<Void> doGlobalConfigEdit(@RequestBody GlobalConfigRequest request) {
        GlobalConfigDto model = JsonUtil.string2Obj(request.getFormData(), GlobalConfigDto.class);
        tuanBusiness.insertUpdateGlobalConfig(model);
        return ResultVOUtil.success();
    }

    @CheckPermission(Permission.tuan_Edit)
    @PostMapping("IsHasSpellingGroups")
    public ResultVO<Boolean> isHasSpellingGroups(@RequestBody SpellingGroupsRequest request) {
        return ResultVOUtil.success(tuanBusiness.isHasSpellingGroups(request.getMallID(), request.getTuanId()));
    }

    /**
     * 营销活动列表视图
     */
    @CheckPermission(Permission.activity_Edit)
    @Operation(summary = "营销活动列表视图")
    @GetMapping("ActivityListView")
    public ResultVO<Pager<TuanActivityDto>> activityListView(@RequestParam(value = "mallID", required = false) Long mallID,
                                                             @RequestParam(value = "name", required = false) String name,
                                                             @RequestParam(value = "type", required = false) Integer type,
                                                             @RequestParam(value = "pageIndex", defaultValue = "1") int pageIndex,
                                                             @RequestParam(value = "pageSize", defaultValue = "10") int pageSize) {
        Pager<TuanActivityDto> pager = tuanBusiness.getActivityList(mallID, name, type, pageIndex, pageSize);

        return ResultVOUtil.success(pager);
    }

    /**
     * 改变营销活动状态
     */
    @CheckPermission(Permission.activity_Edit)
    @Operation(summary = "改变营销活动状态")
    @PostMapping("ChangeActivityStatus")
    public ResultVO<Boolean> changeActivityStatus(@RequestParam(value = "id") long id, @RequestParam(value = "mallId") long mallId) {
        return ResultVOUtil.success(tuanBusiness.changeActivityStatus(id, AuthContextUtil.getCurrentUser().getId(), AuthContextUtil.getCurrentUser().getName(), mallId));
    }

    /**
     * 活动编辑页面
     */
    @CheckPermission(Permission.activity_Edit)
    @Operation(summary = "活动编辑页面")
    @GetMapping("ActivityEdit")
    public ResultVO<TuanActivityDto> activityEdit(@RequestParam(value = "id") Long id, @RequestParam(value = "mallID", required = false) Long mallID) {
        Triple<TuanActivity, List<TuanOffer>, List<Category>> triple = tuanBusiness.getActivityByID(mallID, id);
        return ResultVOUtil.success(TuanActivityMapping.INSTANCE.toDto(triple.getLeft()));
    }

    /**
     * 活动修改
     */
    @CheckPermission(Permission.activity_Edit)
    @Operation(summary = "活动修改")
    @PostMapping("DoEditActivity")
    public ResultVO<Void> doEditActivity(@RequestBody DoEditActivityRequest request) {
        request.setActivity(JsonUtil.string2Obj(request.getFormData(), TuanActivityDto.class));
        request.setTuanGoodsStateSubmitModels(JsonUtil.string2Obj(request.getTuanData(), List.class, TuanGoodsStateSubmitModel.class));
        return tuanBusiness.doEditActivity(request);
    }

    /**
     * 获取指定活动商品
     *
     * @param id     活动ID
     * @return 活动商品列表视图响应
     */
    @CheckPermission(Permission.activity_Edit)
    @Operation(summary = "获取指定活动商品")
    @GetMapping("ActivityGoodsListView")
    public ResultVO<ActivityGoodsListViewResponse> activityGoodsListView(@RequestParam(value = "id") Long id, @RequestParam(value = "mallID", required = false) Long mallID) {
        ActivityGoodsListViewResponse response = new ActivityGoodsListViewResponse();
        Triple<TuanActivity, List<TuanOffer>, List<Category>> triple = tuanBusiness.getActivityByID(mallID, id);
        response.setTuanList(TuanOfferMapping.INSTANCE.toDto(triple.getMiddle()));
        response.setCategoryList(CategoryMapping.INSTANCE.toDto(triple.getRight()));
        return ResultVOUtil.success(response);
    }

    /**
     * 选择团购商品列表
     */
    @PostMapping("GetTuanGoodsList")
    @Operation(summary = "选择团购商品列表")
    public ResultVO<Pager<TuanActivityGoodsModel>> getTuanGoodsList(
            @RequestParam(value = "mallID", required = false) Long mallID,
            @RequestParam(value = "name", required = false) String name,
            @RequestParam(value = "type", required = false) Integer type,
            @RequestParam(value = "id", required = false) Long id,
            @RequestParam(value = "pageIndex", defaultValue = "1") Integer pageIndex,
            @RequestParam(value = "pageSize", defaultValue = "10") Integer pageSize) {
        Pager<TuanActivityGoodsModel> pager = tuanBusiness.getCanSelectTuanList(mallID, type, id, name, pageIndex, pageSize);
        return ResultVOUtil.success(pager);
    }

    /**
     * 分类保存
     */
    @PostMapping("SaveEditCategory")
    @Operation(summary = "分类保存")
    public ResultVO<Boolean> saveEditCategory(@RequestBody EditCategoryRequest request) {
        EditCategoryModel categoryModel = JsonUtil.string2Obj(request.getFormData(), EditCategoryModel.class);
        return ResultVOUtil.success(tuanBusiness.doEditCategory(categoryModel));
    }
}
