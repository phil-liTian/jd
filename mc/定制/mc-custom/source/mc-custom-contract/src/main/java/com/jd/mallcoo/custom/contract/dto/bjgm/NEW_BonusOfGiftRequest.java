package com.jd.mallcoo.custom.contract.dto.bjgm;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class NEW_BonusOfGiftRequest extends BaseUserIdRequest {
    private String ativityId;
    private Integer num;
    private String seasonId;

    public String getAtivityId() {
        return ativityId;
    }

    public void setAtivityId(String ativityId) {
        this.ativityId = ativityId;
    }

    public Integer getNum() {
        return num;
    }

    public void setNum(Integer num) {
        this.num = num;
    }

    public String getSeasonId() {
        return seasonId;
    }

    public void setSeasonId(String seasonId) {
        this.seasonId = seasonId;
    }
}
