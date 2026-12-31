package com.jd.mallcoo.mp.mp.contract.request.user;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 礼包请求DTO
 */
@Data
@Schema(description = "礼包请求信息")
public class GiftPackageRequest {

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
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startDate;

    @JsonProperty("EndDate")
    @Schema(description = "有效期结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endDate;

    @JsonProperty("GetCondition")
    @Schema(description = "礼包领取条件")
    private Integer getCondition;

    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    @JsonProperty("GiftPackageType")
    @Schema(description = "礼包类型")
    private Integer giftPackageType;

    @JsonProperty("GetDays")
    @Schema(description = "可显示领取天数")
    private Integer getDays;
}
