package com.jd.mallcoo.custom.mp.contract.dto.sklongstreet;

import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;

public class SKMarketingRuleConfig implements ICustomValidate {
    private String ruleId;
    private Long steps;
    private Double amount;
    private Long frequency;
    private Long weights;
    public String getRuleId() {
        return ruleId;
    }

    public void setRuleId(String ruleId) {
        this.ruleId = ruleId;
    }

    public Long getSteps() {
        return steps;
    }

    public void setSteps(Long steps) {
        this.steps = steps;
    }

    public Double getAmount() {
        return amount;
    }

    public void setAmount(Double amount) {
        this.amount = amount;
    }

    public Long getFrequency() {
        return frequency;
    }

    public void setFrequency(Long frequency) {
        this.frequency = frequency;
    }

    public Long getWeights() {
        return weights;
    }

    public void setWeights(Long weights) {
        this.weights = weights;
    }

    @Override
    public String validate() {
        if(steps==null||steps<=0){
            return  "步数配置错误";
        }
        if(amount!=null&&amount<=0){
            return  "消费金额配置错误";
        }
        if(frequency<=0){
            return  "抽奖机会配置错误";
        }
        return null;
    }
}
