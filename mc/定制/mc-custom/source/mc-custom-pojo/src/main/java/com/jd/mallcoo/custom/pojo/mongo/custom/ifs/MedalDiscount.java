package com.jd.mallcoo.custom.pojo.mongo.custom.ifs;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2023-06-30
 */
public class MedalDiscount {
    /**
     * 随机数
     */
    @Field("Id")
    private String  id;
    /**
     * 勋章ID
     */
    @Field("MedalId")
    private long medalId;
    /**
     * 勋章名称
     */
    @Field("MedalName")
    private String  medalName;
    /**
     * 积分
     */
    @Field("Bonus")
    private long bonus;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public long getMedalId() {
        return medalId;
    }

    public void setMedalId(long medalId) {
        this.medalId = medalId;
    }

    public String getMedalName() {
        return medalName;
    }

    public void setMedalName(String medalName) {
        this.medalName = medalName;
    }

    public long getBonus() {
        return this.bonus;
    }

    public void setBonus(long bonus) {
        this.bonus = bonus;
    }
}
