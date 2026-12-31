package com.jd.mallcoo.mp.controller;

import com.jd.mallcoo.auth.CheckModelScopePermission;
import com.jd.mallcoo.auth.ModelScopePermission;
import com.jd.mallcoo.mp.contract.request.ModelEngineVersionListRequest;
import com.jd.mallcoo.mp.contract.response.ModelEngineVersionDto;
import com.jd.mallcoo.mp.service.ModelEngineVersionService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.utils.PermissionConstant;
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

import java.util.List;

/** mc-model-eval 内的模型引擎版本查询接口。 */
@Validated
@RestController
@Tag(name = "模型评估 - 模型选择")
@RequestMapping("model-eval/model-engine-versions")
public class ModelEngineVersionController {
    @Resource
    private ModelEngineVersionService modelEngineVersionService;

    @PostMapping("all")
    @Operation(summary = "按评估类型和模型名称查询模型版本")
    @CheckPermission(PermissionConstant.MODEL_VERSION_LIST)
    @CheckModelScopePermission(ModelScopePermission.READ)
    public BizResult<List<ModelEngineVersionDto>> getAll(
            @RequestBody @Valid ModelEngineVersionListRequest request) {
        return modelEngineVersionService.getAll(request);
    }
}
