package com.jd.mallcoo.service.controller;

import com.jd.mallcoo.common.enums.model.CapabilityEnum;
import com.jd.mallcoo.common.utils.BizResultUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.service.contract.InferenceRequest;
import com.jd.mallcoo.service.contract.InferenceResponse;
import com.jd.mallcoo.service.service.inference.InferenceService;
import jakarta.validation.Valid;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 识别网关 Controller（按 CapabilityEnum 枚举动态路由，单一 handler 覆盖全部能力域）
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/inference")
public class InferenceController {
    @Autowired
    private InferenceService inferenceService;

    /**
     * 识别接口：endpoint 由 {@link CapabilityEnum} 枚举定义，未知端点抛 MODEL_CAPABILITY_NOT_FOUND。
     */
    @PostMapping("/{endpoint}")
    public BizResult<InferenceResponse> infer(@PathVariable String endpoint, @RequestBody @Valid InferenceRequest request) {
        String capabilityCode = CapabilityEnum.byEndpoint(endpoint).getCode();
        return BizResultUtil.success(inferenceService.infer(capabilityCode, request));
    }
}
