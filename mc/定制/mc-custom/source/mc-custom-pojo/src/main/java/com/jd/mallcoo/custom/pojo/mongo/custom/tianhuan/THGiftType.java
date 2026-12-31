package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 礼品类型
 */
@Document(collection = "THGiftType")
public class THGiftType extends BaseMallIdEntity {
    /**
     * 类型名称
     */
    @Field("TypeName")
    private String typeName;
    /**
     * 类型名称
     */
    @Field("TypeId")
    private Long typeId;

    public String getTypeName() {
        return typeName;
    }

    public void setTypeName(String typeName) {
        this.typeName = typeName;
    }

    public Long getTypeId() {
        return typeId;
    }

    public void setTypeId(Long typeId) {
        this.typeId = typeId;
    }
}
