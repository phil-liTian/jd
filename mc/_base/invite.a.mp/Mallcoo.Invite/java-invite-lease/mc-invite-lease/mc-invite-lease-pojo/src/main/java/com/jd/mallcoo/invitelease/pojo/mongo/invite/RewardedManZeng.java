package com.jd.mallcoo.invitelease.pojo.mongo.invite;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 奖励满赠
 * @author mallcoo
 */
public class RewardedManZeng {
    
    /**
     * 满赠活动id
     */
    @Field("IBRID")
    private Integer ibrId;
    
    /**
     * 满赠活动名称
     */
    @Field("IBRName")
    private String ibrName;
    
    /**
     * 奖励数量
     */
    @Field("Count")
    private Integer count;

    public Integer getIbrId() {
        return ibrId;
    }

    public void setIbrId(Integer ibrId) {
        this.ibrId = ibrId;
    }

    public String getIbrName() {
        return ibrName;
    }

    public void setIbrName(String ibrName) {
        this.ibrName = ibrName;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }
}