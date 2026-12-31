package com.jd.mallcoo.custom.core.client.useridentity.dto;

/**
 * 可用身份类型（名称+编码）
 */
public class AvailableIdentityTypeDTO {

    /** 身份类型编码 */
    private String code;

    /** 身份类型名称 */
    private String name;

    public String getCode() { return code; }
    public void setCode(String code) { this.code = code; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
}
