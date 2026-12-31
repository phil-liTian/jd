package com.jd.mallcoo.service.service.inference.invoker;

import cn.hutool.core.convert.Convert;
import cn.hutool.core.date.DateUtil;
import com.alibaba.fastjson2.JSON;
import com.jd.mallcoo.common.enums.model.CapabilityEnum;
import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.enums.model.ApiClientTypeEnum;
import com.jd.mallcoo.pojo.mongo.model.InvokeConfig;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;
import com.jd.mallcoo.service.contract.InferenceRequest;
import okhttp3.OkHttpClient;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.ai.chat.messages.SystemMessage;
import org.springframework.ai.chat.messages.UserMessage;
import org.springframework.ai.chat.model.ChatResponse;
import org.springframework.ai.chat.prompt.Prompt;
import org.springframework.ai.content.Media;
import org.springframework.ai.openai.OpenAiChatModel;
import org.springframework.ai.openai.OpenAiChatOptions;
import org.springframework.ai.openai.api.OpenAiApi;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.core.io.ByteArrayResource;
import org.springframework.http.client.OkHttp3ClientHttpRequestFactory;
import org.springframework.retry.support.RetryTemplate;
import org.springframework.stereotype.Component;
import org.springframework.util.MimeType;
import org.springframework.util.MimeTypeUtils;
import org.springframework.web.client.RestClient;

import java.util.ArrayList;
import java.util.Date;
import java.util.List;
import java.util.Map;
import java.util.concurrent.ConcurrentHashMap;
import java.util.concurrent.TimeUnit;

import static cn.hutool.core.date.DatePattern.NORM_DATETIME_PATTERN;

/**
 * OpenAI Completions 调用器（chat 调用）。
 * prompt 从 version.userMessage/systemMessage 取；返回 chat 文本不解包。
 *
 * <p>性能优化：底座改用共享 OkHttp 连接池（原先每次 new SimpleClientHttpRequestFactory 无连接池），
 * per-version 超时用 newBuilder 派生。</p>
 *
 * @author mallcoo
 */
@Component
public class OpenAiCompletionsInvoker implements ModelInvoker {
    private static final Logger logger = LoggerFactory.getLogger(OpenAiCompletionsInvoker.class);
    private static final MimeType IMAGE_MIME = MimeType.valueOf(MimeTypeUtils.IMAGE_JPEG_VALUE);

    @Autowired
    @Qualifier("invokerHttpClient")
    private OkHttpClient okHttpClient;

    /**
     * ChatModel 实例缓存：versionId → (配置指纹, 实例)。
     * 配置变更时指纹变化触发重建，避免每请求重建 OpenAiApi/RestClient/ChatModel。
     * 连接池由共享 okHttpClient 提供，缓存实例仅固化 per-version 超时与 API 配置。
     */
    private final ConcurrentHashMap<Long, CachedChatModel> chatModelCache = new ConcurrentHashMap<>();

    /**
     * 缓存条目：配置指纹 + ChatModel 实例
     */
    private static final class CachedChatModel {
        private final String fingerprint;
        private final OpenAiChatModel model;

        private CachedChatModel(String fingerprint, OpenAiChatModel model) {
            this.fingerprint = fingerprint;
            this.model = model;
        }
    }

    @Override
    public ApiClientTypeEnum apiClientType() {
        return ApiClientTypeEnum.OPEN_AI_COMPLETIONS;
    }

