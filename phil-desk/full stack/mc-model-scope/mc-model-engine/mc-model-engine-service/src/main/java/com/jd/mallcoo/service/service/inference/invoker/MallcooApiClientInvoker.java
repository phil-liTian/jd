package com.jd.mallcoo.service.service.inference.invoker;

import cn.hutool.core.convert.Convert;
import com.alibaba.fastjson2.JSON;
import com.alibaba.fastjson2.JSONObject;
import com.jd.mallcoo.common.enums.model.CapabilityEnum;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.model.ApiClientTypeEnum;
import com.jd.mallcoo.common.utils.MultipartUtil;
import com.jd.mallcoo.pojo.mongo.model.InvokeConfig;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.service.contract.InferenceRequest;
import okhttp3.MultipartBody;
import okhttp3.OkHttpClient;
import okhttp3.Request;
import okhttp3.Response;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.stereotype.Component;

import java.util.concurrent.TimeUnit;

/**
 * Mallcoo API 调用器（自定义 {"m":1,"d":{...}} 协议）。
 * 按 capabilityCode 二次路由：category=单图，similarity=双图+角度。
 *
 * @author mallcoo
 */
@Component
public class MallcooApiClientInvoker implements ModelInvoker {
    private static final Logger logger = LoggerFactory.getLogger(MallcooApiClientInvoker.class);
    private static final int SUCCESS_FLAG = 1;

    @Autowired
    @Qualifier("invokerHttpClient")
    private OkHttpClient okHttpClient;

    @Override
    public ApiClientTypeEnum apiClientType() {
        return ApiClientTypeEnum.MALLCOO_API;
    }

    @Override
    public VersionInvokeResult invoke(ModelEngineVersion version, InferenceRequest request, String capabilityCode) {
        try {
            MultipartBody.Builder bodyBuilder = buildRequest(version, request, capabilityCode);
            Request httpRequest = new Request.Builder()
                    .url(version.getApiUrl())
                    .addHeader("Authorization", version.getApiKey())
                    .post(bodyBuilder.build())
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
                    logger.error("mallcooClient 调用 HTTP 失败 modelVersionId={}, apiUrl={}, code={}, raw={}", version.getId(), version.getApiUrl(), response.code(), raw);
                    return VersionInvokeResult.fail(CodeEnum.MODEL_RESPONSE_ERROR.getCode());
                }
                return parseResponse(raw, version);
            }
        } catch (Exception e) {
            logger.error("mallcooClient 调用失败 modelVersionId={}, apiUrl={}", version.getId(), version.getApiUrl(), e);
            return VersionInvokeResult.fail(CodeEnum.MODEL_RESPONSE_ERROR.getCode());
        }
    }

    /**
     * 按 capabilityCode 构造 multipart 请求体。
     */
    private MultipartBody.Builder buildRequest(ModelEngineVersion version, InferenceRequest request, String capabilityCode) {
        byte[] imageBytes = request.getImageByteData();
        MultipartBody.Builder builder = new MultipartBody.Builder().setType(MultipartBody.FORM);
        if (CapabilityEnum.SIMILARITY.getCode().equals(capabilityCode)) {
            // similarity：双图 + 角度
            builder.addPart(MultipartUtil.getFilePart(imageBytes, "image1"));
            byte[] compareImageBytes = request.getCompareImageByteData();
            if (compareImageBytes != null) {
                builder.addPart(MultipartUtil.getFilePart(compareImageBytes, "image2"));
            }
            builder.addFormDataPart("rotateAngle", Convert.toStr(request.getRotateAngle()));
            builder.addFormDataPart("manualRotateAngle", Convert.toStr(request.getManualRotateAngle()));
        } else {
            // category（及未识别的 mallcoo 能力域）：单图 + model
            builder.addPart(MultipartUtil.getImagePart(imageBytes));
            builder.addFormDataPart("model", version.getModelKey());
        }
        return builder;
    }

    /**
     * 解析 {"m":1,"d":{...}}：校验 m==1，解包 d 为干净业务 JSON。
     */
    private VersionInvokeResult parseResponse(String raw, ModelEngineVersion version) {
        JSONObject root = JSON.parseObject(raw);
        if (root == null) {
            logger.warn("mallcoo 响应解析失败 modelVersionId={}, raw={}", version.getId(), raw);
            return VersionInvokeResult.fail(CodeEnum.MODEL_RESPONSE_PARSE_ERROR.getCode());
        }
        Integer m = root.getInteger("m");
        if (m == null || m != SUCCESS_FLAG) {
            logger.error("mallcoo 调用业务失败 modelVersionId={}, m={}", version.getId(), m);
            return VersionInvokeResult.fail(CodeEnum.MODEL_RESPONSE_ERROR.getCode());
        }
        Object d = root.get("d");
        // 规整为干净业务 JSON（d 内容序列化），parser 按 mappingField 从中提取
        return VersionInvokeResult.success(JSON.toJSONString(d));
    }
}
