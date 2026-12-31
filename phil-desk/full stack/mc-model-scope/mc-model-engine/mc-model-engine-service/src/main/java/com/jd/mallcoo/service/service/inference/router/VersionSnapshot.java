package com.jd.mallcoo.service.service.inference.router;

import com.jd.mallcoo.pojo.mongo.model.InvokeConfig;
import com.jd.mallcoo.pojo.mongo.model.ModelEngineVersion;

/**
 * 版本级调用配置快照（随 plan_routing 缓存冗余，热路径不再回查 model_engine_version）。
 *
 * <p>把同一版本组内所有字段共享的版本级配置冻结成一份，组装处一行 {@link #from(ModelEngineVersion)}，
 * 消费处直接读取，消除 ModelEngineVersion→RoutingField→ModelEngineVersion 的三段字段搬运。</p>
 *
 * <p>上下线/配置变更由 mp 侧 evictPlansByVersionId 失效缓存保证一致。</p>
 *
 * @author mallcoo
 */
public class VersionSnapshot {

    /** 字段级版本落点ID */
    private Long modelVersionId;

    /** 模型版本号 */
    private String modelVersion;

    /** 模型名称（日志用） */
    private String modelName;

    /** 版本API地址 */
    private String apiUrl;

    /** 版本API密钥 */
    private String apiKey;

    /** 调用参数配置（HTTP 超时、限流、LLM 采样参数、重试等） */
    private InvokeConfig invokeConfig;

    /** 版本状态（VersionStatusEnum.code：0=DRAFT 1=ONLINE 2=OFFLINE），在线判定用 */
    private Integer status;

    /** 接口协议类型（ApiClientTypeEnum.code），选调用器用 */
    private Integer apiClientType;

    /** 模型标识（mallcoo/openai model 参数） */
    private String modelKey;

    /** 用户提示词（openai completions 用） */
    private String userMessage;

    /** 系统提示词（openai completions 用） */
    private String systemMessage;

    /** 字段提取类型（版本级冗余，ValueExtractTypeEnum.code：1=JSON 2=STRING） */
    private Integer valueExtractType;

    /**
     * 从 ModelEngineVersion 冻结一份版本级配置快照。
     */
    public static VersionSnapshot from(ModelEngineVersion version) {
        VersionSnapshot s = new VersionSnapshot();
        s.modelVersionId = version.getId();
        s.modelVersion = version.getVersion();
        s.modelName = version.getModelName();
        s.apiUrl = version.getApiUrl();
        s.apiKey = version.getApiKey();
        s.invokeConfig = version.getInvokeConfig();
        s.status = version.getStatus();
        s.apiClientType = version.getApiClientType();
        s.modelKey = version.getModelKey();
        s.userMessage = version.getUserMessage();
        s.systemMessage = version.getSystemMessage();
        s.valueExtractType = version.getValueExtractType();
        return s;
    }

    public Long getModelVersionId() {
        return modelVersionId;
    }

    public void setModelVersionId(Long modelVersionId) {
        this.modelVersionId = modelVersionId;
    }

    public String getModelVersion() {
        return modelVersion;
    }

    public void setModelVersion(String modelVersion) {
        this.modelVersion = modelVersion;
    }

    public String getModelName() {
        return modelName;
    }

    public void setModelName(String modelName) {
        this.modelName = modelName;
    }

    public String getApiUrl() {
        return apiUrl;
    }

    public void setApiUrl(String apiUrl) {
        this.apiUrl = apiUrl;
    }

    public String getApiKey() {
        return apiKey;
    }

    public void setApiKey(String apiKey) {
        this.apiKey = apiKey;
    }

    public InvokeConfig getInvokeConfig() {
        return invokeConfig;
    }

    public void setInvokeConfig(InvokeConfig invokeConfig) {
        this.invokeConfig = invokeConfig;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getApiClientType() {
        return apiClientType;
    }

    public void setApiClientType(Integer apiClientType) {
        this.apiClientType = apiClientType;
    }

    public String getModelKey() {
        return modelKey;
    }

    public void setModelKey(String modelKey) {
        this.modelKey = modelKey;
    }

    public String getUserMessage() {
        return userMessage;
    }

    public void setUserMessage(String userMessage) {
        this.userMessage = userMessage;
    }

    public String getSystemMessage() {
        return systemMessage;
    }

    public void setSystemMessage(String systemMessage) {
        this.systemMessage = systemMessage;
    }

    public Integer getValueExtractType() {
        return valueExtractType;
    }

    public void setValueExtractType(Integer valueExtractType) {
        this.valueExtractType = valueExtractType;
    }
}
