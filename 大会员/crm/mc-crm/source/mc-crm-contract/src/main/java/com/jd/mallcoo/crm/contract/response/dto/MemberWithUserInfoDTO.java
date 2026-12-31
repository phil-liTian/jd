package com.jd.mallcoo.crm.contract.response.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author zzc
 */
@ApiModel(value = "会员资料")
public class MemberWithUserInfoDTO {

    @ApiModelProperty(value = "用户ID")
    public Long userId;

    @ApiModelProperty("用户外部编号")
    @JsonProperty("userRefId")
    public String refId;

    @ApiModelProperty(value = "项目id")
    public Long projectId;

    @ApiModelProperty(value = "集团ID")
    public Long groupId;

    @ApiModelProperty(value = "业务池Id")
    public Long businessPoolId;

    @ApiModelProperty(value = "手机号")
    public String mobile;

    @ApiModelProperty(value = "昵称")
    public String nickName;

    @ApiModelProperty(value = "会员卡名称")
    public String cardTitle;

    @ApiModelProperty(value = "卡等级")
    public int cardLevel;

    @ApiModelProperty(value = "卡号")
    public String cardNo;

    @ApiModelProperty(value = "卡样类型ID")
    public Long memberCardConfigId;

    @ApiModelProperty(value = "卡样Code")
    public String code;

    @ApiModelProperty(value = "用户资料")
    public String userInfo;

    @ApiModelProperty(value = "会员积分")
    public double bonus;

    @ApiModelProperty(value = "开卡时间")
    public LocalDateTime applyTime;

    @ApiModelProperty(value = "状态")
    public int status;

    @ApiModelProperty(value = "业务来源ID{开放平台：1}")
    public String businessSourceId;

    @ApiModelProperty(value = "业务来源自定义数据")
    public String businessSourceData;

    @ApiModelProperty(value = "数据来源")
    public Long datasource;

}
