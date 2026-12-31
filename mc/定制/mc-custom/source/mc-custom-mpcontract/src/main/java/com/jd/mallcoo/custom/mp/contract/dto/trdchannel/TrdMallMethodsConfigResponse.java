package com.jd.mallcoo.custom.mp.contract.dto.trdchannel;

import java.util.List;

public class TrdMallMethodsConfigResponse {
    private Long item1;
    private List<GetMallMethodsConfigResponse> item2;

    public Long getItem1() {
        return item1;
    }

    public void setItem1(Long item1) {
        this.item1 = item1;
    }

    public List<GetMallMethodsConfigResponse> getItem2() {
        return item2;
    }

    public void setItem2(List<GetMallMethodsConfigResponse> item2) {
        this.item2 = item2;
    }
}
