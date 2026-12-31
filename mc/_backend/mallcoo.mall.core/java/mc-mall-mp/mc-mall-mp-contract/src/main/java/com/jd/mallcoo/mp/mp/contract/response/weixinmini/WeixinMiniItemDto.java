package com.jd.mallcoo.mp.mp.contract.response.weixinmini;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.Date;

/**
 * 微信小程序列表项DTO
 */
@Data
@Schema(description = "微信小程序列表项")
public class WeixinMiniItemDto {

    @JsonProperty("ID")
    @Schema(description = "ID")
    private Long id;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("AppID")
    @Schema(description = "应用ID")
    private String appID;

    @JsonProperty("AppName")
    @Schema(description = "应用名称")
    private String appName;

    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private Date createTime;

    @JsonProperty("UpdateTime")
    @Schema(description = "更新时间")
    private Date updateTime;

    @JsonProperty("Creator")
    @Schema(description = "创建人")
    private String creator;

    @JsonProperty("Updator")
    @Schema(description = "更新人")
    private String updator;

    @JsonProperty("Remark")
    @Schema(description = "备注")
    private String remark;
}
