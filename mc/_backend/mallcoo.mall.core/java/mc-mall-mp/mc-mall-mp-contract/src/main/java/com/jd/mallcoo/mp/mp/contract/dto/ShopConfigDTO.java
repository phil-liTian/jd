package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商户配置DTO（用于接收前端JSON）
 * 使用 @JsonProperty 保持大驼峰命名
 */
@Data
@Schema(description = "商户配置DTO")
public class ShopConfigDTO {

    @Schema(description = "ID")
    @JsonProperty("ID")
    private Long id;

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallID;

    @Schema(description = "商户ID")
    @JsonProperty("ShopID")
    private Long shopID;

    @Schema(description = "核销口令")
    @JsonProperty("PasswordForVerify")
    private String passwordForVerify;

    @Schema(description = "是否开启评论")
    @JsonProperty("IsComment")
    private Boolean isComment;

    @Schema(description = "创建人ID")
    @JsonProperty("CreatorID")
    private Long creatorID;

    @Schema(description = "创建人")
    @JsonProperty("Creator")
    private String creator;

    @Schema(description = "创建时间")
    @JsonProperty("CreateTime")
    private String createTime;

    @Schema(description = "修改时间")
    @JsonProperty("UpdateTime")
    private String updateTime;

    @Schema(description = "修改人ID")
    @JsonProperty("UpdatorID")
    private Long updatorID;

    @Schema(description = "修改人")
    @JsonProperty("Updator")
    private String updator;

    @Schema(description = "商户状态")
    @JsonProperty("Status")
    private Integer status;
}