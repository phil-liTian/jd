package com.jd.mallcoo.invitelease.service.core.client.coupon.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;


    public class GetRulesResponse {
        @JsonProperty("GetRulesList")
        private List<RulesList> getRulesList;
        @JsonProperty("Count")
        private long count;

        public List<RulesList> getGetRulesList() {
            return getRulesList;
        }

        public void setGetRulesList(List<RulesList> getRulesList) {
            this.getRulesList = getRulesList;
        }

        public long getCount() {
            return count;
        }

        public void setCount(long count) {
            this.count = count;
        }
    }
