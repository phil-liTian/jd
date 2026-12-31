package com.jd.mallcoo.custom.mp.contract.request.taikoo;

import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.dto.taikoo.ExchangeCouponCategoryDto;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 16:58
 * @Desc
 */
public class SaveCategoryRequest extends BaseIdRequest {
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
    private ExchangeCouponCategoryDto.PartnerDto partner;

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

    public ExchangeCouponCategoryDto.PartnerDto getPartner() {
        return partner;
    }

    public void setPartner(ExchangeCouponCategoryDto.PartnerDto partner) {
        this.partner = partner;
    }
}
