package com.jd.mallcoo.mp.controller;

import com.jd.mallcoo.mp.contract.request.GroundTruthBatchCallbackRequest;
import com.jd.mallcoo.mp.contract.request.GroundTruthCallbackAppendRequest;
import com.jd.mallcoo.mp.contract.request.GroundTruthCallbackBeginRequest;
import com.jd.mallcoo.mp.contract.request.GroundTruthCallbackCompleteRequest;
import com.jd.mallcoo.mp.contract.response.GroundTruthBatchCallbackResult;
import com.jd.mallcoo.mp.service.AnnotationCallbackService;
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

@Validated
@RestController
@Tag(name = "模型评估 - 标注回流")
@RequestMapping("model-eval/annotation")
public class AnnotationCallbackController {
    @Resource
    private AnnotationCallbackService annotationCallbackService;

    @PostMapping("groundTruthCallbackBegin")
    @Operation(summary = "开始分块回流人工真值")
    public BizResult<Long> begin(
            @RequestBody @Valid GroundTruthCallbackBeginRequest request) {
        return annotationCallbackService.begin(request);
    }

    @PostMapping("groundTruthCallbackAppend")
    @Operation(summary = "追加一批暂存人工真值")
    public BizResult<Long> append(
            @RequestBody @Valid GroundTruthCallbackAppendRequest request) {
        return annotationCallbackService.append(request);
    }

    @PostMapping("groundTruthCallbackComplete")
    @Operation(summary = "完成回流并异步冻结人工真值")
    public BizResult<Long> complete(
            @RequestBody @Valid GroundTruthCallbackCompleteRequest request) {
        return annotationCallbackService.complete(request);
    }

    @PostMapping("groundTruthBatchCallback")
    @Operation(summary = "兼容旧调用方一次性回流人工真值")
    public BizResult<GroundTruthBatchCallbackResult> callback(
            @RequestBody @Valid GroundTruthBatchCallbackRequest request) {
        return annotationCallbackService.callback(request);
    }
}
