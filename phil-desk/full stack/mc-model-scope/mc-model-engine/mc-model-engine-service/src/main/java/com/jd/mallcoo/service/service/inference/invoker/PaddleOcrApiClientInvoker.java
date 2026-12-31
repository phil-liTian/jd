package com.jd.mallcoo.service.service.inference.invoker;

import cn.hutool.core.util.StrUtil;
import com.fasterxml.jackson.core.JsonProcessingException;
import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.fasterxml.jackson.databind.node.ObjectNode;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.model.ApiClientTypeEnum;
import com.jd.mallcoo.pojo.mongo.model.InvokeConfig;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.service.contract.InferenceRequest;
import okhttp3.*;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.stereotype.Component;

import java.util.Base64;
import java.util.concurrent.TimeUnit;
import java.util.stream.Collectors;
import java.util.stream.StreamSupport;

/**
 * PaddleOCR 通用 OCR 产线调用器（JSON 请求协议）。
 * 入参遵循 PaddleOCR serving HTTP API：file 为图片 base64，其余为 OCR 调参（取官方默认值）。
 *
 * @author mallcoo
 */
@Component
public class PaddleOcrApiClientInvoker implements ModelInvoker {
    private static final Logger logger = LoggerFactory.getLogger(PaddleOcrApiClientInvoker.class);
    private static final MediaType JSON_TYPE = MediaType.parse("application/json; charset=utf-8");

    /**
     * 图片文件类型：1 表示图像文件（含 TIFF）
     */
    private static final int FILE_TYPE_IMAGE = 1;

    @Autowired
    @Qualifier("invokerHttpClient")
    private OkHttpClient okHttpClient;

    private final ObjectMapper objectMapper = new ObjectMapper();

    @Override
    public ApiClientTypeEnum apiClientType() {
        return ApiClientTypeEnum.PADDLE_OCR;
    }

    @Override
    public VersionInvokeResult invoke(ModelEngineVersion version, InferenceRequest request, String capabilityCode) {
        try {
            RequestBody body = RequestBody.create(JSON_TYPE, buildRequest(request));
            Request httpRequest = new Request.Builder()
                    .url(version.getApiUrl())
                    .post(body)
                    .build();
            InvokeConfig cfg = version.getInvokeConfig() != null
                    ? version.getInvokeConfig().mergeDefaults() : new InvokeConfig().mergeDefaults();
            OkHttpClient callClient = okHttpClient.newBuilder()
                    .connectTimeout(cfg.getConnectTimeout(), TimeUnit.MILLISECONDS)
                    .readTimeout(cfg.getReadTimeout(), TimeUnit.MILLISECONDS)
                    .writeTimeout(cfg.getWriteTimeout(), TimeUnit.MILLISECONDS)
                    .build();
            try (Response response = callClient.newCall(httpRequest).execute()) {
                String raw = response.body() != null ? response.body().string() : null;
                if (!response.isSuccessful()) {
                    logger.error("PaddleOcrClient 调用 HTTP 失败 modelVersionId={}, apiUrl={}, code={}, raw={}", version.getId(), version.getApiUrl(), response.code(), raw);
                    return VersionInvokeResult.fail(CodeEnum.MODEL_RESPONSE_ERROR.getCode());
                }
                return parseResponse(raw, version);
            }
        } catch (Exception e) {
            logger.error("PaddleOcrClient 调用失败 modelVersionId={}, apiUrl={}", version.getId(), version.getApiUrl(), e);
            return VersionInvokeResult.fail(CodeEnum.MODEL_RESPONSE_ERROR.getCode());
        }
    }

    /**
     * 构造 PaddleOCR serving 请求 JSON：file 为图片 base64，OCR 调参取官方默认值。
     * 文档来源：PaddleOCR v3.x 通用 OCR 产线 HTTP API（raw.githubusercontent.com/PaddlePaddle/PaddleOCR main）。
     */
    private String buildRequest(InferenceRequest request) throws JsonProcessingException {
        ObjectNode body = objectMapper.createObjectNode();
        // file：图片内容的 Base64 编码（必填）
        byte[] imageBytes = request.getImageByteData();
        body.put("file", imageBytes != null ? Base64.getEncoder().encodeToString(imageBytes) : null);
        // fileType：1 表示图像文件
        body.put("fileType", FILE_TYPE_IMAGE);
        // 文档预处理开关（官方默认均为 true）
        body.put("useDocOrientationClassify", false);
        body.put("useDocUnwarping", true);
        body.put("useTextlineOrientation", false);
        // 文本检测参数（官方默认值）
        body.put("textDetLimitSideLen", 1960);
        body.put("textDetLimitType",  "max");
        body.put("textDetThresh", 0);
        body.put("textDetBoxThresh", 0);
        body.put("textDetUnclipRatio", 0);
        // 文本识别阈值（官方默认 0.0，即不设阈值，保留全部识别结果）
        body.put("textRecScoreThresh", 0.0);
        // 不返回文字框坐标、不返回可视化结果图，减少响应体积
        body.put("returnWordBox", false);
        body.put("visualize", false);
        return objectMapper.writeValueAsString(body);
    }

    /**
     * 解析响应：按 version.fieldCodes[0].mappingField 从 result.ocrResults[0].prunedResult 取目标字段。
     */
    private VersionInvokeResult parseResponse(String raw, ModelEngineVersion version) {
        try {
            JsonNode root = objectMapper.readTree(raw);
            String mappingField = version.getFieldCodes().get(0).getMappingField();
            JsonNode result = root.get("result").get("ocrResults").get(0).get("prunedResult").get(mappingField);
            String content = StreamSupport.stream(result.spliterator(), false).map(JsonNode::asText).filter(StrUtil::isNotBlank).collect(Collectors.joining(" "));
            return VersionInvokeResult.success(objectMapper.writeValueAsString(objectMapper.createObjectNode().put(mappingField, content)));
        } catch (Exception e) {
            logger.error("PaddleOcrClient 解析响应失败 modelVersionId={}, apiUrl={}", version.getId(), version.getApiUrl(), e);
            return VersionInvokeResult.fail(CodeEnum.MODEL_RESPONSE_ERROR.getCode());
        }
    }
}
