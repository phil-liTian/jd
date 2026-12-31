package com.jd.mallcoo.custom.pojo.mongo.custom.jiatinghui;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 嘉亭荟 券 映射
 */
@Document(collection = "JTHCouponMappingConfig")
public class JTHCouponMappingConfig extends BaseMallIdEntity {
    /**
     * 配置编号
     */
    @Field(value = "ConfigNo")
    private String configNo;

    /**
     * 猫酷券ID
     */
    @Field(value = "RuleID")
    private long ruleID;

    /**
     * 猫酷券规则编码
     */
    @Field(value = "RuleNo")
    private String ruleNo;

    /**
     * 猫酷券名称
     */
    @Field(value = "Name")
    private String name;

    /**
     * 畅泊券ID
     */
    @Field(value = "RefRuleID")
    private String refRuleID;

    /**
     * 畅泊券名称
     */
    @Field(value = "RefName")
    private String refName;

    /**
     * 配置状态 0：草稿  1: 上架 2：下架
     */
    @Field(value = "Status")
    private int status;

    public String getConfigNo() {
        return configNo;
    }

    public void setConfigNo(String configNo) {
        this.configNo = configNo;
    }

    public long getRuleID() {
        return ruleID;
    }

    public void setRuleID(long ruleID) {
        this.ruleID = ruleID;
    }

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getRefRuleID() {
        return refRuleID;
    }

    public void setRefRuleID(String refRuleID) {
        this.refRuleID = refRuleID;
    }

    public String getRefName() {
        return refName;
    }

    public void setRefName(String refName) {
        this.refName = refName;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
