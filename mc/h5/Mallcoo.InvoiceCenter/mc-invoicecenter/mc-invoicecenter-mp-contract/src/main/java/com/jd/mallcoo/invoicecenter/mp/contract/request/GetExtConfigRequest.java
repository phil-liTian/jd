package com.jd.mallcoo.invoicecenter.mp.contract.request;

import com.jd.mallcoo.invoicecenter.mp.contract.base.BaseMallIdRequest;

/**
 * @author : penghaiqing3
 * @date : 2023/8/17 15:07
 * @desc : 文件描述
 */
public class GetExtConfigRequest extends BaseMallIdRequest {

    /**
     * 配置Key
     */
    private String key;

    public String getKey() {
        return key;
    }

    public void setKey(String key) {
        this.key = key;
    }
}
