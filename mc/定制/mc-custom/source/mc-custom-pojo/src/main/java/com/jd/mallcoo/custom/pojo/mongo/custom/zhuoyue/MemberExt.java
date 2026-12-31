package com.jd.mallcoo.custom.pojo.mongo.custom.zhuoyue;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2023-04-07
 */
@Document(collection = "ZhuoYueMemberExt")
public class MemberExt extends BaseEntity {
    /**
     * 用户ID
     */
    @Field(value = "UserId")
    private long userId;
    /**
     * 备注
     */
    @Field(value = "Remarks")
    private String remarks;
    /**
     * 最后一次修改的商场
     */
    @Field(value = "MallId")
    private long mallId;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }
}
