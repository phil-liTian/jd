package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2025-08-05
 */
@Document(collection = "THNationalCategory")
public class NationalCategory extends BaseMallIdEntity {

    /**
     * 活动名称
     */
    @Field("Name")
    private String name;
    /**
     * 状态
     */
    @Field("Status")
    private int status;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
