package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.Date;

/**
 * @author zzc
 * 升降级记录表
 */
@ApiModel(value = "升降级记录表")
public class GradeRecordDTO {
    /**
     * 集团ID
     */
    @ApiModelProperty(value = "集团ID")
    public Long groupId;

    /**
     * 会员池ID
     */
    @ApiModelProperty(value = "会员池Id")
    public Long memberPoolId;

    /**
     * 升降级规则Id
     */
    @ApiModelProperty(value = "升降级规则Id")
    public Long gradeChangeRuleId;

    /**
     * 升降级类型
     */
    @ApiModelProperty(value = "升降级类型")
    public Integer gradeType;

    /**
     * 卡号(会员卡卡号)
     */
    @ApiModelProperty(value = "卡号(会员卡卡号)")
    public String cardNo;
    /**
     * 用户Id
     */
    @ApiModelProperty(value = "用户Id")
    public Long userId;
    /**
     * 会员卡Id
     */
    @ApiModelProperty(value = "会员卡Id")
    public Long memberId;
    /**
     * 消费积分Id
     */
    @ApiModelProperty(value = "消费积分Id")
    public Long consumeBonusId;
    /**
     * 手机号
     */
    @ApiModelProperty(value = "mobile")
    public String mobile;

    /**
     * 会员卡等级名称(调整后)
     */
    @ApiModelProperty(value = "会员卡等级名称(调整后)")
    public String titleAfter;

    /**
     * 会员卡等级ID(调整后)
     */
    @ApiModelProperty(value = "会员卡等级ID(调整后)")
    public Long cardTypeAfterId;

    /**
     * 会员卡等级名称(调整前)
     */
    @ApiModelProperty(value = "会员卡等级名称(调整前)")
    public String titleBefore;

    /**
     * 会员卡等级ID(调整前)
     */
    @ApiModelProperty(value = "会员卡等级ID(调整前)")
    public Long cardTypeBeforeId;

    /**
     * 是否手动调整
     */
    @ApiModelProperty(value = "是否手动调整")
    public Integer isHandAdjustment;

    /**
     * 升级后积分值
     */
    @ApiModelProperty(value = "升级后积分值")
    public BigDecimal bonus;

    /**
     * 升降级时间
     */
    @ApiModelProperty(value = "升降级时间")
    public Date createTime;

    /**
     * 备注
     */
    @ApiModelProperty(value = "备注")
    public String remark;

    @ApiModelProperty(value = "升降级变更类型")
    public Integer gradeChangeType;
}
