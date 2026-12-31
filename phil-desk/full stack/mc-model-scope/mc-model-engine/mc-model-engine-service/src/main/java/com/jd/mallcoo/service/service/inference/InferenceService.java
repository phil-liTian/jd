package com.jd.mallcoo.service.service.inference;

import com.jd.mallcoo.common.utils.AsyncUtil;
import com.jd.mallcoo.common.utils.ImageUtil;
import com.jd.mallcoo.service.contract.FieldResult;
import com.jd.mallcoo.service.contract.InferenceRequest;
import com.jd.mallcoo.service.contract.InferenceResponse;
import com.jd.mallcoo.service.service.capability.CapabilityIdResolver;
import com.jd.mallcoo.service.service.inference.idempotent.IdempotentService;
import com.jd.mallcoo.service.service.inference.invoker.ModelInvokerService;
import com.jd.mallcoo.service.service.inference.metadata.MetadataPersistenceService;
import com.jd.mallcoo.service.service.inference.parser.OutputFieldFilter;
import com.jd.mallcoo.service.service.inference.parser.ResponseParserService;
import com.jd.mallcoo.service.service.inference.router.PlanRouting;
import com.jd.mallcoo.service.service.inference.router.RouteResolutionService;
import com.jd.mallcoo.service.service.inference.strategy.FieldConverters;
import com.jd.mallcoo.service.service.inference.validation.InferenceValidationService;
import com.jd.mallcoo.service.utils.StatusAggregatorUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.Map;

/**
 * 识别主流程编排（校验 → 幂等 → capabilityId → 路由 → 调用 → 解析 → 落库 → 幂等回填）
 * 限流获取下沉至 ModelInvokerService（逐版本 acquire，超时转字段 FAILED，不整笔 429）。
 *
 * @author mallcoo
 */
@Service
public class InferenceService {

    @Autowired
    private InferenceValidationService validationService;
    @Autowired
    private CapabilityIdResolver capabilityIdResolver;
    @Autowired
    private IdempotentService idempotentService;
    @Autowired
    private RouteResolutionService routeResolutionService;
    @Autowired
    private ModelInvokerService modelInvokerService;
    @Autowired
    private ResponseParserService responseParserService;
    @Autowired
    private MetadataPersistenceService metadataPersistenceService;
    @Autowired
    @org.springframework.beans.factory.annotation.Qualifier("lightweightExecutor")
    private java.util.concurrent.Executor lightweightExecutor;

    /**
     * 识别主流程
     *
     * @param capabilityCode 能力域 code（Controller 层常量）
     * @param request        识别请求
     */
    public InferenceResponse infer(String capabilityCode, InferenceRequest request) {
        // 1. 输入校验（失败抛 BizException，由 Controller 边界统一转 BizResult）
        validationService.validate(request);
        // 2. capabilityCode → capabilityId（Redis 缓存 5min）
        var capabilityId = capabilityIdResolver.resolveId(capabilityCode);
        // 3. 幂等前置检查（命中已完成结果直接返回；占位中抛 BizException 429；首次返回 null 继续）
        //    旋转后移至此之后：幂等命中（重复 orderNo）直接返回缓存，不碰图片，省 CPU
        var cached = idempotentService.check(request.getOrderNo(), capabilityCode);
        if (cached != null) {
            return cached;
        }
        // 3.1 旋转角处理（仅幂等未命中才执行；模型角度+人工角度合并为单次解码/编码）
        dealRotateAngle(request);
        // 4. 根据 sourceType 分流路由解析
        PlanRouting planRouting = routeResolutionService.getPlanRouteBySource(request, capabilityId);
        // 5. 按 model_version_id 分组并发调用（fail-soft：限流超时/调用失败版本仅标记该版本，不中断其他版本）
        var invokeResults = modelInvokerService.invoke(planRouting, capabilityId, capabilityCode, request);
        // 6. 响应解析（按 valueExtractType+mappingField 提取，字段状态 SUCCESS/FAILED）
        var response = responseParserService.parse(invokeResults, planRouting, request);
        // 6.1 数据转换/递补（仅 CHECK 和 DETECTION 能力域有转换器，其余 no-op）
        FieldConverters.byCode(capabilityCode).ifPresent(c -> c.convert(response.getFields()));
        // 7. 状态聚合（全 SUCCESS→SUCCESS；混合→PARTIAL；全 FAILED→FAILED）——用全量字段（含 saveOnly）
        Map<String, FieldResult> fullFields = response.getFields();
        StatusAggregatorUtil.Result aggregated = StatusAggregatorUtil.aggregate(fullFields.values().stream().map(FieldResult::getStatus).toList(),
                fullFields.values().stream().map(FieldResult::getErrorCode).toList());
        response.setStatus(aggregated.getStatus());
        // 8. 元数据落库（用全量字段：saveOnly 字段照常落库；捕获局部引用避免与下方输出过滤竞态）
        String errorCode = aggregated.getErrorCode();
        AsyncUtil.run(() -> metadataPersistenceService.save(planRouting, capabilityId, fullFields, request,
                aggregated.getStatus(), errorCode), lightweightExecutor);
        // 9. 输出过滤：剔除 saveOnly 字段（只保存不输出），返回/幂等缓存都基于过滤后结果
        response.setFields(OutputFieldFilter.filter(fullFields));
        // 10. 幂等完成回填（仅 SUCCESS 写键，PARTIAL/FAILED 删占位释放重试窗口）
        idempotentService.complete(request.getOrderNo(), capabilityCode, response);
        // 11. 组装返回
        return response;
    }

    private void dealRotateAngle(InferenceRequest request) {
        // 转角：模型角度 + 人工角度合并为单次旋转（对齐 joy_ocr_common receipt_service 处理顺序，正角度逆时针）
        request.setImageByteData(ImageUtil.rotate(
                request.getImageByteData(), request.getRotateAngle(), request.getManualRotateAngle()));
    }
}
