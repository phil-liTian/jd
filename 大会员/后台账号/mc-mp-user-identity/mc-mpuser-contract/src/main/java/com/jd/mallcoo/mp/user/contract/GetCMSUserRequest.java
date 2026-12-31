package com.jd.mallcoo.mp.user.contract;

import com.jd.mallcoo.rpc.rest.entity.RestHeader;

/**
 * @author zzc
 * 获取登录用户Request
 */
public class GetCMSUserRequest {

    private RestHeader header;

    public RestHeader getHeader() {
        return header;
    }

    public void setHeader(RestHeader header) {
        this.header = header;
    }
}
