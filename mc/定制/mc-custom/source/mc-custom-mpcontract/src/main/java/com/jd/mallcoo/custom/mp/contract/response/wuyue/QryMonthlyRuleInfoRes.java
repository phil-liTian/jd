package com.jd.mallcoo.custom.mp.contract.response.wuyue;

import java.io.Serializable;
import java.util.List;

/**
 * @Autor： ygm
 * @date： 2022/2/9
 * @description：
 */
public class QryMonthlyRuleInfoRes implements Serializable {

    public List<Rule> ruleList;

    public List<Group> groupList;

    public static class Rule{

        private String ruleid;

        private String rulename;

        private Double price;

        private String value;

        public String getValue() {
            return value;
        }

        public void setValue(String value) {
            this.value = value;
        }

        public String getRuleid() {
            return ruleid;
        }

        public void setRuleid(String ruleid) {
            this.ruleid = ruleid;
        }

        public String getRulename() {
            return rulename;
        }

        public void setRulename(String rulename) {
            this.rulename = rulename;
        }

        public Double getPrice() {
            return price;
        }

        public void setPrice(Double price) {
            this.price = price;
        }
    }

    public static class Group{

        private Long usergroupid;

        private String usergroupname;

        private String value;

        public String getValue() {
            return value;
        }

        public void setValue(String value) {
            this.value = value;
        }

        public Long getUsergroupid() {
            return usergroupid;
        }

        public void setUsergroupid(Long usergroupid) {
            this.usergroupid = usergroupid;
        }

        public String getUsergroupname() {
            return usergroupname;
        }

        public void setUsergroupname(String usergroupname) {
            this.usergroupname = usergroupname;
        }
    }

    public List<Rule> getRuleList() {
        return ruleList;
    }

    public void setRuleList(List<Rule> ruleList) {
        this.ruleList = ruleList;
    }

    public List<Group> getGroupList() {
        return groupList;
    }

    public void setGroupList(List<Group> groupList) {
        this.groupList = groupList;
    }
}
