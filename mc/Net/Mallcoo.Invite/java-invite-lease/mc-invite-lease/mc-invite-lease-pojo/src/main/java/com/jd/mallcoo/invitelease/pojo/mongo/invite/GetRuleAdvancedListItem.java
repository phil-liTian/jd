package com.jd.mallcoo.invitelease.pojo.mongo.invite;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 满赠子规则项
 * @author mallcoo
 */
public class GetRuleAdvancedListItem {
    
    /**
     * 满赠子规则ID
     */
    @Field("IARID")
    private Integer iarId;
    
    /**
     * 满赠子规则名称
     */
    @Field("IARName")
    private String iarName;

    public Integer getIarId() {
        return iarId;
    }

    public void setIarId(Integer iarId) {
        this.iarId = iarId;
    }

    public String getIarName() {
        return iarName;
    }

    public void setIarName(String iarName) {
        this.iarName = iarName;
    }
}