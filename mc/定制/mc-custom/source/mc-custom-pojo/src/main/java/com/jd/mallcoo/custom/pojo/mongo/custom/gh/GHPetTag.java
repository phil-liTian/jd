package com.jd.mallcoo.custom.pojo.mongo.custom.gh;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 光环 宠物标签预设
 */
@Document(collection = "GHPetTag")
public class GHPetTag extends BaseMallIdEntity {

    @Field(value = "Name")
    private String name;

    @Field(value = "UseCount")
    private Integer useCount = 0;

    @Field(value = "IsEnable")
    private Integer isEnable = 1;

    @Field(value = "Status")
    private Integer status = 1;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getUseCount() {
        return useCount;
    }

    public void setUseCount(Integer useCount) {
        this.useCount = useCount;
    }

    public Integer getIsEnable() {
        return isEnable;
    }

    public void setIsEnable(Integer isEnable) {
        this.isEnable = isEnable;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
