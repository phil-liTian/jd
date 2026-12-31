package com.jd.mallcoo.mp.controller;

import com.jd.mallcoo.auth.CheckModelScopePermission;
import com.jd.mallcoo.auth.ModelScopePermission;
import com.jd.mallcoo.common.Pager;
import com.jd.mallcoo.common.annotation.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.utils.PermissionConstant;
import com.jd.mallcoo.mp.contract.response.EvaluationSetDto;
import com.jd.mallcoo.mp.contract.response.EvaluationSetItemDto;
import com.jd.mallcoo.mp.contract.request.EvaluationSetCreateRequest;
import com.jd.mallcoo.mp.contract.request.EvaluationSetDeriveRequest;
import com.jd.mallcoo.mp.contract.request.EvaluationSetIdRequest;
import com.jd.mallcoo.mp.contract.request.EvaluationSetItemIdRequest;
import com.jd.mallcoo.mp.contract.request.EvaluationSetItemListRequest;
import com.jd.mallcoo.mp.contract.request.EvaluationSetListRequest;
import com.jd.mallcoo.mp.contract.request.OnlineEvaluationSetCreateRequest;
import com.jd.mallcoo.mp.contract.request.OnlineEvaluationSetRetryRequest;
import com.jd.mallcoo.mp.contract.request.ManualEvaluationSetCreateRequest;
import com.jd.mallcoo.mp.contract.request.ManualEvaluationSetRetryRequest;
import com.jd.mallcoo.mp.service.EvaluationSetService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import jakarta.annotation.Resource;
import jakarta.validation.Valid;
import org.springframework.http.ContentDisposition;
import org.springframework.http.HttpHeaders;
import org.springframework.http.MediaType;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestPart;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;
import org.springframework.web.multipart.MultipartFile;
import jakarta.servlet.http.HttpServletResponse;

import java.io.IOException;
import java.io.InputStream;
import java.nio.charset.StandardCharsets;
import java.util.List;

/**
 * 评测集管理
 */
@Validated
@RestController
@Tag(name = "模型评估 - 评测集")
@RequestMapping("model-eval/evaluation-sets")
public class EvaluationSetController {

    @Resource
    private EvaluationSetService evaluationSetService;

