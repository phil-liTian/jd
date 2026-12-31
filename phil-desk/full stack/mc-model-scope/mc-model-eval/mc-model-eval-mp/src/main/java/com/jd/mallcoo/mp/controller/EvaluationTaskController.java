package com.jd.mallcoo.mp.controller;

import com.jd.mallcoo.auth.CheckModelScopePermission;
import com.jd.mallcoo.auth.ModelScopePermission;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.utils.PermissionConstant;
import com.jd.mallcoo.mp.contract.response.EvaluationTaskDto;
import com.jd.mallcoo.mp.contract.response.EvaluationTaskSampleDto;
import com.jd.mallcoo.mp.contract.request.AnnotationCreateRequest;
import com.jd.mallcoo.mp.contract.request.EvaluationTaskCreateRequest;
import com.jd.mallcoo.mp.contract.request.EvaluationTaskIdRequest;
import com.jd.mallcoo.mp.contract.request.EvaluationTaskListRequest;
import com.jd.mallcoo.mp.contract.request.EvaluationTaskSampleListRequest;
import com.jd.mallcoo.mp.service.EvaluationTaskService;
import com.jd.mallcoo.pojo.mongo.eval.EvaluationReport;
import com.jd.mallcoo.pojo.mongo.eval.InferenceSummary;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import jakarta.annotation.Resource;
import jakarta.validation.Valid;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/** 评估任务、作业与单次标注管理接口。 */
@Validated
@RestController
@Tag(name = "模型评估 - 评估任务")
@RequestMapping("model-eval/evaluation-tasks")
public class EvaluationTaskController {
    @Resource
    private EvaluationTaskService evaluationTaskService;

    @PostMapping("create")
    @Operation(summary = "幂等创建评估任务")
    @CheckPermission(PermissionConstant.MODEL_EVAL_TASK_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Long> create(@RequestBody @Valid EvaluationTaskCreateRequest request) {
        return evaluationTaskService.create(request);
    }

    @PostMapping("getById")
    @Operation(summary = "获取评估任务")
    @CheckPermission(PermissionConstant.MODEL_EVAL_TASK_LIST)
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<EvaluationTaskDto> getById(@RequestBody @Valid EvaluationTaskIdRequest request) {
        return evaluationTaskService.getById(request);
    }

    @PostMapping("list")
    @Operation(summary = "分页查询评估任务")
    @CheckPermission(PermissionConstant.MODEL_EVAL_TASK_LIST)
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<Pager<EvaluationTaskDto>> getList(@RequestBody @Valid EvaluationTaskListRequest request) {
        return evaluationTaskService.getList(request);
    }

    @PostMapping("sampleList")
    @Operation(summary = "分页查询任务样本")
    @CheckPermission(PermissionConstant.MODEL_EVAL_TASK_LIST)
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<Pager<EvaluationTaskSampleDto>> getSampleList(
            @RequestBody @Valid EvaluationTaskSampleListRequest request) {
        return evaluationTaskService.getSampleList(request);
    }

    @PostMapping("startInference")
    @Operation(summary = "初始化推理队列")
    @CheckPermission(PermissionConstant.MODEL_EVAL_TASK_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Long> startInference(@RequestBody @Valid EvaluationTaskIdRequest request) {
        return evaluationTaskService.startInference(request);
    }

    @PostMapping("refreshInferenceSummary")
    @Operation(summary = "扫描样本并刷新推理进度")
    @CheckPermission(PermissionConstant.MODEL_EVAL_TASK_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<InferenceSummary> refreshInferenceSummary(
            @RequestBody @Valid EvaluationTaskIdRequest request) {
        return evaluationTaskService.refreshInferenceSummary(request);
    }

    @PostMapping("createAnnotation")
    @Operation(summary = "创建唯一标注工单")
    @CheckPermission(PermissionConstant.MODEL_EVAL_TASK_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Long> createAnnotation(@RequestBody @Valid AnnotationCreateRequest request) {
        return evaluationTaskService.createAnnotation(request);
    }

    @PostMapping("generateReport")
    @Operation(summary = "创建或返回唯一报告作业")
    @CheckPermission(PermissionConstant.MODEL_EVAL_TASK_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Long> generateReport(@RequestBody @Valid EvaluationTaskIdRequest request) {
        return evaluationTaskService.generateReport(request);
    }

    @PostMapping("getReport")
    @Operation(summary = "获取已经冻结的评测报告")
    @CheckPermission(PermissionConstant.MODEL_EVAL_TASK_LIST)
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<EvaluationReport> getReport(@RequestBody @Valid EvaluationTaskIdRequest request) {
        return evaluationTaskService.getReport(request);
    }
}
