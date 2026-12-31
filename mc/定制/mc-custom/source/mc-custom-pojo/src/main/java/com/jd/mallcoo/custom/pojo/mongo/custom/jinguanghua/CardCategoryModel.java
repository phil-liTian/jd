package com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua;

import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;
import java.util.UUID;

public class CardCategoryModel implements Serializable {
    public CardCategoryModel(String categoryID, String title) {
        if(StringUtils.isEmpty(categoryID)){
            this.setCategoryID(UUID.randomUUID().toString());
        }else{
            this.setCategoryID(categoryID);
        }
        this.setTitle(title);
    }

    public CardCategoryModel(String title) {
        this.setCategoryID(UUID.randomUUID().toString());
        this.setTitle(title);
    }
    public CardCategoryModel() {
        this.setCategoryID(UUID.randomUUID().toString());
    }

    /**
     * 分类ID
     */
    @Field(value = "CategoryID")
    private String categoryID;
    /**
     * 分类标题
     */
    @Field(value = "Title")
    private String title;

    public String getCategoryID() {
        return categoryID;
    }

    public void setCategoryID(String categoryID) {
        this.categoryID = categoryID;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }
}
