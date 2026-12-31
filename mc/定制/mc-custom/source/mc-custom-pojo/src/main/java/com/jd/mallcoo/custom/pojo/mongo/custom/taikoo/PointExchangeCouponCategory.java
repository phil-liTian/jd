package com.jd.mallcoo.custom.pojo.mongo.custom.taikoo;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 11:27
 * @Desc 积分兑券-配置分类表
 */
@Document(collection = "PointExchangeCouponCategory")
public class PointExchangeCouponCategory extends BaseMallIdEntity {

    /**
     * 父级分类编码(无为一级分类)
     */
    private Long parentId;

    /**
     * 分类级别
     */
    private int level;

    /**
     * 分类名称
     */
    private String categoryName;

    /**
     * 前端是否展示
     */
    @Field("isShow")
    private boolean isShow = true;

    /**
     * 是否关联商场（一级分类设置，二级分类使用一级分类设置）
     */
    private boolean relatedMall = false;

    /**
     * 关联Id
     */
    private Long relatedId;

    /**
     * 关联名称
     */
    private String relatedName;

    /**
     * 权重
     */
    private int weight;

    /**
     *  合作方信息（非关联项目需要设置）
     */
    private Partner partner;

    public static class Partner {
        /**
         * 名称
         */
        private String name;

        /**
         * 合作方代码
         */
        private String code;

        /**
         * 合作方概要
         */
        private String overview;

        /**
         * 介绍
         */
        private String introduction;

        /**
         * 封面图链接
         */
        private String coverImageUrl;

        public String getOverview() {
            return overview;
        }

        public void setOverview(String overview) {
            this.overview = overview;
        }

        // Getters and setters
        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public String getCode() {
            return code;
        }

        public void setCode(String code) {
            this.code = code;
        }

        public String getIntroduction() {
            return introduction;
        }

        public void setIntroduction(String introduction) {
            this.introduction = introduction;
        }

        public String getCoverImageUrl() {
            return coverImageUrl;
        }

        public void setCoverImageUrl(String coverImageUrl) {
            this.coverImageUrl = coverImageUrl;
        }
    }

    public Partner getPartner() {
        return partner;
    }

    public void setPartner(Partner partner) {
        this.partner = partner;
    }

    public Long getParentId() {
        return parentId;
    }

    public void setParentId(Long parentId) {
        this.parentId = parentId;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public boolean isShow() {
        return isShow;
    }

    public void setShow(boolean show) {
        isShow = show;
    }

    public boolean isRelatedMall() {
        return relatedMall;
    }

    public void setRelatedMall(boolean relatedMall) {
        this.relatedMall = relatedMall;
    }

    public Long getRelatedId() {
        return relatedId;
    }

    public void setRelatedId(Long relatedId) {
        this.relatedId = relatedId;
    }

    public String getRelatedName() {
        return relatedName;
    }

    public void setRelatedName(String relatedName) {
        this.relatedName = relatedName;
    }

    public int getWeight() {
        return weight;
    }

    public void setWeight(int weight) {
        this.weight = weight;
    }

    public int getLevel() {
        return level;
    }

    public void setLevel(int level) {
        this.level = level;
    }


}

