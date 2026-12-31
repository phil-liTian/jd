package com.jd.mallcoo.custom.contract.dto.yidigang;

public class MonthConfigResponse {
    private Integer durationMonth;
    private String topPhoto;
    private Boolean type0;
    private Boolean type1;

    public Boolean getType0() {
        return type0;
    }

    public void setType0(Boolean type0) {
        this.type0 = type0;
    }

    public Boolean getType1() {
        return type1;
    }

    public void setType1(Boolean type1) {
        this.type1 = type1;
    }

    public Integer getDurationMonth() {
        return durationMonth;
    }

    public void setDurationMonth(Integer durationMonth) {
        this.durationMonth = durationMonth;
    }

    public String getTopPhoto() {
        return topPhoto;
    }

    public void setTopPhoto(String topPhoto) {
        this.topPhoto = topPhoto;
    }
}
