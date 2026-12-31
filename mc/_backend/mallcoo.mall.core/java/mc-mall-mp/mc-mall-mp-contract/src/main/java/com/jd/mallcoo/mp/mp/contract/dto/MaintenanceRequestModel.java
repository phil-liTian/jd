package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.time.LocalDateTime;

/**
 * 批量导入数据
 */
@Data
@Schema(description = "批量导入数据")
public class MaintenanceRequestModel {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 商场名称
     */
    @JsonProperty("MallName")
    @Schema(description = "商场名称")
    private String mallName;

    /**
     * 区域名称
     */
    @JsonProperty("Area")
    @Schema(description = "区域名称")
    private String area;

    /**
     * 城市
     */
    @JsonProperty("City")
    @Schema(description = "城市")
    private String city;

    /**
     * 地址
     */
    @JsonProperty("Address")
    @Schema(description = "地址")
    private String address;

    /**
     * 维保开始时间
     */
    @JsonProperty("StartTime")
    @Schema(description = "维保开始时间")
    private LocalDateTime startTime;

    /**
     * 维保结束时间
     */
    @JsonProperty("EndTime")
    @Schema(description = "维保结束时间")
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
     * 联系人手机号
     */
    @JsonProperty("Mobile")
    @Schema(description = "联系人手机号")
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
     * 维保金额
     */
    @JsonProperty("Amount")
    @Schema(description = "维保金额")
    private Long amount;
}
