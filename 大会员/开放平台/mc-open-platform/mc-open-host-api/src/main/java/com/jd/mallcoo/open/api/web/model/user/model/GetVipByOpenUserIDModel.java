package com.jd.mallcoo.open.api.web.model.user.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.time.LocalDateTime;

/**
 * 付费会员信息模型(通过OpenUserID)
 * 转换自 C# Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User.Model.GetVipByOpenUserIDModel
 * 字段大小写与 C# 保持一致
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
@ApiModel("付费会员信息")
public class GetVipByOpenUserIDModel {

    @ApiModelProperty("OpenUserID")
    @JsonProperty("OpenUserID")
    private String openUserID;

    @ApiModelProperty("付费会员状态")
    @JsonProperty("MemberPlusStatus")
    private Integer memberPlusStatus;

    @ApiModelProperty("付费会员等级ID")
    @JsonProperty("MemberPlusLevelID")
    private Long memberPlusLevelID;

    @ApiModelProperty("付费会员等级名称")
    @JsonProperty("MemberPlusLevelName")
    private String memberPlusLevelName;

    @ApiModelProperty("首次购买时间")
    @JsonProperty("FirstBuyTime")
    private LocalDateTime firstBuyTime;

    @ApiModelProperty("生效时间")
    @JsonProperty("EnableTime")
    private LocalDateTime enableTime;

    @ApiModelProperty("到期时间")
    @JsonProperty("ExpireTime")
    private LocalDateTime expireTime;

    @ApiModelProperty("当前周期生效时间")
    @JsonProperty("CurEnableTime")
    private LocalDateTime curEnableTime;

    @ApiModelProperty("当前周期到期时间")
    @JsonProperty("CurExpireTime")
    private LocalDateTime curExpireTime;
}
