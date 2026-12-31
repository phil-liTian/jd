package com.jd.mallcoo.custom.mp.contract.request.xtd3service;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * 新天地V3 MP 服务分类/服务项 状态/置顶切换请求
 */
public class Xtd3ServiceStatusRequest extends BaseMallIDRequest {

    /** 记录ID */
    private long id;

    public long getId() { return id; }
    public void setId(long id) { this.id = id; }
}
