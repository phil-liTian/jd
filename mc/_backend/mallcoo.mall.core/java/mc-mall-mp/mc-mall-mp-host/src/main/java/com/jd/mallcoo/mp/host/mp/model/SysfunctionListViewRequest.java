package com.jd.mallcoo.mp.host.mp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 系统功能列表视图请求
 * 对应 .NET: Mc.Mall.MP.WebSite.Models.SysfunctionListViewRequest
 */
@Data
@Schema(description = "系统功能列表视图请求")
public class SysfunctionListViewRequest {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("Type")
    @Schema(description = "类型")
    private Integer type;

    @JsonProperty("Keyword")
    @Schema(description = "关键字")
    private String keyword;

    @JsonProperty("JsFunc")
    @Schema(description = "JS函数")
    private String jsFunc;

    @JsonProperty("CategoryId")
    @Schema(description = "分类ID")
    private Long categoryId;

    @JsonProperty("DataType")
    @Schema(description = "数据类型")
    private Integer dataType;

    @JsonProperty("PageIndex")
    @Schema(description = "页码")
    private Integer pageIndex = 1;

    @JsonProperty("PageSize")
    @Schema(description = "页大小")
    private Integer pageSize = 10;

    @JsonProperty("ShopID")
    @Schema(description = "商户ID")
    private Long shopID;

    @JsonProperty("ChannelID")
    @Schema(description = "商品库ID")
    private Long channelID;

    @JsonProperty("ShowHide")
    @Schema(description = "显示隐藏数据")
    private Boolean showHide = true;

    @JsonProperty("WechatTotalCount")
    @Schema(description = "微信客服总数")
    private Long wechatTotalCount;

    @JsonProperty("WechatCustomes")
    @Schema(description = "微信客服列表")
    private java.util.List<Object> wechatCustomes;

    public SysfunctionListViewRequest() {
        this.pageIndex = 1;
        this.pageSize = 10;
        this.showHide = true;
    }
}
