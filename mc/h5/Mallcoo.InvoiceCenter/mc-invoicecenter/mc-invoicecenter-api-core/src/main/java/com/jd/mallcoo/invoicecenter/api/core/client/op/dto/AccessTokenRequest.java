package com.jd.mallcoo.invoicecenter.api.core.client.op.dto;

import com.jd.mallcoo.invoicecenter.api.core.client.base.BaseMallIDRequest;
import com.jdd.mallcoo.user.login.BaseRequest;

/**
 * @author : penghaiqing3
 * @date : 2023/10/20 10:50
 * @desc : 文件描述
 */
public class AccessTokenRequest extends BaseMallIDRequest {

    public AccessTokenRequest(long mid) {
        this.setMallID(mid);
    }

    /**
     * appid
     */
    public String appID;
}
