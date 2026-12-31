package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商场初始化2请求
 */
@Data
@Schema(description = "商场初始化2请求")
public class MallInit2Request {

    /**
     * 商场ID
     */
    @JsonProperty("mallId")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 操作人用户名
     */
    @JsonProperty("userName")
    @Schema(description = "操作人用户名")
    private String userName;

    /**
     * 操作人用户ID
     */
    @JsonProperty("userId")
    @Schema(description = "操作人用户ID")
    private Long userID;

    /**
     * CRM类型
     */
    @JsonProperty("crmType")
    @Schema(description = "CRM类型")
    private int crmType;

    /**
     * 是否测试商场
     */
    @JsonProperty("isTest")
    @Schema(description = "是否测试商场")
    private boolean isTest;
}
