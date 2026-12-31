package com.jd.mallcoo.crm.contract.response.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author zzc
 * 会员资料
 */
@ApiModel(value = "会员资料")
public class MemberDTO {

    @ApiModelProperty("用户Id")
    public Long userId;

    @ApiModelProperty("用户外部编号")
    @JsonProperty("userRefId")
    public String refId;

    @ApiModelProperty("会员Id")
    public Long memberId;

    @ApiModelProperty("集团Id")
    public Long groupId;

    @ApiModelProperty("业务池Id")
    public Long businessPoolId;

    @ApiModelProperty("项目Id")
    public Long projectId;

    @ApiModelProperty("手机号")
    public String mobile;

    @ApiModelProperty("昵称")
    public String nickName;

    @ApiModelProperty("会员卡名称")
    public String cardTitle;

    @ApiModelProperty("卡等级")
    public Integer cardLevel;

    @ApiModelProperty("卡号")
    public String cardNo;

    @ApiModelProperty("卡样类型ID")
    public Long memberCardConfigId;

    public String userInfo;

    @ApiModelProperty("会员积分")
    public BigDecimal bonus;

    @ApiModelProperty("开卡时间")
    public LocalDateTime createTime;

    @ApiModelProperty("状态")
    public Integer bizStatus;

    @ApiModelProperty("业务来源ID{开放平台：1}")
    public String businessSourceId;

    @ApiModelProperty("业务来源自定义数据")
    public String businessSourceData;
}
