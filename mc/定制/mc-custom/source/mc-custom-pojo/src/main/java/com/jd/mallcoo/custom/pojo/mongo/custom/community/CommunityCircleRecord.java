package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 *塘订阅记录
 * @author liuxiaoqing45
 * @date 2022-09-16
 */
@Document(collection = "CommunityCircleRecord")
public class CommunityCircleRecord  extends BaseIDEntity {

    /**
     * 塘ID
     */
    @Field(value = "CircleId")
    private long circleId;
    /**
     * 1.订阅塘
     */
    @Field(value = "Type")
    private int type;
    //region 订阅人信息
    /**i
     * 用户ID
     */
    @Field(value = "UserId")
    private  long userId;

    /**
     * 头像
     */
    @Field("Avatar")
    private String avatar;
    /**
     * 昵称
     */
    @Field(value = "NickName")
    private String nickName;
    //endregion
    /**
     * 标签ID
     */
    @Field(value = "TagId")
    private  long tagId;

    public long getTagId() {
        return tagId;
    }

    public void setTagId(long tagId) {
        this.tagId = tagId;
    }

    public long getCircleId() {
        return circleId;
    }

    public void setCircleId(long circleId) {
        this.circleId = circleId;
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

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }
}
