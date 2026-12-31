package com.jd.paas.custom.mp.core.client.coupon.dto;

import lombok.Data;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/6/9 17:23
 * @Desc TODO
 */
@Data
public class GetRulesListModel {
    private List<RulesListModel> GetRulesList;

    @Data
    public static  class  RulesListModel{
        private long ID;
        private String RuleNo;
        private String Name;
    }
}
