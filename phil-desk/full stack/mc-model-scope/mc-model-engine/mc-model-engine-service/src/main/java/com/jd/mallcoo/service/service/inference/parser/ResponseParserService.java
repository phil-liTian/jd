package com.jd.mallcoo.service.service.inference.parser;

import cn.hutool.core.collection.CollUtil;
import cn.hutool.core.convert.Convert;
import cn.hutool.core.util.StrUtil;
import com.fasterxml.jackson.databind.JsonNode;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.model.RecognitionStatusEnum;
import com.jd.mallcoo.common.enums.model.ValueExtractTypeEnum;
import com.jd.mallcoo.common.exception.BizException;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.service.contract.FieldResult;
import com.jd.mallcoo.service.contract.InferenceRequest;
import com.jd.mallcoo.service.contract.InferenceResponse;
import com.jd.mallcoo.service.service.inference.invoker.VersionInvokeResult;
import com.jd.mallcoo.service.service.inference.router.PlanRouting;
import com.jd.mallcoo.service.service.inference.router.RoutingDomain;
import com.jd.mallcoo.service.service.inference.router.RoutingField;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Service;

import java.util.*;

/**
 * 响应解析（按 out_field 从 content JSON 顶层 key 提取，null 不阻断）
 *
 * @author mallcoo
 */
@Service
public class ResponseParserService {
    private static final Logger logger = LoggerFactory.getLogger(ResponseParserService.class);

    /**
     * 解析模型返回，组装 InferenceResponse（fail-soft：失败版本字段标 FAILED+errorCode）
     *
     * @param versionResults modelVersionId → 单版本调用结果（成功 content / 失败 errorCode）
     * @param planRouting    路由（提供字段级 planVersion/routeVersion/modelVersion）
     * @param request        原始请求（日志上下文）
     */
    public InferenceResponse parse(Map<Long, VersionInvokeResult> versionResults, PlanRouting planRouting,
                                   InferenceRequest request) {
        if (versionResults == null || versionResults.isEmpty()) {
            throw new BizException(CodeEnum.MODEL_RESPONSE_ERROR.getCode(), "模型无响应内容");
        }
        // 1. 收集本能力域全部字段 + 预建 fieldCode→routeVersion 索引
        List<RoutingField> fields = new ArrayList<>();
        Map<Integer, String> routeVersionByFieldCode = new HashMap<>();
        for (RoutingDomain domain : planRouting.getDomains()) {
            for (RoutingField rf : domain.getFields()) {
                fields.add(rf);
                routeVersionByFieldCode.putIfAbsent(rf.getFieldCode(), domain.getRouteVersion());
            }
        }
        if (CollUtil.isEmpty(fields)) {
            throw new BizException(CodeEnum.MODEL_PLAN_ROUTING_EMPTY);
        }
        // 2. 成功版本 content 解析为 JsonNode；调用失败或解析失败统一记为版本级失败 errorCode
        Map<Long, JsonNode> parsedByVersion = new LinkedHashMap<>();
        Map<Long, Integer> versionErrors = new LinkedHashMap<>();
        for (Map.Entry<Long, VersionInvokeResult> entry : versionResults.entrySet()) {
            VersionInvokeResult vr = entry.getValue();
            if (!vr.isSuccess()) {
                versionErrors.put(entry.getKey(), vr.getErrorCode());
                continue;
            }
            JsonNode root = JsonUtil.string2Obj(vr.getContent(), JsonNode.class);
            if (root == null) {
                logger.warn("响应解析失败 modelVersionId={}, orderNo={}", entry.getKey(), request.getOrderNo());
                versionErrors.put(entry.getKey(), CodeEnum.MODEL_RESPONSE_PARSE_ERROR.getCode());
            } else {
                parsedByVersion.put(entry.getKey(), root);
            }
        }
        // 3. 逐字段赋值：版本成功→提取值+SUCCESS，版本失败→null+FAILED+errorCode
        InferenceResponse response = new InferenceResponse();
        Map<String, FieldResult> result = new LinkedHashMap<>();
        for (RoutingField field : fields) {
            Integer errorCode = versionErrors.get(field.getSnapshot().getModelVersionId());
            FieldResult fieldResult = new FieldResult();
            fieldResult.setPlanVersion(planRouting.getPlanVersion());
            fieldResult.setRouteVersion(routeVersionByFieldCode.get(field.getFieldCode()));
            fieldResult.setModelVersion(field.getSnapshot().getModelVersion());
            fieldResult.setSaveOnly(field.isSaveOnly());
            if (errorCode != null) {
                fieldResult.setValue(null);
                fieldResult.setStatus(RecognitionStatusEnum.FAILED.getCode());
                fieldResult.setErrorCode(Convert.toStr(errorCode));
            } else {
                JsonNode root = parsedByVersion.get(field.getSnapshot().getModelVersionId());
                fieldResult.setValue(extractValue(root, field));
                fieldResult.setStatus(RecognitionStatusEnum.SUCCESS.getCode());
            }
            result.put(field.getOutField(), fieldResult);
        }
        response.setFields(result);
        return response;
    }

    /**
     * 按 valueExtractType 提取字段值。
     * JSON：按 mappingField 取 key（mappingField 为 null 时取整个 content，等价旧逻辑）
     * STRING：content 整体作为值，忽略 mappingField
     */
    private Object extractValue(JsonNode root, RoutingField field) {
        if (root == null || root.isNull()) {
            return null;
        }
        Integer extractType = field.getSnapshot().getValueExtractType() != null
                ? field.getSnapshot().getValueExtractType() : ValueExtractTypeEnum.JSON.getCode();
        if (ValueExtractTypeEnum.JSON.getCode().equals(extractType)) {
            JsonNode target = StrUtil.isBlank(field.getMappingField())
                    ? root : root.get(field.getMappingField());
            return toPlainValue(target);
        }
        // STRING：content 整体作为值
        return toPlainValue(root);
    }

    /**
     * JsonNode → 普通值（数字取数值原样、字符串取文本、布尔取布尔、null 返回 null）
     */
    private Object toPlainValue(JsonNode node) {
        if (node == null || node.isNull()) {
            return null;
        }
        if (node.isNumber()) {
            return node.numberValue();
        }
        if (node.isTextual()) {
            return node.textValue();
        }
        if (node.isBoolean()) {
            return node.booleanValue();
        }
        return node.toString();
    }
}
