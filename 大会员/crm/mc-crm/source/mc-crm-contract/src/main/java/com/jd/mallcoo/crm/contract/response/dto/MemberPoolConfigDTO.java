package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author yuanchengman
 * @date 2022-03-15
 */
@ApiModel
public class MemberPoolConfigDTO {
    /**
     * 主键
     */
    @ApiModelProperty("主键")
    private Long id;

    /**
     * 集团ID from group id
     */
    @ApiModelProperty("集团ID")
    private Long groupId;

    /**
     * 会员池ID
     */
    @ApiModelProperty("会员池ID")
    private Long memberPoolId;

    /**
     * 是否默认卡号规则 0:否|1:是
     */
    @ApiModelProperty("是否默认卡号规则 0:否|1:是")
    private Integer isCardnoDefault;

    /**
     * 自定义卡号前缀
     */
    @ApiModelProperty("自定义卡号前缀")
    private String cardnoPre;

    /**
     * 卡号长度
     */
    @ApiModelProperty("卡号长度")
    private Integer cardnoLength;

    /**
     * 财年月份
     */
    @ApiModelProperty("财年月份")
    private Integer fiscalStartMonth;

    /**
     * 是否开启自动升级 0:否|1:是
     */
    @ApiModelProperty("是否开启自动升级 0:否|1:是")
    private Integer isAutoUpgrade;

    /**
     * 是否开启自动降级 0:否|1:是
     */
    @ApiModelProperty("是否开启自动降级 0:否|1:是")
    private Integer isAutoDegrade;

    /**
     * 是否开启降级计算 0:否|1:是
     */
    @ApiModelProperty("是否开启降级计算 0:否|1:是")
    private Integer isDegradeCalculate;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public Integer getIsCardnoDefault() {
        return isCardnoDefault;
    }

    public void setIsCardnoDefault(Integer isCardnoDefault) {
        this.isCardnoDefault = isCardnoDefault;
    }

    public String getCardnoPre() {
        return cardnoPre;
    }

    public void setCardnoPre(String cardnoPre) {
        this.cardnoPre = cardnoPre;
    }

    public Integer getCardnoLength() {
        return cardnoLength;
    }

    public void setCardnoLength(Integer cardnoLength) {
        this.cardnoLength = cardnoLength;
    }

    public Integer getFiscalStartMonth() {
        return fiscalStartMonth;
    }

    public void setFiscalStartMonth(Integer fiscalStartMonth) {
        this.fiscalStartMonth = fiscalStartMonth;
    }

    public Integer getIsAutoUpgrade() {
        return isAutoUpgrade;
    }

    public void setIsAutoUpgrade(Integer isAutoUpgrade) {
        this.isAutoUpgrade = isAutoUpgrade;
    }

    public Integer getIsAutoDegrade() {
        return isAutoDegrade;
    }

    public void setIsAutoDegrade(Integer isAutoDegrade) {
        this.isAutoDegrade = isAutoDegrade;
    }

    public Integer getIsDegradeCalculate() {
        return isDegradeCalculate;
    }

    public void setIsDegradeCalculate(Integer isDegradeCalculate) {
        this.isDegradeCalculate = isDegradeCalculate;
    }
}
