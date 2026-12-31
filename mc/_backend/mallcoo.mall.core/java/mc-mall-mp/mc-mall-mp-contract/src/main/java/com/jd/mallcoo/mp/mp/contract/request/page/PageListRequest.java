package com.jd.mallcoo.mp.mp.contract.request.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 页面列表查询请求DTO
 * 对应 pageListView / pageLogListView 方法参数
 * 前端 PageListView 发送大写 MallId，故增加 setMallId 别名以兼容 @ModelAttribute 绑定
 */
@Data
@Schema(description = "页面列表查询请求")
public class PageListRequest {

    @JsonProperty("MallID")
    @Schema(description = "商场ID", required = true)
    private Long mallID;

    @JsonProperty("PlatForm")
    @Schema(description = "平台类型", required = true)
    private Integer platForm;

    @JsonProperty("PageType")
    @Schema(description = "页面类型", required = true)
    private Integer pageType;

    @JsonProperty("Sf")
    @Schema(description = "排序字段")
    private String sf;

    @JsonProperty("Sd")
    @Schema(description = "排序方向")
    private String sd;

    @JsonProperty("JsFunc")
    @Schema(description = "JS回调函数")
    private String jsFunc;

    @JsonProperty("PageIndex")
    @Schema(description = "页码", example = "1")
    private Integer pageIndex;

    @JsonProperty("PageSize")
    @Schema(description = "每页大小", example = "10")
    private Integer pageSize;

    @JsonProperty("IsAppIdSetting")
    @Schema(description = "是否AppID设置")
    private Boolean isAppIdSetting;

    /**
     * 别名 setter：兼容前端 PageListView 发送的大写 MallId 入参（@ModelAttribute 按属性名大小写敏感绑定）
     */
    public void setMallId(Long mallId) {
        this.mallID = mallId;
    }
}
