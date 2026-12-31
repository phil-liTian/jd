package com.jd.mallcoo.custom.mpcore.client.useridentity.dto;

/**
 * 可用身份类型（名称+编码）
 */
public class AvailableIdentityTypeDTO {

    /** 身份类型编码 */
    private String code;

    /** 身份类型名称 */
    private String name;

    /** 是否已配置（前端用于禁用选择） */
    private Boolean isConfigured;

    public String getCode() { return code; }
    public void setCode(String code) { this.code = code; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Boolean getIsConfigured() { return isConfigured; }
    public void setIsConfigured(Boolean isConfigured) { this.isConfigured = isConfigured; }
}