    @Override
    public VersionInvokeResult invoke(ModelEngineVersion version, InferenceRequest request, String capabilityCode) {
        try {
            OpenAiChatModel chatModel = getOrBuildChatModel(version);
            UserMessage userMessage = buildUserMessage(request, version.getUserMessage(), capabilityCode);
            SystemMessage systemMessage = SystemMessage.builder().text(version.getSystemMessage()).build();
            long startNanos = System.nanoTime();
            ChatResponse response = chatModel.call(new Prompt(List.of(systemMessage, userMessage)));
            long elapsedMs = (System.nanoTime() - startNanos) / 1_000_000;
            logger.info("模型调用耗时 modelVersionId={}, apiUrl={}, elapsedMs={}", version.getModelName(), version.getApiUrl(), elapsedMs);
            String content = response.getResult().getOutput().getText();
            logger.debug("模型调用成功 modelVersionId={}, content={}", version.getId(), content);
            return VersionInvokeResult.success(content);
        } catch (Exception e) {
            logger.error("模型调用失败 modelVersionId={}, apiUrl={}", version.getId(), version.getApiUrl(), e);
            return VersionInvokeResult.fail(CodeEnum.MODEL_RESPONSE_ERROR.getCode());
        }
    }

    /**
     * 取缓存 ChatModel，配置指纹变化时重建（api_url/api_key/model_key/超时 决定实例）。
     */
    private OpenAiChatModel getOrBuildChatModel(ModelEngineVersion version) {
        String fingerprint = buildFingerprint(version);
        CachedChatModel cached = chatModelCache.get(version.getId());
        if (cached != null && cached.fingerprint.equals(fingerprint)) {
            return cached.model;
        }
        OpenAiChatModel model = buildChatModel(version);
        chatModelCache.put(version.getId(), new CachedChatModel(fingerprint, model));
        return model;
    }

    /**
     * 影响 ChatModel 构建的配置指纹（这些变化才需重建实例）
     */
    private String buildFingerprint(ModelEngineVersion version) {
        return String.join("|",
                Convert.toStr(version.getApiUrl()),
                Convert.toStr(version.getApiKey()),
                Convert.toStr(version.getModelKey()),
                JSON.toJSONString(version.getInvokeConfig()));
    }

    /**
     * 构造 OpenAiChatModel（共享 OkHttp 连接池，per-version 配置派生）
     */
    private OpenAiChatModel buildChatModel(ModelEngineVersion version) {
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

        OpenAiChatOptions.Builder optionsBuilder = OpenAiChatOptions.builder()
                .model(version.getModelKey())
                .topP(cfg.getTopP())
                .temperature(cfg.getTemperature())
                .maxTokens(cfg.getMaxTokens())
                .streamUsage(cfg.getStreamUsage())
                .extraBody(Map.of(
                        "top_k", cfg.getTopK(),
                        "chat_template_kwargs", Map.of("enable_thinking", cfg.getEnableThinking())));
        if (cfg.getStopSequences() != null && !cfg.getStopSequences().isEmpty()) {
            optionsBuilder.stop(cfg.getStopSequences());
        }

        return OpenAiChatModel.builder()
                .openAiApi(api)
                .defaultOptions(optionsBuilder.build())
                .retryTemplate(RetryTemplate.builder().maxAttempts(cfg.getRetryAttempts()).build())
                .build();
    }

    /**
     * 构造多模态 UserMessage（主图 + 可选对比图 + version.userMessage 文本）
     */
    private UserMessage buildUserMessage(InferenceRequest request, String promptText, String capabilityCode) {
        List<Media> mediaList = new ArrayList<>();
        byte[] imageBytes = request.getImageByteData();
        if (imageBytes != null && imageBytes.length > 0) {
            mediaList.add(new Media(IMAGE_MIME, new ByteArrayResource(imageBytes)));
        }
        byte[] compareImageBytes = request.getCompareImageByteData();
        if (compareImageBytes != null && compareImageBytes.length > 0) {
            mediaList.add(new Media(IMAGE_MIME, new ByteArrayResource(compareImageBytes)));
        }
        // 格式化
        promptText = format(promptText, capabilityCode);
        return UserMessage.builder().text(promptText).media(mediaList).build();
    }

    private String format(String promptText, String capabilityCode) {
        // 针对大模型防伪，日期进行格式化
        if (CapabilityEnum.DETECTION.getCode().equals(capabilityCode)) {
            return promptText.replace("{datetime}", DateUtil.format(new Date(), NORM_DATETIME_PATTERN));
        }

        return promptText;
    }
}
