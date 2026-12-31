package com.jd.mallcoo.tuan.api.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.common.enums.MemberPlusStatusC;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

@Data
@Schema(description = "获取某个用户的付费会员信息 出参DTO")
public class GetInfoByUIDModel {
    @Schema(description = "用户手机号")
    @JsonProperty("Mobile")
    private String mobile;

    @Schema(description = "身份证号")
    @JsonProperty("IDNumber")
    private String idNumber;

    @Schema(description = "真实姓名（与\"身份证号\"对应）")
    @JsonProperty("RealName")
    private String realName;

    @Schema(description = "生效时间，也是最近一次购买，激活，变更卡级的时间")
    @JsonProperty("EnableTime")
    private LocalDateTime enableTime;

    @Schema(description = "到期时间")
    @JsonProperty("ExpireTime")
    private LocalDateTime expireTime;

    @Schema(description = "首次购买时间")
    @JsonProperty("FirstBuyTime")
    private LocalDateTime firstBuyTime;

    @Schema(description = "付费会员状态")
    @JsonProperty("MemberPlusStatus")
    private Integer memberPlusStatus;

    @Schema(description = "当前（或过期前）卡级id")
    @JsonProperty("CardLevelID")
    private long cardLevelId;

    @Schema(description = "当前（或过期前）卡级名称")
    @JsonProperty("CardLevelName")
    private String cardLevelName;

    @Schema(description = "一年预计可省金额")
    @JsonProperty("EstSavedMoney")
    private double estSavedMoney;

    @Schema(description = "卡杨图片")
    @JsonProperty("Photo")
    private String photo;

    @Schema(description = "当前生效中周期的开始时间")
    @JsonProperty("CurrentPeriodEnableTime")
    private LocalDateTime currentPeriodEnableTime;

    @Schema(description = "当前生效中周期的结束时间")
    @JsonProperty("CurrentPeriodExpireTime")
    private LocalDateTime currentPeriodExpireTime;

    public GetInfoByUIDModel() {
        memberPlusStatus = MemberPlusStatusC.Never.getCode();
    }
}
