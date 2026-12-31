package com.jd.mallcoo.custom.contract.dto.taikoo;

/**
 * @Author penghaiqing3
 * @Date 2025/3/4 16:31
 * @Desc 合作方
 */
public class PartnerModel {

    /**
     * 所属二级分类ID
     */
    private long subCategoryId;

    /**
     * 所属二级分类名称
     */
    private String subCategoryName;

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

    public long getSubCategoryId() {
        return subCategoryId;
    }

    public void setSubCategoryId(long subCategoryId) {
        this.subCategoryId = subCategoryId;
    }

    public String getSubCategoryName() {
        return subCategoryName;
    }

    public void setSubCategoryName(String subCategoryName) {
        this.subCategoryName = subCategoryName;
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

    public String getOverview() {
        return overview;
    }

    public void setOverview(String overview) {
        this.overview = overview;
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
