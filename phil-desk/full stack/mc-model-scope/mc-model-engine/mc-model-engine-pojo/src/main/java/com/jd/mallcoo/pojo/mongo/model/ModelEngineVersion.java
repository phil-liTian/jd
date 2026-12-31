package com.jd.mallcoo.pojo.mongo.model;

import com.jd.mallcoo.common.enums.model.ValueExtractTypeEnum;
import com.jd.mallcoo.common.enums.model.ApiClientTypeEnum;
import com.jd.mallcoo.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 模型引擎版本实体
 *
 * @author mallcoo
 */
@Document(collection = "model_engine_version")
public class ModelEngineVersion extends BaseEntity {
    /**
     * 能力域ID列表（原生数组）
     */
    @Field("capability_ids")
    private List<Long> capabilityIds;

    /**
     * 字段code列表（原生数组）
     */
    @Field("field_codes")
    private List<FieldDTO> fieldCodes;

    /**
     * 版本号
     */
    @Field("version")
    private String version;

    /**
     * 外部版本号
     */
    @Field("external_version")
    private String externalVersion;

    /**
     * 模型名称
     */
    @Field("model_name")
    private String modelName;

    /**
     * API地址
     */
    @Field("api_url")
    private String apiUrl;

    /**
     * API密钥
     */
    @Field("api_key")
    private String apiKey;

    /**
     * 描述
     */
    @Field("description")
    private String description;

    /**
     * 状态，VersionStatusEnum.code
     */
    @Field("status")
    private Integer status;

    /**
     * 模型名称
     */
    @Field("model_key")
    private String modelKey;

    /**
     * 用户消息
     */
    @Field("user_message")
    private String userMessage;

    /**
     * 系统消息
     */
    @Field("system_message")
    private String systemMessage;

    /**
     * 接口协议类型
     * @see ApiClientTypeEnum
     */
    @Field("api_client_type")
    private Integer apiClientType;

    /**
     * 字段提取类型
     * @see ValueExtractTypeEnum
     */
    @Field("value_extract_type")
    private Integer valueExtractType;

    /**
     * 调用参数配置（HTTP 超时、限流、LLM 采样参数、重试等）
     */
    @Field("invoke_config")
    private InvokeConfig invokeConfig;

    public List<Long> getCapabilityIds() {
        return capabilityIds;
    }

    public void setCapabilityIds(List<Long> capabilityIds) {
        this.capabilityIds = capabilityIds;
    }

    public List<FieldDTO> getFieldCodes() {
        return fieldCodes;
    }

    public void setFieldCodes(List<FieldDTO> fieldCodes) {
        this.fieldCodes = fieldCodes;
    }

    public String getVersion() {
        return version;
    }

    public void setVersion(String version) {
        this.version = version;
    }

    public String getExternalVersion() {
        return externalVersion;
    }

    public void setExternalVersion(String externalVersion) {
        this.externalVersion = externalVersion;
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

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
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

    public Integer getApiClientType() {
        return apiClientType;
    }

    public void setApiClientType(Integer apiClientType) {
        this.apiClientType = apiClientType;
    }

    public Integer getValueExtractType() {
        return valueExtractType;
    }

    public void setValueExtractType(Integer valueExtractType) {
        this.valueExtractType = valueExtractType;
    }
}
