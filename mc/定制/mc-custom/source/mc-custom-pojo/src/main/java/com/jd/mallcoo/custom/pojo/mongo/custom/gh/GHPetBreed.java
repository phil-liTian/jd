package com.jd.mallcoo.custom.pojo.mongo.custom.gh;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 天环 宠物品种
 */
@Document(collection = "GHPetBreed")
public class GHPetBreed extends BaseMallIdEntity {

    /**
     * 品种名称
     */
    @Field(value = "Name")
    private String name;

    /**
     * 类型：dog/cat/other
     */
    @Field(value = "Type")
    private String type;

    /**
     * 排序
     */
    @Field(value = "Sort")
    private Integer sort;

    /**
     * 状态：1启用 0禁用
     */
    @Field(value = "Status")
    private Integer status = 1;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getType() {
        return type;
    }

    public void setType(String type) {
        this.type = type;
    }

    public Integer getSort() {
        return sort;
    }

    public void setSort(Integer sort) {
        this.sort = sort;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
