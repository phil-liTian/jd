package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;
import org.hibernate.validator.constraints.Range;

import javax.validation.constraints.Min;

/**
 * 会员池更新参数
 *
 * @author YUANCHENGMAN
 * @date 2020-09-04
 */
@ApiModel("会员池更新参数")
public class MemberPoolConfigUpdateRequest {
    /**
     * 会员池配置id，新增时为0
     */
    @Min(0)
    @ApiModelProperty(value = "会员池配置id")
    private Long id;
    /**
     * 集团id
     */
    @ApiModelProperty(value = "集团id")
    private Long groupId;
    /**
     * 项目id
     */
    @ApiModelProperty(value = "项目id")
    private Long projectId;
    /**
     * 会员池ID from businesspool id
     */
    @Min(1)
    @ApiModelProperty(value = "会员池ID")
    private Long memberPoolId;
    /**
     * 会员池名称
     */
    @ApiModelProperty(value = "会员池名称")
    private String memberPoolName;

    /**
     * 是否默认卡号规则 0:否|1:是
     */
    @InList(value = {0, 1})
    @ApiModelProperty(value = "是否默认卡号规则 0:否|1:是", allowableValues = "0,1")
    private Integer isCardnoDefault;

    /**
     * 自定义卡号前缀
     */
    @Length(max = 10)
    @ApiModelProperty(value = "自定义卡号前缀，前缀可为字母或数字，区分大小写，不超过10字符")
    private String cardnoPre;

    /**
     * 卡号长度
     */
    @Range(min = 7, max = 10)
    @ApiModelProperty(value = "卡号长度，取值：7到10")
    private Integer cardnoLength;

    /**
     * 财年月份
     */
    @Range(min = 1, max = 12)
    @ApiModelProperty(value = "财年月份,取值：1到12")
    private Integer fiscalStartMonth;

    /**
     * 是否开启自动升级 0:否|1:是
     */
    @InList(value = {0, 1})
    @ApiModelProperty(value = "是否开启自动升级 0:否|1:是", allowableValues = "0,1")
    private Integer isAutoUpgrade;

    /**
     * 是否开启自动降级 0:否|1:是
     */
    @InList(value = {0, 1})
    @ApiModelProperty(value = "是否开启自动降级 0:否|1:是", allowableValues = "0,1")
    private Integer isAutoDegrade;

    /**
     * 是否开启降级计算 0:否|1:是
     */
    @InList(value = {0, 1})
    @ApiModelProperty(value = "是否开启降级计算 0:否|1:是", allowableValues = "0,1")
    private Integer isDegradeCalculate;



    /**
     * 是否开启定制升级规则开关 0:否|1:是
     */
    @InList(value = {0, 1})
    @ApiModelProperty(value = "是否开启定制升级规则开关 0:否|1:是", allowableValues = "0,1")
    private Integer isCustomizedUpgrade;

    /**
     * 定制规则地址,当isCustomizedUpgrade=1 不能未空
     */
    @ApiModelProperty(value = "定制规则地址,当isCustomizedUpgrade=1 不能未空")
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

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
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
