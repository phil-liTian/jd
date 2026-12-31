package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.time.LocalDateTime;

/**
 * 查询维保入参
 */
@Data
@Schema(description = "查询维保请求")
public class MaintenRequest {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 维保状态
     */
    @JsonProperty("Status")
    @Schema(description = "维保状态")
    private Integer status;

    /**
     * 商场类型
     */
    @JsonProperty("MallType")
    @Schema(description = "商场类型")
    private Integer mallType;

    /**
     * 是否紧急延期
     */
    @JsonProperty("IsEmergencyDelay")
    @Schema(description = "是否紧急延期")
    private Boolean isEmergencyDelay;

    /**
     * 区域
     */
    @JsonProperty("AreaCode")
    @Schema(description = "区域")
    private String areaCode;

    /**
     * 调用方法
     */
    @JsonProperty("StrFunc")
    @Schema(description = "调用方法")
    private String strFunc;

    /**
     * 系统停用时间-startTime
     */
    @JsonProperty("StopStartTime")
    @Schema(description = "系统停用时间-startTime")
    private LocalDateTime stopStartTime;

    /**
     * 系统停用时间-endTime
     */
    @JsonProperty("StopEndTime")
    @Schema(description = "系统停用时间-endTime")
    private LocalDateTime stopEndTime;

    /**
     * 第几页
     */
    @JsonProperty("PageIndex")
    @Schema(description = "第几页")
    private Integer pageIndex;

    /**
     * 每页数据
     */
    @JsonProperty("PageSize")
    @Schema(description = "每页数据")
    private Integer pageSize;
}
