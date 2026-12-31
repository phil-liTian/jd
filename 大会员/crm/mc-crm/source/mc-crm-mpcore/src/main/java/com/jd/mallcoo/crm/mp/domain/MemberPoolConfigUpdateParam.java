package com.jd.mallcoo.crm.mp.domain;

import com.baomidou.mybatisplus.annotation.TableField;

/**
 * 会员池配置新增或更新参数
 *
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
public class MemberPoolConfigUpdateParam {
    /**
     * 会员池配置id，新增时为0
     */
    private Long id;
    /**
     * 集团id
     */
    private Long groupId;
    /**
     * 会员池ID from businesspool id
     */
    private Long memberPoolId;

    /**
     * 会员池名称
     */
    private String memberPoolName;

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

    public String getMemberPoolName() {
        return memberPoolName;
    }

    public void setMemberPoolName(String memberPoolName) {
        this.memberPoolName = memberPoolName;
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
