package com.jd.mallcoo.tuan.host.mp.controller;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.enums.ExportEnum;
import com.jd.mallcoo.tuan.common.enums.TaskState;
import com.jd.mallcoo.tuan.common.utils.JsonUtil;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.host.mp.Permission;
import com.jd.mallcoo.tuan.mp.contract.request.ShareProfitListQueryModel;
import com.jd.mallcoo.tuan.mp.contract.response.TuanOfferDto;
import com.jd.mallcoo.tuan.mp.core.service.OrderBusiness;
import com.jd.mallcoo.tuan.mp.core.service.TuanBusiness;
import com.jd.mallcoo.tuan.pojo.mongo.ExportTask;
import io.swagger.v3.oas.annotations.Operation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.List;

@RestController
@RequestMapping("ShareProfit/")
public class ShareProfitController extends BaseController {

    @Autowired
    private TuanBusiness tuanBusiness;

    @Autowired
    private OrderBusiness orderBusiness;

    @GetMapping("List")
    @Operation(summary = "分润列表")
    @CheckPermission(Permission.EnableShareProfit)
    public ResultVO<List<TuanOfferDto>> list(@RequestParam(value = "mallID", required = false) Long mallID) {
        return ResultVOUtil.success(tuanBusiness.getTuanByMallId(mallID));
    }

    /**
     * 拼单导出
     */
    @PostMapping("ShareDetailExport")
    @Operation(summary = "拼单导出")
    @CheckPermission(Permission.EnableShareProfit)
    public ResultVO<Void> shareDetailExport(@RequestBody ShareProfitListQueryModel model) {
        try {
            ExportTask task = new ExportTask();
            task.setCreator(AuthContextUtil.getCurrentUser().getNickName());
            task.setExportType(ExportEnum.TuanShareDetail.getCode());
            task.setStatus(TaskState.Watting.getCode());
            task.setQueryModel(JsonUtil.obj2String(model));
            task.setCreateTime(LocalDateTime.now());
            task.setNextExeTime(LocalDateTime.now());
            task.setMallId(model.getMallId());
            task.setCreatorId(AuthContextUtil.getCurrentUser().getId());

            orderBusiness.saveTask(task);
            return ResultVOUtil.success();
        } catch (Exception ex) {
            return ResultVOUtil.fail(ex.getMessage());
        }
    }
}