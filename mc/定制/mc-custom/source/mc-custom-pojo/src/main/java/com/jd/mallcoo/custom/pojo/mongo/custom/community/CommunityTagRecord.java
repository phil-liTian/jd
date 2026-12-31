package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2022-09-17
 */
@Document(collection = "CommunityTagRecord")
public class CommunityTagRecord extends BaseIDEntity {
    /**
     * 评论ID
     */
    @Field(value = "TagId")
    private  long tagId;
    /**
     * 1.订阅标签
     */
    @Field(value = "Type")
    private int type;
    /**
     * 用户ID
     */
    @Field(value = "UserId")
    private  long userId;

    public long getTagId() {
        return tagId;
    }

    public void setTagId(long tagId) {
        this.tagId = tagId;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }
}
