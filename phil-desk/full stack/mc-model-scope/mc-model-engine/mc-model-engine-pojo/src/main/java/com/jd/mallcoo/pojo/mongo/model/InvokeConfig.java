package com.jd.mallcoo.pojo.mongo.model;

import java.util.List;

/**
 * 模型调用参数配置（嵌入 ModelEngineVersion 的子文档）。
 * <p>
 * 收拢所有 per-version 调用参数：HTTP 超时、限流、LLM 采样参数、重试等。
 * null 字段在 Invoker 侧通过 {@link #mergeDefaults()} 补齐默认值。
 * </p>
 *
 * @author mallcoo
 */
public class InvokeConfig {

    /** 连接超时（毫秒），null 默认 3000 */
    private Integer connectTimeout;

    /** 读取超时（毫秒），null 默认 10000 */
    private Integer readTimeout;

    /** 写入超时（毫秒），null 默认 60000 */
    private Integer writeTimeout;

    /** 限流QPS（null=不限流） */
    private Integer rateLimit;

    /** 核采样概率上界，null 默认 1.0 */
    private Double topP;

    /** 采样温度，null 默认 0.0 */
    private Double temperature;

    /** 最大生成 token 数，null 默认 2000 */
    private Integer maxTokens;

    /** top_k 采样参数（vLLM 贪婪解码快路径），null 默认 1 */
    private Integer topK;

    /** 是否启用思维链，null 默认 false */
    private Boolean enableThinking;

    /** 是否在响应中返回 usage，null 默认 false */
    private Boolean streamUsage;

    /** 重试次数，null 默认 1 */
    private Integer retryAttempts;

    /** 停止序列（null=不设） */
    private List<String> stopSequences;

    public Integer getConnectTimeout() {
        return connectTimeout;
    }

    public void setConnectTimeout(Integer connectTimeout) {
        this.connectTimeout = connectTimeout;
    }

    public Integer getReadTimeout() {
        return readTimeout;
    }

    public void setReadTimeout(Integer readTimeout) {
        this.readTimeout = readTimeout;
    }

    public Integer getWriteTimeout() {
        return writeTimeout;
    }

    public void setWriteTimeout(Integer writeTimeout) {
        this.writeTimeout = writeTimeout;
    }

    public Integer getRateLimit() {
        return rateLimit;
    }

    public void setRateLimit(Integer rateLimit) {
        this.rateLimit = rateLimit;
    }

    public Double getTopP() {
        return topP;
    }

    public void setTopP(Double topP) {
        this.topP = topP;
    }

    public Double getTemperature() {
        return temperature;
    }

    public void setTemperature(Double temperature) {
        this.temperature = temperature;
    }

    public Integer getMaxTokens() {
        return maxTokens;
    }

    public void setMaxTokens(Integer maxTokens) {
        this.maxTokens = maxTokens;
    }

    public Integer getTopK() {
        return topK;
    }

    public void setTopK(Integer topK) {
        this.topK = topK;
    }

    public Boolean getEnableThinking() {
        return enableThinking;
    }

    public void setEnableThinking(Boolean enableThinking) {
        this.enableThinking = enableThinking;
    }

    public Boolean getStreamUsage() {
        return streamUsage;
    }

    public void setStreamUsage(Boolean streamUsage) {
        this.streamUsage = streamUsage;
    }

    public Integer getRetryAttempts() {
        return retryAttempts;
    }

    public void setRetryAttempts(Integer retryAttempts) {
        this.retryAttempts = retryAttempts;
    }

    public List<String> getStopSequences() {
        return stopSequences;
    }

    public void setStopSequences(List<String> stopSequences) {
        this.stopSequences = stopSequences;
    }

    // ===== 默认值常量 =====

    public static final int DEFAULT_CONNECT_TIMEOUT = 3000;
    public static final int DEFAULT_READ_TIMEOUT = 30000;
    public static final int DEFAULT_WRITE_TIMEOUT = 60000;
    public static final double DEFAULT_TOP_P = 1.0;
    public static final double DEFAULT_TEMPERATURE = 0.0;
    public static final int DEFAULT_MAX_TOKENS = 2000;
    public static final int DEFAULT_TOP_K = 1;
    public static final boolean DEFAULT_ENABLE_THINKING = false;
    public static final boolean DEFAULT_STREAM_USAGE = false;
    public static final int DEFAULT_RETRY_ATTEMPTS = 1;

    /**
     * 返回填充了默认值的新实例（null 字段用默认值补齐）。
     * 原实例不被修改；stopSequences 为 null 时保持 null（表示不设停止序列）。
     *
     * @return 所有字段非 null 的新 InvokeConfig（stopSequences 除外）
     */
    public InvokeConfig mergeDefaults() {
        InvokeConfig merged = new InvokeConfig();
        merged.connectTimeout = connectTimeout != null ? connectTimeout : DEFAULT_CONNECT_TIMEOUT;
        merged.readTimeout = readTimeout != null ? readTimeout : DEFAULT_READ_TIMEOUT;
        merged.writeTimeout = writeTimeout != null ? writeTimeout : DEFAULT_WRITE_TIMEOUT;
        merged.rateLimit = rateLimit;
        merged.topP = topP != null ? topP : DEFAULT_TOP_P;
        merged.temperature = temperature != null ? temperature : DEFAULT_TEMPERATURE;
        merged.maxTokens = maxTokens != null ? maxTokens : DEFAULT_MAX_TOKENS;
        merged.topK = topK != null ? topK : DEFAULT_TOP_K;
        merged.enableThinking = enableThinking != null ? enableThinking : DEFAULT_ENABLE_THINKING;
        merged.streamUsage = streamUsage != null ? streamUsage : DEFAULT_STREAM_USAGE;
        merged.retryAttempts = retryAttempts != null ? retryAttempts : DEFAULT_RETRY_ATTEMPTS;
        merged.stopSequences = stopSequences;
        return merged;
    }
}
