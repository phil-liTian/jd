package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.time.LocalDateTime;

/**
 * 编辑保存入参
 */
@Data
@Schema(description = "编辑维保请求")
public class EditMaintenanceRequest {

    /**
     * 维保ID
     */
    @JsonProperty("ID")
    @Schema(description = "维保ID")
    private Long id;

    /**
     * 开始时间
     */
    @JsonProperty("StartTime")
    @Schema(description = "开始时间")
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    @JsonProperty("EndTime")
    @Schema(description = "结束时间")
    private LocalDateTime endTime;

    /**
     * 上线时间
     */
    @JsonProperty("OnlineTime")
    @Schema(description = "上线时间")
    private LocalDateTime onlineTime;

    /**
     * 维保周期
     */
    @JsonProperty("Period")
    @Schema(description = "维保周期")
    private Long period;

    /**
     * 联系人
     */
    @JsonProperty("LinkMan")
    @Schema(description = "联系人")
    private String linkMan;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机号")
    private String mobile;

    /**
     * 联系人邮箱
     */
    @JsonProperty("Email")
    @Schema(description = "联系人邮箱")
    private String email;

    /**
     * 项目等级
     */
    @JsonProperty("Grade")
    @Schema(description = "项目等级")
    private String grade;

    /**
     * 项目等级
     */
    @JsonProperty("Renewal")
    @Schema(description = "项目等级")
    private String renewal;

    /**
     * 维保金额
     */
    @JsonProperty("Amount")
    @Schema(description = "维保金额")
    private Long amount;

    /**
     * 运维人员
     */
    @JsonProperty("Maintenancer")
    @Schema(description = "运维人员")
    private String maintenancer;

    /**
     * 运营人员
     */
    @JsonProperty("Operator")
    @Schema(description = "运营人员")
    private String operator;

    /**
     * 所属区域
     */
    @JsonProperty("AreaCode")
    @Schema(description = "所属区域")
    private Long areaCode;

    /**
     * 状态
     */
    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;
}
