package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.time.LocalDateTime;

/**
 * 商户活动审核入参
 */
@Data
@Schema(description = "商户列表请求")
public class MerchantListRequest {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 一级分类ID
     */
    @JsonProperty("CategoryID")
    @Schema(description = "一级分类ID")
    private Long categoryID;

    /**
     * 二级分类ID
     */
    @JsonProperty("SubCategoryID")
    @Schema(description = "二级分类ID")
    private Long subCategoryID;

    /**
     * 商户名称
     */
    @JsonProperty("ShopName")
    @Schema(description = "商户名称")
    private String shopName;

    /**
     * 活动开始时间
     */
    @JsonProperty("StartTime")
    @Schema(description = "活动开始时间")
    private LocalDateTime startTime;

    /**
     * 活动结束时间
     */
    @JsonProperty("EndTime")
    @Schema(description = "活动结束时间")
    private LocalDateTime endTime;

    /**
     * 活动名称
     */
    @JsonProperty("Name")
    @Schema(description = "活动名称")
    private String name;

    /**
     * 活动ID
     */
    @JsonProperty("ActID")
    @Schema(description = "活动ID")
    private Long actID = 0L;

    /**
     * 审核状态【0、全部；1、待审核；2、已上线；3、已下线；4、审核驳回；】
     */
    @JsonProperty("ExamineStatus")
    @Schema(description = "审核状态【0、全部；1、待审核；2、已上线；3、已下线；4、审核驳回；】")
    private Integer examineStatus;

    /**
     * 活动阶段【0、全部；1、即将开始；2、进行中；3、已结束】
     */
    @JsonProperty("ActType")
    @Schema(description = "活动阶段【0、全部；1、即将开始；2、进行中；3、已结束】")
    private Integer actType;

    /**
     * 场次类型[0、全部；1、单场次；2、多场次；3、周期性]
     */
    @JsonProperty("SessionType")
    @Schema(description = "场次类型[0、全部；1、单场次；2、多场次；3、周期性]")
    private Integer sessionType;

    /**
     * js方法
     */
    @JsonProperty("JsFunc")
    @Schema(description = "js方法")
    private String jsFunc;

    /**
     * 第几页
     */
    @JsonProperty("PageIndex")
    @Schema(description = "第几页")
    private Integer pageIndex = 1;

    /**
     * 每页数据
     */
    @JsonProperty("PageSize")
    @Schema(description = "每页数据")
    private Integer pageSize = 10;
}
