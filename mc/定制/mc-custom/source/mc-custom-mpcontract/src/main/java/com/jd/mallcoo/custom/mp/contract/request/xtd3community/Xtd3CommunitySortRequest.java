package com.jd.mallcoo.custom.mp.contract.request.xtd3community;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.util.List;

/**
 * 新天地V3 MP 社区认证配置 拖拽排序请求
 */
public class Xtd3CommunitySortRequest extends BaseMallIDRequest {

    /** 排序后的ID列表，按顺序排列 */
    private List<Long> ids;

    public List<Long> getIds() { return ids; }
    public void setIds(List<Long> ids) { this.ids = ids; }
}
