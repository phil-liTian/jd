package com.jd.mallcoo.service.service.inference.invoker;

import cn.hutool.core.convert.Convert;
import com.alibaba.fastjson2.JSON;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.model.ApiClientTypeEnum;
import com.jd.mallcoo.pojo.mongo.model.InvokeConfig;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.service.contract.InferenceRequest;
import okhttp3.OkHttpClient;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.ai.document.MetadataMode;
import org.springframework.ai.openai.OpenAiEmbeddingModel;
import org.springframework.ai.openai.OpenAiEmbeddingOptions;
import org.springframework.ai.openai.api.OpenAiApi;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.http.client.OkHttp3ClientHttpRequestFactory;
import org.springframework.retry.support.RetryTemplate;
import org.springframework.stereotype.Component;
import org.springframework.web.client.RestClient;

import java.util.Base64;
import java.util.HashMap;
import java.util.Map;
import java.util.concurrent.ConcurrentHashMap;
import java.util.concurrent.TimeUnit;

/**
 * OpenAI Embedding 调用器（openai 标准 /v1/embeddings）。
 * 规整返回：float[] 向量 → {"embedding":[...]} 供 parser 按 mappingField 提取。
 *
 * <p>性能优化：底座改用共享 OkHttp 连接池（原先每次 new SimpleClientHttpRequestFactory 无连接池），
 * per-version 超时用 newBuilder 派生。EmbeddingModel 按 versionId + 配置指纹缓存，
 * 配置变更时重建，避免每请求重建 OpenAiApi/RestClient/EmbeddingModel。</p>
 *
 * @author mallcoo
 */
@Component
public class OpenAiEmbeddingInvoker implements ModelInvoker {
    private static final Logger logger = LoggerFactory.getLogger(OpenAiEmbeddingInvoker.class);

    @Autowired
    @Qualifier("invokerHttpClient")
    private OkHttpClient okHttpClient;

    /**
     * EmbeddingModel 实例缓存：versionId → (配置指纹, 实例)。
     * 配置变更时指纹变化触发重建，避免每请求重建 OpenAiApi/RestClient/EmbeddingModel。
     */
    private final ConcurrentHashMap<Long, CachedEmbeddingModel> embeddingModelCache = new ConcurrentHashMap<>();

    /** 缓存条目：配置指纹 + EmbeddingModel 实例 */
    private static final class CachedEmbeddingModel {
        private final String fingerprint;
        private final OpenAiEmbeddingModel model;

        private CachedEmbeddingModel(String fingerprint, OpenAiEmbeddingModel model) {
            this.fingerprint = fingerprint;
            this.model = model;
        }
    }

    @Override
    public ApiClientTypeEnum apiClientType() {
        return ApiClientTypeEnum.OPEN_AI_EMBEDDING;
    }

    @Override
    public VersionInvokeResult invoke(ModelEngineVersion version, InferenceRequest request, String capabilityCode) {
        try {
            OpenAiEmbeddingModel embeddingModel = getOrBuildEmbeddingModel(version);
            // spring-ai embed() 仅接受 String，byte[] → base64 String 传入（本调用器唯一保留的转换处）
            float[] vector = embeddingModel.embed(Base64.getEncoder().encodeToString(request.getImageByteData()));
            String content = normalizeEmbedding(vector);
            logger.debug("embedding 调用成功 modelVersionId={}, dims={}", version.getId(), vector.length);
            return VersionInvokeResult.success(content);
        } catch (Exception e) {
            logger.error("embedding 调用失败 modelVersionId={}, apiUrl={}", version.getId(), version.getApiUrl(), e);
            return VersionInvokeResult.fail(CodeEnum.MODEL_RESPONSE_ERROR.getCode());
        }
    }

    /**
     * 取缓存 EmbeddingModel，配置指纹变化时重建（api_url/api_key/model_key/超时 决定实例）。
     */
    private OpenAiEmbeddingModel getOrBuildEmbeddingModel(ModelEngineVersion version) {
        String fingerprint = buildFingerprint(version);
        CachedEmbeddingModel cached = embeddingModelCache.get(version.getId());
        if (cached != null && cached.fingerprint.equals(fingerprint)) {
            return cached.model;
        }
        OpenAiEmbeddingModel model = buildEmbeddingModel(version);
        embeddingModelCache.put(version.getId(), new CachedEmbeddingModel(fingerprint, model));
        return model;
    }

    /**
     * 影响 EmbeddingModel 构建的配置指纹（这些变化才需重建实例）
     */
    private String buildFingerprint(ModelEngineVersion version) {
        return String.join("|",
                Convert.toStr(version.getApiUrl()),
                Convert.toStr(version.getApiKey()),
                Convert.toStr(version.getModelKey()),
                JSON.toJSONString(version.getInvokeConfig()));
    }

    /**
     * 构造 OpenAiEmbeddingModel（共享 OkHttp 连接池，per-version 配置派生）
     */
    private OpenAiEmbeddingModel buildEmbeddingModel(ModelEngineVersion version) {
        InvokeConfig cfg = version.getInvokeConfig() != null
                ? version.getInvokeConfig().mergeDefaults() : new InvokeConfig().mergeDefaults();

        // 共享连接池的 client 派生 per-version 超时（newBuilder 共享连接池，开销极小）
        OkHttpClient client = okHttpClient.newBuilder()
                .connectTimeout(cfg.getConnectTimeout(), TimeUnit.MILLISECONDS)
                .readTimeout(cfg.getReadTimeout(), TimeUnit.MILLISECONDS)
                .writeTimeout(cfg.getWriteTimeout(), TimeUnit.MILLISECONDS)
                .build();
        OkHttp3ClientHttpRequestFactory requestFactory = new OkHttp3ClientHttpRequestFactory(client);

        RestClient.Builder restClientBuilder = RestClient.builder()
                .requestFactory(requestFactory)
                .baseUrl(version.getApiUrl());

        OpenAiApi api = OpenAiApi.builder()
                .baseUrl(version.getApiUrl())
                .apiKey(version.getApiKey())
                .restClientBuilder(restClientBuilder)
                .build();

        OpenAiEmbeddingOptions options = OpenAiEmbeddingOptions.builder()
                .model(version.getModelKey())
                .build();

        return new OpenAiEmbeddingModel(api, MetadataMode.EMBED, options,
                RetryTemplate.builder().maxAttempts(1).build());
    }

    /**
     * 规整 float[] 向量为 {"embedding":[...]} JSON
     */
    private String normalizeEmbedding(float[] vector) {
        Map<String, Object> result = new HashMap<>(1);
        result.put("embedding", vector);
        return JSON.toJSONString(result);
    }
}
