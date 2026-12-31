package com.jd.mallcoo.custom.contract.request.xtd3service;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

/**
 * 新天地V3 C端 服务项详情请求
 */
public class Xtd3ServiceItemDetailRequest extends BaseUserIdRequest {

    /** 服务项ID */
    private long itemId;

    public long getItemId() {
        return itemId;
    }

    public void setItemId(long itemId) {
        this.itemId = itemId;
    }
}
