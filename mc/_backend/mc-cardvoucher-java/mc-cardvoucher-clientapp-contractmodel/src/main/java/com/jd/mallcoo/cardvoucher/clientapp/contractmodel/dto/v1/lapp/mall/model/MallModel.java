package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.mall.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商场
 */
@Data
public class MallModel {

    @JsonProperty("ID")
    @Schema(description = "商场ID")
    private Long id;

    /**
     * 名称
     */
    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;

    /**
     * 英文名称
     */
    @JsonProperty("ENName")
    @Schema(description = "英文名称")
    private String enName;

    /**
     * 地址
     */
    @JsonProperty("Address")
    @Schema(description = "地址")
    private String address;

    /**
     * 所在区县
     */
    @JsonProperty("District")
    @Schema(description = "所在区县")
    private String district;

    /**
     * 联系电话
     */
    @JsonProperty("Telphone")
    @Schema(description = "联系电话")
    private String telphone;

    /**
     * LOGO
     */
    @JsonProperty("Logo")
    @Schema(description = "LOGO")
    private String logo;

    /**
     * 商城图片
     */
    @JsonProperty("Photo")
    @Schema(description = "商城图片")
    private String photo;

    /**
     * 所在城市
     */
    @JsonProperty("City")
    @Schema(description = "所在城市")
    private String city;

    /**
     * 简介
     */
    @JsonProperty("Desc")
    @Schema(description = "简介")
    private String desc;
}
