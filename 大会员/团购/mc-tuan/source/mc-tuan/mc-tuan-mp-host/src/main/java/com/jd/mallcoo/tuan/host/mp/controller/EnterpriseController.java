package com.jd.mallcoo.tuan.host.mp.controller;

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
import com.jd.mallcoo.tuan.mp.contract.request.EnterpriseConfigQueryModel;
import com.jd.mallcoo.tuan.mp.contract.request.EnterpriseEditRequest;
import com.jd.mallcoo.tuan.mp.contract.response.*;
import com.jd.mallcoo.tuan.mp.core.service.EnterpriseBusiness;
import com.jd.mallcoo.tuan.mp.core.service.OrderBusiness;
import com.jd.mallcoo.tuan.pojo.mongo.ExportTask;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.List;

@RestController
@Tag(name = "企业微信管理")
@RequestMapping("/Enterprise")
public class EnterpriseController extends BaseController {

    @Autowired
    private EnterpriseBusiness enterpriseBusiness;
    @Autowired
    private OrderBusiness orderBusiness;

    @Value("${enterprisewx.api.url}")
    private String enterprisewxUrl;

    @GetMapping("/List")
    @Operation(summary = "企微列表")
    @CheckPermission(Permission.enterprise_Edit)
    public ResultVO<Void> list(@RequestParam(value = "mallID", required = false) Long mallID) {
        boolean checkResult = enterpriseBusiness.checkMallAuthorize(mallID);
        if (!checkResult) {
            return ResultVOUtil.fail("抱歉，您尚未开通此功能，详情请咨询平台服务商");
        }
        return ResultVOUtil.success();
    }

    @GetMapping("/ListView")
    @Operation(summary = "营销活动列表视图")
    @CheckPermission(Permission.enterprise_Edit)
    public ResultVO<Pager<EnterpriseConfigDTO>> listView(
            @RequestParam(value = "mallID", required = false) Long mallID,
            @RequestParam(value = "name", required = false) String name,
            @RequestParam(value = "status", required = false) String status,
            @RequestParam(value = "pageIndex", defaultValue = "1") int pageIndex,
            @RequestParam(value = "pageSize", defaultValue = "10") int pageSize) {

        return enterpriseBusiness.getConfigList(mallID, name, status, pageIndex, pageSize);
    }

    @GetMapping("/Edit")
    @Operation(summary = "企微新增")
    @CheckPermission(Permission.enterprise_Edit)
    public ResultVO<EnterpriseConfigDTO> edit(@RequestParam(value = "id", required = false) Long id, @RequestParam(value = "mallID", required = false) Long mallID) {
        boolean checkResult = enterpriseBusiness.checkMallAuthorize(mallID);
        if (!checkResult) {
            return ResultVOUtil.fail("抱歉，您尚未开通此功能，详情请咨询平台服务商");
        }

        if (id != null && id > 0) {
            EnterpriseConfigDTO result = enterpriseBusiness.getConfigByID(id);
            return ResultVOUtil.success(result);
        }
        return ResultVOUtil.success();
    }

    @PostMapping("/DoEnterpriseEdit")
    @Operation(summary = "活动修改")
    public ResultVO<Object> doEnterpriseEdit(@RequestBody EnterpriseEditRequest request) {
        try {
            request.setConfig(JsonUtil.string2Obj(request.getFormData(), EnterpriseConfigDTO.class));
            request.setAiList(JsonUtil.string2Obj(request.getTuanData(), List.class, TuanGoodsStateSubmitModel.class));
            if (!isCanOperate(request.getMallId())) {
                return ResultVOUtil.fail("用户没有操作商场的权限");
            }
            return enterpriseBusiness.doEnterpriseEdit(request.getConfig(), request.getAiList(), request.getInitVersion(), request.getMallId());
        } catch (Exception ex) {
            String error = "企微配置：" + enterprisewxUrl + "," + JsonUtil.obj2String(ex);
            return ResultVOUtil.fail(error);
        }
    }

    @PostMapping("ChangeStatus")
    @Operation(summary = "改变企业微信配置状态")
    @CheckPermission(Permission.enterprise_Edit)
    public ResultVO<Boolean> changeStatus(@RequestParam(value = "id") Long id,
                                          @RequestParam(value = "mallId") Long mallId,
                                          @RequestParam(value = "status") Integer status) {
        boolean flag;
        try {
            flag = enterpriseBusiness.changeConfigStatus(id, AuthContextUtil.getCurrentUser().getId(),
                    AuthContextUtil.getCurrentUser().getName(), mallId, status);
        } catch (Exception ex) {
            return ResultVOUtil.fail(ex.getMessage());
        }
        return ResultVOUtil.success(flag);
    }

    /**
     * 根据企业微信配置id获取商品
     *
     * @param id     配置ID
     * @return 商品列表视图
     */
    @GetMapping("TuanListView")
    @Operation(summary = "根据企业微信配置id获取商品")
    @CheckPermission(Permission.enterprise_Edit)
    public ResultVO<TuanAndCategoryListResponse> tuanListView(@RequestParam(value = "id", required = false) Long id, @RequestParam(value = "mallID", required = false) Long mallID) {
        TuanAndCategoryListResponse result = null;
        if (id != null && id > 0) {
            result = enterpriseBusiness.getConcreteConfigByID(mallID, id);
        }
        return ResultVOUtil.success(result);
    }

    /**
     * 获取团购商品列表
     *
     * @param name      商品名称
     * @param type      类型
     * @param id        配置ID
     * @param pageIndex 页码
     * @param pageSize  每页大小
     * @return 商品列表数据
     */
    @GetMapping("GetTuanGoodsList")
    @Operation(summary = "获取团购商品列表")
    public ResultVO<Pager<TuanActivityGoodsModel>> getTuanGoodsList(
            @RequestParam(value = "mallID", required = false) Long mallID,
            @RequestParam(value = "name", required = false) String name,
            @RequestParam(value = "type", required = false) String type,
            @RequestParam(value = "id") Long id,
            @RequestParam(value = "pageIndex", defaultValue = "1") Integer pageIndex,
            @RequestParam(value = "pageSize", defaultValue = "10") Integer pageSize) {

        Pager<TuanActivityGoodsModel> pager =
                enterpriseBusiness.getCanSelectTuanList(mallID, type, id, name, pageIndex, pageSize);
        return ResultVOUtil.success(pager);
    }

    /**
     * 企业微信配置导出
     *
     * @param model 查询条件
     * @return 导出结果
     */
    @PostMapping("Export")
    @Operation(summary = "企微导出")
    @CheckPermission(Permission.enterprise_Edit)
    public ResultVO<Object> export(@RequestBody EnterpriseConfigQueryModel model) {
        try {
            ExportTask task = new ExportTask();
            task.setCreator(AuthContextUtil.getCurrentUser().getNickName());
            task.setExportType(ExportEnum.EnterpriseConfig.getCode());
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
}