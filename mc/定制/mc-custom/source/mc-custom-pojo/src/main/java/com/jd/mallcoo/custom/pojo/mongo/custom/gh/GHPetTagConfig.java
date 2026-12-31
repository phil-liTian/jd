package com.jd.mallcoo.custom.pojo.mongo.custom.gh;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 天环 宠物标签配置
 */
@Document(collection = "GHPetTagConfig")
public class GHPetTagConfig extends BaseMallIdEntity {

    /**
     * 标签ID
     */
    @Field(value = "TagId")
    private Long tagId;

    /**
     * 是否启用：1启用 0禁用
     */
    @Field(value = "IsEnable")
    private Integer isEnable = 1;

    public Long getTagId() {
        return tagId;
    }

    public void setTagId(Long tagId) {
        this.tagId = tagId;
    }

    public Integer getIsEnable() {
        return isEnable;
    }

    public void setIsEnable(Integer isEnable) {
        this.isEnable = isEnable;
    }
}