    @PostMapping(value = "create", consumes = MediaType.MULTIPART_FORM_DATA_VALUE)
    @Operation(summary = "通过 Excel 文件创建评测集")
    @CheckPermission(PermissionConstant.MODEL_EVAL_SET_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Long> create(
            @RequestPart("request") @Valid EvaluationSetCreateRequest request,
            @RequestPart(value = "file", required = false) MultipartFile file) {
        return evaluationSetService.create(request, file);
    }

    @PostMapping("createOnline")
    @Operation(summary = "创建在线评测集")
    @CheckPermission(PermissionConstant.MODEL_EVAL_SET_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Long> createOnline(@RequestBody @Valid OnlineEvaluationSetCreateRequest request) {
        return evaluationSetService.createOnline(request);
    }

    @PostMapping("retryOnline")
    @Operation(summary = "重试在线评测集导入")
    @CheckPermission(PermissionConstant.MODEL_EVAL_SET_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> retryOnline(@RequestBody @Valid OnlineEvaluationSetRetryRequest request) {
        return evaluationSetService.retryOnline(request);
    }

    @PostMapping("createManualOnline")
    @Operation(summary = "通过 Doris 最终人工识别结果创建评测集")
    @CheckPermission(PermissionConstant.MODEL_EVAL_SET_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Long> createManualOnline(
            @RequestBody @Valid ManualEvaluationSetCreateRequest request) {
        return evaluationSetService.createManualOnline(request);
    }

    @PostMapping("retryManualOnline")
    @Operation(summary = "重试线上人工识别评测集导入")
    @CheckPermission(PermissionConstant.MODEL_EVAL_SET_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> retryManualOnline(
            @RequestBody @Valid ManualEvaluationSetRetryRequest request) {
        return evaluationSetService.retryManualOnline(request);
    }

    @PostMapping("delete")
    @Operation(summary = "逻辑删除评测集")
    @CheckPermission(PermissionConstant.MODEL_EVAL_SET_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Void> delete(@RequestBody @Valid EvaluationSetIdRequest request) {
        return evaluationSetService.delete(request);
    }

    @GetMapping(value = "download", produces = MediaType.APPLICATION_OCTET_STREAM_VALUE)
    @Operation(summary = "下载评测集源文件")
    @IgnoreResponseBodyAdvice
    @CheckPermission(PermissionConstant.MODEL_EVAL_SET_LIST)
    @CheckModelScopePermission(ModelScopePermission.EXPORT)
    public void download(@RequestParam("setId") Long setId, HttpServletResponse response)
            throws IOException {
        var storedObject = evaluationSetService.openSourceFile(setId);
        if (storedObject == null) {
            response.sendError(HttpServletResponse.SC_NOT_FOUND, "评测集源文件不存在");
            return;
        }
        response.setContentType(storedObject.contentType());
        response.setContentLengthLong(storedObject.contentLength());
        response.setHeader(HttpHeaders.CONTENT_DISPOSITION, ContentDisposition.attachment()
                .filename(storedObject.fileName(), StandardCharsets.UTF_8)
                .build().toString());
        response.setHeader(HttpHeaders.CACHE_CONTROL, "no-store");
        try (InputStream inputStream = storedObject.inputStream()) {
            var outputStream = response.getOutputStream();
            var buffer = new byte[64 * 1024];
            int read;
            while ((read = inputStream.read(buffer)) != -1) {
                outputStream.write(buffer, 0, read);
            }
            outputStream.flush();
        }
    }

    @PostMapping("generateSourceFile")
    @Operation(summary = "异步生成线上评测集源文件")
    @CheckPermission(PermissionConstant.MODEL_EVAL_SET_EDIT)
    public BizResult<Void> generateSourceFile(
            @RequestBody @Valid EvaluationSetIdRequest request) {
        return evaluationSetService.generateSourceFile(request);
    }

    @PostMapping("getById")
    @Operation(summary = "获取评测集详情")
    @CheckPermission(PermissionConstant.MODEL_EVAL_SET_LIST)
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<EvaluationSetDto> getById(@RequestBody @Valid EvaluationSetIdRequest request) {
        return evaluationSetService.getById(request);
    }

    @PostMapping("list")
    @Operation(summary = "分页查询评测集")
    @CheckPermission(PermissionConstant.MODEL_EVAL_SET_LIST)
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<Pager<EvaluationSetDto>> getList(@RequestBody @Valid EvaluationSetListRequest request) {
        return evaluationSetService.getList(request);
    }

    @PostMapping("all")
    @Operation(summary = "获取全部评测集")
    @CheckPermission(PermissionConstant.MODEL_EVAL_SET_LIST)
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<List<EvaluationSetDto>> getAll() {
        return evaluationSetService.getAll();
    }

    @PostMapping("itemGetById")
    @Operation(summary = "获取评测集样本详情")
    @CheckPermission(PermissionConstant.MODEL_EVAL_SET_LIST)
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<EvaluationSetItemDto> getItem(@RequestBody @Valid EvaluationSetItemIdRequest request) {
        return evaluationSetService.getItem(request);
    }

    @PostMapping("itemList")
    @Operation(summary = "分页查询评测集样本")
    @CheckPermission(PermissionConstant.MODEL_EVAL_SET_LIST)
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<Pager<EvaluationSetItemDto>> getItemList(
            @RequestBody @Valid EvaluationSetItemListRequest request) {
        return evaluationSetService.getItemList(request);
    }

    @PostMapping("derive")
    @Operation(summary = "异步迭代新评测集")
    @CheckPermission(PermissionConstant.MODEL_EVAL_SET_EDIT)
    @CheckModelScopePermission(ModelScopePermission.WRITE)
    public BizResult<Long> derive(@RequestBody @Valid EvaluationSetDeriveRequest request) {
        return evaluationSetService.derive(request);
    }
}
