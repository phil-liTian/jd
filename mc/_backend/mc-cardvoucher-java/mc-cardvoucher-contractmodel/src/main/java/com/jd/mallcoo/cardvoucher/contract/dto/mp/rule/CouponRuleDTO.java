package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import lombok.Data;

@Data
public class CouponRuleDTO {

    private long ruleID;
    private String ruleNo;
    private String groupRuleNo;
    private String shopRuleNo;
    private int type;
    private String name;
    private String validityDateDesc;
    private int storeCount;
    private int storeOverCount;
    private int indateType;
    private java.time.LocalDateTime fixedDateEnd;
}
