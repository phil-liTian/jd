package com.jd.mallcoo.custom.contract.dto.taikoo;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;

/**
 * @Author penghaiqing3
 * @Date 2025/1/13 15:42
 * @Desc TODO
 */
public class GiftInfoDetailRequest extends BaseMallIDRequest {

    /**
     * 礼品id
     */
    private long id;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }
}
