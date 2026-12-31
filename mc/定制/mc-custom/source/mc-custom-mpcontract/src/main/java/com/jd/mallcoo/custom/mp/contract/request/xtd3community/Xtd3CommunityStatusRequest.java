package com.jd.mallcoo.custom.mp.contract.request.xtd3community;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * 新天地V3 MP 社区认证配置 启停切换请求
 */
public class Xtd3CommunityStatusRequest extends BaseMallIDRequest {

    /** 记录ID */
    private long id;

    public long getId() { return id; }
    public void setId(long id) { this.id = id; }
}
