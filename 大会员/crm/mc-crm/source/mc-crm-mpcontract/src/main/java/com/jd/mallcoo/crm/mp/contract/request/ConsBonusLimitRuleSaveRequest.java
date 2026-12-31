package com.jd.mallcoo.crm.mp.contract.request;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;
import java.util.List;

@ApiModel("消费积分上限记录保存")
public class ConsBonusLimitRuleSaveRequest {

    /**
     * 主键
     */
    @ApiModelProperty(value = "项目id，编辑的时候填入")
    private Long id;


    @NotNull
    @Min(1)
    @ApiModelProperty(value = "项目id", required = true)
    private Long projectId;

    /**
     * 名称
     */
    @NotNull
    @ApiModelProperty(value = "名称", required = true)
    private String ruleName;

    /**
     * 规则层级,1:代表商场，2:代表业态，3代表商户
     */
    @NotNull
    @InList(value = {1, 2, 3})
    @ApiModelProperty(value = "规则层级,1:代表商场，2:代表业态，3代表商户", required = true)
    private Integer ruleType;

    /**
     * 备注
     */
    @ApiModelProperty(value = "备注")
    private String remark;

    /**
     * 异常积分处理方式： 0：未配置（不单独处理），1：消费积0分 其他驳回，2：进审核列表
     */
    @ApiModelProperty(value = "异常积分处理方式： 0：未配置（不单独处理），1：消费积0分 其他驳回，2：进审核列表")
    private Integer bonusRiskSetting;

    /**
     * 业务ID
     */
    @ApiModelProperty(value = "规则层级为2：业态ID结婚，规则层级为3：商户ID集合")
    private List<Long> BizIds;

    /**
     * 消费积分上限会员卡级限制规则
     */
    @ApiModelProperty(value = "消费积分上限会员卡级限制规则")
    private List<ConsBonusLimitRuleSaveDetailRequest> RuleDetail;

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

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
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

    public List<Long> getBizIds() {
        return BizIds;
    }

    public void setBizIds(List<Long> bizIds) {
        BizIds = bizIds;
    }

    public List<ConsBonusLimitRuleSaveDetailRequest> getRuleDetail() {
        return RuleDetail;
    }

    public void setRuleDetail(List<ConsBonusLimitRuleSaveDetailRequest> ruleDetail) {
        RuleDetail = ruleDetail;
    }

    public Integer getBonusRiskSetting() {
        return bonusRiskSetting;
    }

    public void setBonusRiskSetting(Integer bonusRiskSetting) {
        this.bonusRiskSetting = bonusRiskSetting;
    }
}
