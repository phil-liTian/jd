package com.jd.mallcoo.custom.mp.contract.dto.ifs;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2023-06-30
 */
public class MedalDiscountDto {
    /**
     * 随机数
     */
    @JsonProperty("Id")
    private String  id;
    /**
     * 勋章ID
     */
    @JsonProperty("MedalId")
    private long medalId;
    /**
     * 勋章名称
     */
    @JsonProperty("MedalName")
    private String  medalName;
    /**
     * 积分
     */
    @JsonProperty("Bonus")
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
        return bonus;
    }

    public void setBonus(long bonus) {
        this.bonus = bonus;
    }
}
