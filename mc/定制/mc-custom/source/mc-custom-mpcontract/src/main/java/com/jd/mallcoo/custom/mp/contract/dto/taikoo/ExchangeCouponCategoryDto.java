package com.jd.mallcoo.custom.mp.contract.dto.taikoo;

import com.jd.mallcoo.custom.mp.contract.base.BaseIdDto;

/**
 * @Author penghaiqing3
 * @Date 2025/1/8 15:42
 * @Desc TODO
 */
public class ExchangeCouponCategoryDto extends BaseIdDto {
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
    private boolean show = true;

    /**
     * 是否关联商场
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
    private PartnerDto partner;

    /**
     * 数据状态 1：正常 2:冻结 3:删除
     */
    private int bizStatus;

    public int getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(int bizStatus) {
        this.bizStatus = bizStatus;
    }

    public static class PartnerDto {
        /**
         * 名称
         */
        private String name;

        /**
         * 合作方代码
         */
        private String code;

        /**
         * 介绍
         */
        private String introduction;

        /**
         * 封面图链接
         */
        private String coverImageUrl;

        /**
         * 合作方概要
         */
        private String overview;

        // Getters and setters


        public String getOverview() {
            return overview;
        }

        public void setOverview(String overview) {
            this.overview = overview;
        }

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

    public PartnerDto getPartner() {
        return partner;
    }

    public void setPartner(PartnerDto partner) {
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
        return show;
    }

    public void setShow(boolean show) {
        this.show = show;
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

