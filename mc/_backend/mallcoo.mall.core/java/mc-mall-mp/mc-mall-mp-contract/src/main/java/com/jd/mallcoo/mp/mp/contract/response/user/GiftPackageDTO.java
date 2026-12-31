package com.jd.mallcoo.mp.mp.contract.response.user;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 礼包DTO
 */
@Data
@Schema(description = "礼包信息")
public class GiftPackageDTO {

    @JsonProperty("ID")
    @Schema(description = "自增主键")
    private Long id;

    @JsonProperty("MallID")
    @Schema(description = "所在商城ID")
    private Long mallID;

    @JsonProperty("PID")
    @Schema(description = "优惠关联ID")
    private Long pid;

    @JsonProperty("IsOpenPackage")
    @Schema(description = "是否开启礼包")
    private Boolean isOpenPackage;

    @JsonProperty("StartDate")
    @Schema(description = "有效期开始时间")
    private LocalDateTime startDate;

    @JsonProperty("EndDate")
    @Schema(description = "有效期结束时间")
    private LocalDateTime endDate;

    @JsonProperty("GetCondition")
    @Schema(description = "礼包领取条件")
    private Integer getCondition;

    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    @JsonProperty("StatusDesc")
    private String statusDesc;

    @JsonProperty("GiftPackageType")
    @Schema(description = "礼包类型")
    private Integer giftPackageType;

    @JsonProperty("GetDays")
    @Schema(description = "可显示领取天数")
    private Integer getDays;

    @JsonProperty("CreateTime")
    @Schema(description = "记录创建时间")
    private LocalDateTime createTime;

    @JsonProperty("CreatorID")
    @Schema(description = "记录创建人ID")
    private Long creatorID;

    @JsonProperty("Creator")
    @Schema(description = "创建人")
    private String creator;

    @JsonProperty("UpdateTime")
    @Schema(description = "最后一次修改时间")
    private LocalDateTime updateTime;

    @JsonProperty("UpdatorID")
    @Schema(description = "修改人ID")
    private Long updatorID;

    @JsonProperty("Updator")
    @Schema(description = "修改人")
    private String updator;
}
