package com.jd.mallcoo.mp.mp.contract.response.user;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 会员领取限制DTO
 */
@Data
@Schema(description = "会员领取限制")
public class MemberLimitDTO {

    @JsonProperty("IsGetLimit")
    @Schema(description = "是否有领取限制")
    private Boolean isGetLimit;

    @JsonProperty("LimitType")
    @Schema(description = "领取限制类型")
    private Integer limitType;

    @JsonProperty("MallCardTypeIDList")
    @Schema(description = "会员卡类型IDList")
    private List<Long> mallCardTypeIDList;

    @JsonProperty("MallCardTypeName")
    @Schema(description = "会员卡类型名称")
    private String mallCardTypeName;

    @JsonProperty("RegisterTimeStart")
    @Schema(description = "注册开卡开始时间")
    private LocalDateTime registerTimeStart;

    @JsonProperty("RegisterTimeEnd")
    @Schema(description = "注册开卡结束时间")
    private LocalDateTime registerTimeEnd;
}