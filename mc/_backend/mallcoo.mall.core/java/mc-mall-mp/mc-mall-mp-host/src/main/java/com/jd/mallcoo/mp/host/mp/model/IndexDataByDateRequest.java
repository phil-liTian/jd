package com.jd.mallcoo.mp.host.mp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 按日期获取首页数据请求
 */
@Data
@Schema(description = "按日期获取首页数据请求")
public class IndexDataByDateRequest {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 类型 1|用户增长 2|会员增长 3|卡券发放张数 4|卡券核销张数 5|车场缴费笔数 6|团购订单人数 7|活动参与人数 8|优惠领取人数
     */
    @JsonProperty("Type")
    @Schema(description = "类型")
    private Integer type;

    /**
     * 开始时间
     */
    @JsonProperty("StartTime")
    @Schema(description = "开始时间")
    private String startTime;

    /**
     * 结束时间
     */
    @JsonProperty("EndTime")
    @Schema(description = "结束时间")
    private String endTime;
}
