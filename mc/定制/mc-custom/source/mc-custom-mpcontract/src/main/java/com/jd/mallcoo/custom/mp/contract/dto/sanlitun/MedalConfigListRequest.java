package com.jd.mallcoo.custom.mp.contract.dto.sanlitun;


import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

public class MedalConfigListRequest extends BasePageRequest {
    private  Long medalId;
    private String name_en;

    public Long getMedalId() {
        return medalId;
    }

    public void setMedalId(Long medalId) {
        this.medalId = medalId;
    }

    public String getName_en() {
        return name_en;
    }

    public void setName_en(String name_en) {
        this.name_en = name_en;
    }
}
