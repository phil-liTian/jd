package com.jd.mallcoo.custom.mp.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseEntityDto;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2022-08-15
 */
public class GreenIntegralRuleDto extends BaseEntityDto {
    /**
     * 规则层级
     */
    @JsonProperty(value = "RuleLevel")
    private Integer ruleLevel;
    /**
     * 规则名称
     */
    @JsonProperty(value = "RuleName")
    private String ruleName;
    /**
     * 生效时间
     */
    @JsonProperty(value = "EffectiveTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime effectiveTime;
    /**
     * 积分
     */
    @JsonProperty(value = "Integral")
    private  long integral;
    /**
     * 商户
     */
    @JsonProperty(value = "Shops")
    private List<ShopItemInfo> shops;
    /**
     * 业态
     */
    @JsonProperty(value = "CommercialTypes")
    private List<CommercialItemInfo> commercialTypes;
    /**
     * 状态
     * -1：删除，
     * 0：禁用
     * 1：启用
     */
    @JsonProperty(value = "Status")
    private Integer status;

    /**
     * 业态
     */
    @JsonProperty(value = "CommercialTypesName")
    private String commercialTypesName;
    /**
     * 商户
     */
    @JsonProperty(value = "ShopsName")
    private String shopsName;

    public String getCommercialTypesName() {
        return commercialTypesName;
    }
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

    public List<ShopItemInfo> getShops() {
        return shops;
    }

    public void setShops(List<ShopItemInfo> shops) {
        this.shops = shops;
        if(!CollectionUtils.isEmpty(shops)){
            this.shopsName=shops.stream().map(ShopItemInfo::getName).collect(Collectors.joining(","));
        }
    }

    public List<CommercialItemInfo> getCommercialTypes() {
        return commercialTypes;
    }

    public void setCommercialTypes(List<CommercialItemInfo> commercialTypes) {
        this.commercialTypes = commercialTypes;
        if(!CollectionUtils.isEmpty(commercialTypes)){
            var group=commercialTypes.parallelStream()
                    .collect(Collectors.groupingBy(CommercialItemInfo::getParentName));
            List<String> commercialTypeNames=new ArrayList<>();
            group.forEach((key, value) -> {
                var name=key+"-";
                name+= value.stream().map(CommercialItemInfo::getName).collect(Collectors.joining(","));
                commercialTypeNames.add(name);
            });
            this.commercialTypesName=commercialTypeNames.stream().collect(Collectors.joining(","));
        }
    }

    public String getShopsName() {
        return shopsName;
    }
    public static  class  ShopItemInfo{
        /**
         * id
         */
        private long id;
        /**
         * 名称
         */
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
        @JsonProperty(value = "ID")
        private long id;
        /**
         * 名称
         */
        @JsonProperty(value = "Name")
        private String name;
        /**
         * 父级ID
         */
        @JsonProperty(value = "ParentID")
        private long parentId;
        /**
         * 父级Name
         */
        @JsonProperty(value = "ParentName")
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
