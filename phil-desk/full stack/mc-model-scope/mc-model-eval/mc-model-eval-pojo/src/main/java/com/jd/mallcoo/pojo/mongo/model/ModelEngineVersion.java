package com.jd.mallcoo.pojo.mongo.model;

import com.jd.mallcoo.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 模型引擎版本实体。
 *
 * <p>与 mc-model-engine 中的同名 POJO 保持一致，用于读取共享 MongoDB 集合。</p>
 */
@Document(collection = "model_engine_version")
public class ModelEngineVersion extends BaseEntity {
    @Field("capability_ids")
    private List<Long> capabilityIds;
    @Field("field_codes")
    private List<FieldDTO> fieldCodes;
    @Field("version")
    private String version;
    @Field("external_version")
    private String externalVersion;
    @Field("model_name")
    private String modelName;
    @Field("api_url")
    private String apiUrl;
    @Field("api_key")
    private String apiKey;
    @Field("rate_limit")
    private Integer rateLimit;
    @Field("connect_timeout")
    private Integer connectTimeout;
    @Field("read_timeout")
    private Integer readTimeout;
    @Field("description")
    private String description;
    @Field("status")
    private Integer status;

    @Field("model_key")
    private String modelKey;

    @Field("user_message")
    private String userMessage;

    @Field("system_message")
    private String systemMessage;

    @Field("api_client_type")
    private Integer apiClientType;

    @Field("value_extract_type")
    private Integer valueExtractType;

    public List<Long> getCapabilityIds() { return capabilityIds; }
    public void setCapabilityIds(List<Long> capabilityIds) { this.capabilityIds = capabilityIds; }
    public List<FieldDTO> getFieldCodes() { return fieldCodes; }
    public void setFieldCodes(List<FieldDTO> fieldCodes) { this.fieldCodes = fieldCodes; }
    public String getVersion() { return version; }
    public void setVersion(String version) { this.version = version; }
    public String getExternalVersion() { return externalVersion; }
    public void setExternalVersion(String externalVersion) { this.externalVersion = externalVersion; }
    public String getModelName() { return modelName; }
    public void setModelName(String modelName) { this.modelName = modelName; }
    public String getApiUrl() { return apiUrl; }
    public void setApiUrl(String apiUrl) { this.apiUrl = apiUrl; }
    public String getApiKey() { return apiKey; }
    public void setApiKey(String apiKey) { this.apiKey = apiKey; }
    public Integer getRateLimit() { return rateLimit; }
    public void setRateLimit(Integer rateLimit) { this.rateLimit = rateLimit; }
    public Integer getConnectTimeout() { return connectTimeout; }
    public void setConnectTimeout(Integer connectTimeout) { this.connectTimeout = connectTimeout; }
    public Integer getReadTimeout() { return readTimeout; }
    public void setReadTimeout(Integer readTimeout) { this.readTimeout = readTimeout; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }

    public String getModelKey() { return modelKey; }
    public void setModelKey(String modelKey) { this.modelKey = modelKey; }

    public String getUserMessage() { return userMessage; }
    public void setUserMessage(String userMessage) { this.userMessage = userMessage; }

    public String getSystemMessage() { return systemMessage; }
    public void setSystemMessage(String systemMessage) { this.systemMessage = systemMessage; }

    public Integer getApiClientType() { return apiClientType; }
    public void setApiClientType(Integer apiClientType) { this.apiClientType = apiClientType; }

    public Integer getValueExtractType() { return valueExtractType; }
    public void setValueExtractType(Integer valueExtractType) { this.valueExtractType = valueExtractType; }
}
