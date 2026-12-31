package com.jd.mallcoo.custom.mp.contract.dto.wuyue;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.response.wuyue.WYParkInfoRes;

import java.util.List;

public class saveMallParkNumRequest extends BaseMallIDRequest {
    private List<WYParkInfoRes> wyParkInfoRes;

    public List<WYParkInfoRes> getWyParkInfoRes() {
        return wyParkInfoRes;
    }

    public void setWyParkInfoRes(List<WYParkInfoRes> wyParkInfoRes) {
        this.wyParkInfoRes = wyParkInfoRes;
    }
}
