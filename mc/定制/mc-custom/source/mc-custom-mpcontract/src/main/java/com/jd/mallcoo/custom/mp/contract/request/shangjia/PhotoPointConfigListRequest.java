package com.jd.mallcoo.custom.mp.contract.request.shangjia;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequestV2;

public class PhotoPointConfigListRequest extends BasePageRequestV2 {
    /**
     * 商户id
     */
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
