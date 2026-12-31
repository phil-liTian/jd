package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 *塘和频道和话题的关系
 * @author liuxiaoqing45
 * @date 2022-09-16
 */
@Document(collection = "CommunityCircleRelationship")
public class CommunityCircleRelationship extends BaseIDEntity {
    /**
     * 塘ID
     */
    @Field(value = "CircleId")
    private long circleId;
    /**
     *频道或者话题的Id
     */
    @Field(value = "ExternalId")
    private long externalId;
    /**
     * 频道或者话题的名称
     */
    @Field(value = "ExternalName")
    private String externalName;
    /**
     * 类型
     * 1:频道
     * 2：话题
     */
    @Field(value = "Type")
    private int type;

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public long getCircleId() {
        return circleId;
    }

    public void setCircleId(long circleId) {
        this.circleId = circleId;
    }

    public long getExternalId() {
        return externalId;
    }

    public void setExternalId(long externalId) {
        this.externalId = externalId;
    }

    public String getExternalName() {
        return externalName;
    }

    public void setExternalName(String externalName) {
        this.externalName = externalName;
    }
}
