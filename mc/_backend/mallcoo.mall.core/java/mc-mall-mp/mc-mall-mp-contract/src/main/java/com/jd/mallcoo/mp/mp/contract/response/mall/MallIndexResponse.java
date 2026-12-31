package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.response.IndexSummaryModel;
import com.jd.mallcoo.mp.mp.contract.response.TodoItem;
import com.jd.mallcoo.mp.mp.contract.response.mallgroup.MallDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 商场首页响应DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商场首页响应")
public class MallIndexResponse {

    @JsonProperty("IsIndex")
    @Schema(description = "是否首页")
    private Boolean isIndex;

    @JsonProperty("Mall")
    @Schema(description = "商场信息")
    private MallDTO mall;

    @JsonProperty("IsMallUser")
    @Schema(description = "是否商场用户")
    private Boolean isMallUser;

    @JsonProperty("IsShopUser")
    @Schema(description = "是否商户用户")
    private Boolean isShopUser;

    @JsonProperty("IsShopUserType")
    @Schema(description = "是否门店用户")
    private Boolean isShopUserType;

    @JsonProperty("Weixin")
    @Schema(description = "微信二维码")
    private String weixin;

    @JsonProperty("Maintenance")
    @Schema(description = "维保信息")
    private MaintenanceDto maintenance;

    @JsonProperty("IndexSummaryData")
    @Schema(description = "首页统计数据")
    private IndexSummaryModel indexSummaryData;

    @JsonProperty("CommonFunctions")
    @Schema(description = "常用功能")
    private TemplateDto commonFunctions;

    @JsonProperty("TodoItemList")
    @Schema(description = "待处理事项列表")
    private List<TodoItem> todoItemList;

    @JsonProperty("IsAppSetted")
    @Schema(description = "是否已配置App")
    private Boolean isAppSetted;

    @JsonProperty("NewsList")
    @Schema(description = "新闻公告列表")
    private List<NewsDto> newsList;

    @JsonProperty("View")
    @Schema(description = "视图名称")
    private String view;

    @JsonProperty("Redirect")
    @Schema(description = "重定向URL")
    private String redirect;

    @JsonProperty("Success")
    @Schema(description = "是否成功")
    private Boolean success;

    @JsonProperty("Err")
    @Schema(description = "错误信息")
    private String err;
}
