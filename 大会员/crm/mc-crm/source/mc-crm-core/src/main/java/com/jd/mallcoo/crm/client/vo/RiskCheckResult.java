package com.jd.mallcoo.crm.client.vo;

import java.util.List;

/**
 * 异常检查结果对象
 *
 */
public class RiskCheckResult {
    /**
     *异常积分处理方式
     */
    private Integer riskBonusHandleType;
    /**
     *触发异常积分规则详细信息
     */
    private List<String> riskRuleMsg;
    /**
     *是否触发异常积分规则
     */
    private  Boolean triggerRiskRule;
    /**
     *用户行为是否通过
     */
    private  Boolean userActionPassed;
    /**
     *描述
     */
    private  String desc;
    /**
     * 消费积分超上限条件设置-以优先级最高的规则中积分额度上限进行剩余积分额度赋分：1代表是，0代表否
     */
    private Integer consBonusLimitSetting;

    public Integer getConsBonusLimitSetting() {
        return consBonusLimitSetting;
    }

    public void setConsBonusLimitSetting(Integer consBonusLimitSetting) {
        this.consBonusLimitSetting = consBonusLimitSetting;
    }

    public Integer getRiskBonusHandleType() {
        return riskBonusHandleType;
    }

    public void setRiskBonusHandleType(Integer riskBonusHandleType) {
        this.riskBonusHandleType = riskBonusHandleType;
    }

    public List<String> getRiskRuleMsg() {
        return riskRuleMsg;
    }

    public void setRiskRuleMsg(List<String> riskRuleMsg) {
        this.riskRuleMsg = riskRuleMsg;
    }

    public Boolean getTriggerRiskRule() {
        return triggerRiskRule;
    }

    public void setTriggerRiskRule(Boolean triggerRiskRule) {
        this.triggerRiskRule = triggerRiskRule;
    }

    public Boolean getUserActionPassed() {
        return userActionPassed;
    }

    public void setUserActionPassed(Boolean userActionPassed) {
        this.userActionPassed = userActionPassed;
    }

    public String getDesc() {
        return desc;
    }
}
