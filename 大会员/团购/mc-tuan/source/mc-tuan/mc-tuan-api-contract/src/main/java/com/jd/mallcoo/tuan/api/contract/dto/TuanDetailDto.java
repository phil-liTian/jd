package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.util.List;

@EqualsAndHashCode(callSuper = true)
@Data
public class TuanDetailDto extends TuanDto {
    @Schema(description = "购买须知")
    @JsonProperty("Readme")
    private String readme;

    @Schema(description = "团购说明")
    @JsonProperty("Detail")
    private String detail;

    @Schema(description = "图片地址")
    @JsonProperty("SharePicture")
    private String sharePicture;

    @Schema(description = "标题")
    @JsonProperty("ShareTitle")
    private String shareTitle;

    @Schema(description = "内容")
    @JsonProperty("ShareContent")
    private String shareContent;

    @Schema(description = "版本")
    @JsonProperty("Version")
    private int version;

    @Schema(description = "会员卡类型")
    @JsonProperty("CardTypes")
    private List<String> cardTypes;

    @Schema(description = "买家留言标题")
    @JsonProperty("BuyerMsgTitle")
    private String buyerMsgTitle;

    @Schema(description = "买家留言提示文案")
    @JsonProperty("BuyerMsgTip")
    private String buyerMsgTip;

    @Schema(description = "是否必须填写留言")
    @JsonProperty("BuyerMsgRequired")
    private boolean buyerMsgRequired;

    @Schema(description = "起购数量")
    @JsonProperty("BuyMinLimit")
    private int buyMinLimit;

    @Schema(description = "H5分享图片地址")
    @JsonProperty("HSharePicture")
    private String hSharePicture;

    @Schema(description = "H5分享标题")
    @JsonProperty("HShareTitle")
    private String hShareTitle;

    @Schema(description = "H5分享内容")
    @JsonProperty("HShareContent")
    private String hShareContent;

    @Schema(description = "是否支持用户转发和分享朋友圈")
    @JsonProperty("AllowShare")
    private boolean allowShare;
}
