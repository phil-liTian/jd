package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;

/**
 * 会员池设置
 *
 * @author YUANCHENGMAN
 * @date 2020-09-03
 */
@ApiModel("会员池设置")
public class MemberPoolConfigDTO extends DTOBase {

    /**
     * 集团ID from group id
     */
    private Long groupId;

    /**
     * 会员池ID from businesspool id
     */
    private Long memberPoolId;

    /**
     * 是否默认卡号规则 0:否|1:是
     */
    private Integer isCardnoDefault;

    /**
     * 自定义卡号前缀
     */
    private String cardnoPre;

    /**
     * 卡号长度
     */
    private Integer cardnoLength;

    /**
     * 财年月份
     */
    private Integer fiscalStartMonth;

    /**
     * 是否开启自动升级 0:否|1:是
     */
    private Integer isAutoUpgrade;

    /**
     * 是否开启自动降级 0:否|1:是
     */
    private Integer isAutoDegrade;

    /**
     * 是否开启降级计算 0:否|1:是
     */
    private Integer isDegradeCalculate;

    /**
     * 是否开启定制升级规则开关 0:否|1:是
     */
    private Integer isCustomizedUpgrade;

    /**
     * 定制规则地址
     */
    private String customizedUrl;

    /**
     * 是否开启降级白名单：0:否|1:是
     */
    private Integer isGradeWhiteList;

    /**
     * 是否开启升降级备注配置：0:否|1:是
     */
    private Integer isOpenGradeComment;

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

    public Integer getIsCustomizedUpgrade() {
        return isCustomizedUpgrade;
    }

    public void setIsCustomizedUpgrade(Integer isCustomizedUpgrade) {
        this.isCustomizedUpgrade = isCustomizedUpgrade;
    }

    public String getCustomizedUrl() {
        return customizedUrl;
    }

    public void setCustomizedUrl(String customizedUrl) {
        this.customizedUrl = customizedUrl;
    }

    public Integer getIsGradeWhiteList() {
        return isGradeWhiteList;
    }

    public void setIsGradeWhiteList(Integer isGradeWhiteList) {
        this.isGradeWhiteList = isGradeWhiteList;
    }

    public Integer getIsOpenGradeComment() {
        return isOpenGradeComment;
    }

    public void setIsOpenGradeComment(Integer isOpenGradeComment) {
        this.isOpenGradeComment = isOpenGradeComment;
    }
}
