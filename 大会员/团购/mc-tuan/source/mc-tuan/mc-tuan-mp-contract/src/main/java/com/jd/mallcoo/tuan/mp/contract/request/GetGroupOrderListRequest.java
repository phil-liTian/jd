package com.jd.mallcoo.tuan.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class GetGroupOrderListRequest {

    /**
     * 商场Id
     */
    @JsonProperty("MallID")
    @Schema(description = "商场Id")
    private Long mallID;

    /**
     * 成团开始时间
     */
    @JsonProperty("BeginTime")
    @Schema(description = "成团开始时间")
    private String beginTime;

    /**
     * 成团结束时间
     */
    @JsonProperty("EndTime")
    @Schema(description = "成团结束时间")
    private String endTime;

    /**
     * 开团开始时间
     */
    @JsonProperty("OpenBeginTime")
    @Schema(description = "开团开始时间")
    private String openBeginTime;

    /**
     * 开团结束时间
     */
    @JsonProperty("OpenEndTime")
    @Schema(description = "开团结束时间")
    private String openEndTime;

    /**
     * 拼单编号
     */
    @JsonProperty("Id")
    @Schema(description = "拼单编号")
    private String id;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机号")
    private String mobile;

    /**
     * 拼主价类型
     */
    @JsonProperty("MasterPriceType")
    @Schema(description = "拼主价类型")
    private Integer masterPriceType;

    /**
     * 成团方式
     */
    @JsonProperty("FoundGroupWay")
    @Schema(description = "成团方式")
    private Integer foundGroupWay;

    /**
     * 拼团状态
     */
    @JsonProperty("GroupStatus")
    @Schema(description = "拼团状态")
    private Integer groupStatus;

    /**
     * 商品名称
     */
    @JsonProperty("GoodsName")
    @Schema(description = "商品名称")
    private String goodsName;

    /**
     * 页码
     */
    @JsonProperty("PageIndex")
    @Schema(description = "页码")
    private Integer pageIndex;

    /**
     * 每页条数
     */
    @JsonProperty("PageSize")
    @Schema(description = "每页条数")
    private Integer pageSize;

    /**
     * 关键字
     */
    @JsonProperty("Keyword")
    @Schema(description = "关键字")
    private String keyword;

    public GetGroupOrderListRequest() {
        this.pageIndex = 1;
        this.pageSize = 10;
    }
}