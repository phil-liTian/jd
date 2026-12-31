package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-08-09
 */
@Document(collection = "GreenIntegralRule")
public class GreenIntegralRule extends BaseMallIdEntity {
    /**
     * 规则层级
     * 1:商场层
     * 2：业态层
     * 3：商户层
     */
    @Field(value = "RuleLevel")
    private Integer ruleLevel;
    /**
     * 规则名称
     */
    @Field(value = "RuleName")
    private String ruleName;
    /**
     * 生效时间
     */
    @Field(value = "EffectiveTime")
    private LocalDateTime effectiveTime;
    /**
     * 积分
     */
    @Field(value = "Integral")
    private  long integral;
    /**
     * 商户
     */
    @Field(value = "Shops")
    private List<ShopItemInfo> shops;
    /**
     * 业态
     */
    @Field(value = "CommercialTypes")
    private List<CommercialItemInfo> commercialTypes;
    /**
     * 状态
     * -1：删除，
     * 0：禁用
     * 1：启用
     */
    @Field(value = "Status")
    private Integer status;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getRuleLevel() {
        return ruleLevel;
    }

    public void setRuleLevel(Integer ruleLevel) {
        this.ruleLevel = ruleLevel;
    }

    public String getRuleName() {
        return ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }

    public LocalDateTime getEffectiveTime() {
        return effectiveTime;
    }

    public void setEffectiveTime(LocalDateTime effectiveTime) {
        this.effectiveTime = effectiveTime;
    }

    public long getIntegral() {
        return integral;
    }

    public void setIntegral(long integral) {
        this.integral = integral;
    }

    public List<CommercialItemInfo> getCommercialTypes() {
        return commercialTypes;
    }

    public void setCommercialTypes(List<CommercialItemInfo> commercialTypes) {
        this.commercialTypes = commercialTypes;
    }

    public List<ShopItemInfo> getShops() {
        return shops;
    }

    public void setShops(List<ShopItemInfo> shops) {
        this.shops = shops;
    }

    public static  class  ShopItemInfo{
        /**
         * id
         */
        @Field(value = "Id")
        private long id;
        /**
         * 名称
         */
        @Field(value = "Name")
        private String name;

        public long getId() {
            return id;
        }

        public void setId(long id) {
            this.id = id;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }
    }

    public static class CommercialItemInfo
    {
        /**
         * id
         */
        @Field(value = "ID")
        private long id;
        /**
         * 名称
         */
        @Field(value = "Name")
        private String name;
        /**
         * 父级ID
         */
        @Field(value = "ParentID")
        private long parentId;
        /**
         * 父级Name
         */
        @Field(value = "ParentName")
        private String parentName;

        public long getId() {
            return id;
        }

        public void setId(long id) {
            this.id = id;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public long getParentId() {
            return parentId;
        }

        public void setParentId(long parentId) {
            this.parentId = parentId;
        }

        public String getParentName() {
            return parentName;
        }

        public void setParentName(String parentName) {
            this.parentName = parentName;
        }
    }
}
