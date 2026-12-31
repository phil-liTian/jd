package com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 金光华 - 储值卡 - 全局配置
 */
@Document(collection = "JGHStoredConfig")
public class JGHStoredConfig extends BaseMallIdEntity {

    /**
     * 使用须知
     */
    @Field(value = "Notice")
    private String notice;

    /**
     * 协议
     */
    @Field(value = "Agreement")
    private String agreement;

    /**
     * 头图列表
     */
    @Field(value = "ImageList")
    private List<TopImageModel> imageList;

    /**
     * 储值卡分类列表
     */
    @Field(value = "CategoryList")
    private List<CardCategoryModel> categoryList;


    public String getNotice() {
        return notice;
    }

    public void setNotice(String notice) {
        this.notice = notice;
    }

    public String getAgreement() {
        return agreement;
    }

    public void setAgreement(String agreement) {
        this.agreement = agreement;
    }

    public List<TopImageModel> getImageList() {
        return imageList;
    }

    public void setImageList(List<TopImageModel> imageList) {
        this.imageList = imageList;
    }

    public List<CardCategoryModel> getCategoryList() {
        return categoryList;
    }

    public void setCategoryList(List<CardCategoryModel> categoryList) {
        this.categoryList = categoryList;
    }
}
