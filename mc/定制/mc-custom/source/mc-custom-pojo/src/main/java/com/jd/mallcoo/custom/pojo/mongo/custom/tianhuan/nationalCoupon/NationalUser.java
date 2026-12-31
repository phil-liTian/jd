package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseStringEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025/9/3
 */
@Document(collection = "THNationalUser")
public class NationalUser extends BaseStringEntity {

    /**
     * 用户ID
     */
    @Field("UserId")
    private long userId;

    /**
     * openid
     */
    @Field("OpenId")
    private  String openId;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getOpenId() {
        return openId;
    }

    public void setOpenId(String openId) {
        this.openId = openId;
    }
}
