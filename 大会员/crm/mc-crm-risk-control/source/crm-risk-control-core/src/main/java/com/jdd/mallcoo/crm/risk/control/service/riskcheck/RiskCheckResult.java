package com.jdd.mallcoo.crm.risk.control.service.riskcheck;

import com.baomidou.mybatisplus.annotation.TableField;
import com.jdd.mallcoo.crm.risk.control.enums.RiskBonusHandleTypeEnum;

import java.util.List;

/**
 * 风控检查结果
 *
 * @author yuanchengman
 * @date 2020-12-11
 */
public class RiskCheckResult {
    /**
     * 用户行为是否通过
     */
    private boolean userActionPassed;

    /**
     * 是否触发异常积分规则
     */
    private boolean triggerRiskRule;

    /**
     * 异常积分处理方式
     */
    private RiskBonusHandleTypeEnum riskBonusHandleType;

    /**
     * 触发异常积分规则详细信息
     */
    private List<String> riskRuleMsg;

    /**
     * 异常积分处理方式的描述
     */
    private String desc;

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

    public boolean isUserActionPassed() {
        return userActionPassed;
    }

    public void setUserActionPassed(boolean userActionPassed) {
        this.userActionPassed = userActionPassed;
    }

    public boolean isTriggerRiskRule() {
        return triggerRiskRule;
    }

    public void setTriggerRiskRule(boolean triggerRiskRule) {
        this.triggerRiskRule = triggerRiskRule;
    }

    public RiskBonusHandleTypeEnum getRiskBonusHandleType() {
        return riskBonusHandleType;
    }

    public void setRiskBonusHandleType(RiskBonusHandleTypeEnum riskBonusHandleType) {
        this.riskBonusHandleType = riskBonusHandleType;
    }

    public List<String> getRiskRuleMsg() {
        return riskRuleMsg;
    }

    public void setRiskRuleMsg(List<String> riskRuleMsg) {
        this.riskRuleMsg = riskRuleMsg;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }
}
