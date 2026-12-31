package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.baomidou.mybatisplus.annotation.TableField;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

@ApiModel("消费积分上限规则记录")
public class ConsBonusLimitRuleDTO {
    /**
     * 主键
     */
    @ApiModelProperty("主键")
    private Long id;

    /**
     * 集团ID
     */
    @ApiModelProperty("集团ID")
    private Long groupId;

    /**
     * 积分池ID
     */
    @ApiModelProperty("积分池ID")
    private Long bonusPoolId;

    /**
     * 项目ID
     */
    @ApiModelProperty("项目ID")
    private Long projectId;

    /**
     * 创建人ID
     */
    @ApiModelProperty("创建人ID")
    private Long createrId;

    /**
     * 创建人
     */
    @ApiModelProperty("创建人")
    private String creater;

    /**
     * 创建时间
     */
    @ApiModelProperty("创建时间")
    private LocalDateTime createTime;

    /**
     * 更新人ID
     */
    @ApiModelProperty("更新人ID")
    private Long updaterId;

    /**
     * 更新人
     */
    @ApiModelProperty("更新人")
    private String updater;

    /**
     * 更新时间
     */
    @ApiModelProperty("更新时间")
    private LocalDateTime updateTime;

    /**
     * 最后更新时间
     */
    @ApiModelProperty("最后更新时间")
    private LocalDateTime latestTime;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除
     */
    @ApiModelProperty("逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除")
    private Integer bizStatus;

    /**
     * 名称
     */
    @ApiModelProperty("名称")
    private String ruleName;

    /**
     * 规则层级,1:代表商场，2:代表业态，3代表商户
     */
    @ApiModelProperty("规则层级,1:代表商场，2:代表业态，3代表商户")
    private Integer ruleType;

    /**
     * 备注
     */
    @ApiModelProperty("备注")
    private String remark;

    /**
     * 异常积分处理方式： 0：未配置（不单独处理），1：消费积0分 其他驳回，2：进审核列表
     */
    @ApiModelProperty("异常积分处理方式： 0：未配置（不单独处理），1：消费积0分 其他驳回，2：进审核列表")
    private Integer bonusRiskSetting;

    /**
     * 消费积分超上限条件设置-以优先级最高的规则中积分额度上限进行剩余积分额度赋分：1代表是，0代表否
     */
    @ApiModelProperty("消费积分超上限条件设置-以优先级最高的规则中积分额度上限进行剩余积分额度赋分：1代表是，0代表否")
    private Integer consBonusLimitSetting;

    public Integer getConsBonusLimitSetting() {
        return consBonusLimitSetting;
    }

    public void setConsBonusLimitSetting(Integer consBonusLimitSetting) {
        this.consBonusLimitSetting = consBonusLimitSetting;
    }

    /**
     * 消费积分上限会员卡级限制规则
     */
    @ApiModelProperty("消费积分上限会员卡级限制规则")
    private List<ConsBonusLimitDetailDTO> ConsBonusLimitDetailList;

    @ApiModelProperty("消费积分上限对应商户集合")
    private List<ConsBonusLimitRuleShopDTO> ConsBonusLimitRuleShopList;

    @ApiModelProperty("消费积分上限对应业态集合")
    private List<ConsBonusLimitRuleCategoryDTO> ConsBonusLimitRuleCategoryList;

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

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getCreaterId() {
        return createrId;
    }

    public void setCreaterId(Long createrId) {
        this.createrId = createrId;
    }

    public String getCreater() {
        return creater;
    }

    public void setCreater(String creater) {
        this.creater = creater;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Long getUpdaterId() {
        return updaterId;
    }

    public void setUpdaterId(Long updaterId) {
        this.updaterId = updaterId;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public LocalDateTime getLatestTime() {
        return latestTime;
    }

    public void setLatestTime(LocalDateTime latestTime) {
        this.latestTime = latestTime;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }



    public String getRuleName() {
        return ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }

    public Integer getRuleType() {
        return ruleType;
    }

    public void setRuleType(Integer ruleType) {
        this.ruleType = ruleType;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public List<ConsBonusLimitDetailDTO> getConsBonusLimitDetailList() {
        return ConsBonusLimitDetailList;
    }

    public void setConsBonusLimitDetailList(List<ConsBonusLimitDetailDTO> consBonusLimitDetailList) {
        ConsBonusLimitDetailList = consBonusLimitDetailList;
    }

    public List<ConsBonusLimitRuleShopDTO> getConsBonusLimitRuleShopList() {
        return ConsBonusLimitRuleShopList;
    }

    public void setConsBonusLimitRuleShopList(List<ConsBonusLimitRuleShopDTO> consBonusLimitRuleShopList) {
        ConsBonusLimitRuleShopList = consBonusLimitRuleShopList;
    }

    public List<ConsBonusLimitRuleCategoryDTO> getConsBonusLimitRuleCategoryList() {
        return ConsBonusLimitRuleCategoryList;
    }

    public void setConsBonusLimitRuleCategoryList(List<ConsBonusLimitRuleCategoryDTO> consBonusLimitRuleCategoryList) {
        ConsBonusLimitRuleCategoryList = consBonusLimitRuleCategoryList;
    }

    public Integer getBonusRiskSetting() {
        return bonusRiskSetting;
    }

    public void setBonusRiskSetting(Integer bonusRiskSetting) {
        this.bonusRiskSetting = bonusRiskSetting;
    }
}
