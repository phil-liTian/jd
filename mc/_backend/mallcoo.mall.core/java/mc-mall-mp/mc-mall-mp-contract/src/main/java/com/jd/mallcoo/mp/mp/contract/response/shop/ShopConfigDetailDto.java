package com.jd.mallcoo.mp.mp.contract.response.shop;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 商户配置详情DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商户配置详情")
public class ShopConfigDetailDto {

    @JsonProperty("ID")
    @Schema(description = "配置ID")
    private Long id;

    @JsonProperty("ShopID")
    @Schema(description = "商户ID")
    private Long shopID;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("PasswordForVerify")
    @Schema(description = "核销口令")
    private String passwordForVerify;

    @JsonProperty("IsComment")
    @Schema(description = "是否开启评论")
    private Boolean isComment;

    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    @JsonProperty("StatusDesc")
    @Schema(description = "状态描述")
    private String statusDesc;

    @JsonProperty("WeixinRelay")
    @Schema(description = "微信分享配置")
    private WeixinRelayDto weixinRelay;

    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    @JsonProperty("UpdateTime")
    @Schema(description = "更新时间")
    private LocalDateTime updateTime;

    @JsonProperty("Creator")
    @Schema(description = "创建人")
    private String creator;

    @JsonProperty("CreatorID")
    @Schema(description = "创建人ID")
    private Long creatorID;

    @JsonProperty("Updator")
    @Schema(description = "更新人")
    private String updator;

    @JsonProperty("UpdatorID")
    @Schema(description = "更新人ID")
    private Long updatorID;
}
