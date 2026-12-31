package com.jd.mallcoo.custom.contract.dto.yidigang;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

public class UpdateMonthCardTypeRequest extends BaseMallIDRequest {
    private Long yaunlai;
    private Long xianzai;
    private Integer type;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Long getYaunlai() {
        return yaunlai;
    }

    public void setYaunlai(Long yaunlai) {
        this.yaunlai = yaunlai;
    }

    public Long getXianzai() {
        return xianzai;
    }

    public void setXianzai(Long xianzai) {
        this.xianzai = xianzai;
    }
}
