package com.jd.mallcoo.mp.contract.vo;

import com.jd.mallcoo.mp.contract.base.BaseDTO;
import com.jd.mallcoo.pojo.mongo.model.FieldDTO;
import com.jd.mallcoo.pojo.mongo.model.InvokeConfig;
import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

/**
 * 模型版本Vo
 *
 * @author mallcoo
 */
public class VersionVo extends BaseDTO {

    /** ID */
    @Schema(description = "ID")
    private Long id;

    /** 能力域ID列表 */
    @Schema(description = "能力域ID列表")
    private List<Long> capabilityIds;

    /** 字段列表（code + 映射字段名 + 输出字段名） */
    @Schema(description = "字段列表（code + 映射字段名 + 输出字段名）")
    private List<FieldDTO> fieldCodes;

    /** 版本号 */
    @Schema(description = "版本号")
    private String version;

    /** 外部版本号 */
    @Schema(description = "外部版本号")
    private String externalVersion;

    /** 模型名称 */
    @Schema(description = "模型名称")
    private String modelName;

    /** 模型标识 */
    @Schema(description = "模型标识")
    private String modelKey;

    /** API地址 */
    @Schema(description = "API地址")
    private String apiUrl;

    /** API密钥 */
    @Schema(description = "API密钥")
    private String apiKey;

    /** 调用参数配置（HTTP 超时、限流、LLM 采样参数、重试等） */
    @Schema(description = "调用参数配置（HTTP 超时、限流、LLM 采样参数、重试等）")
    private InvokeConfig invokeConfig;

    /** 接口协议类型（1=openai-completions 2=openai-embedding 3=mallcoo-api 4=paddleocr） */
    @Schema(description = "接口协议类型（1=openai-completions 2=openai-embedding 3=mallcoo-api 4=paddleocr）")
    private Integer apiClientType;

    /** 用户消息（prompt） */
    @Schema(description = "用户消息（prompt）")
    private String userMessage;

    /** 系统消息（prompt） */
    @Schema(description = "系统消息（prompt）")
    private String systemMessage;

    /** 字段提取类型（1=json 2=string） */
    @Schema(description = "字段提取类型（1=json 2=string）")
    private Integer valueExtractType;

    /** 描述 */
    @Schema(description = "描述")
    private String description;

    /** 状态 */
    @Schema(description = "状态")
    private Integer status;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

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

    public String getModelKey() {
        return modelKey;
    }

    public void setModelKey(String modelKey) {
        this.modelKey = modelKey;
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

    public Integer getApiClientType() {
        return apiClientType;
    }

    public void setApiClientType(Integer apiClientType) {
        this.apiClientType = apiClientType;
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
}
