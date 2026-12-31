package com.jd.mallcoo.custom.mp.contract.request.xtd3service;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.util.List;

/**
 * 新天地V3 MP 服务分类/服务项 拖拽排序请求
 */
public class Xtd3ServiceSortRequest extends BaseMallIDRequest {

    /** 排序后的ID列表，按顺序排列 */
    private List<Long> ids;

    public List<Long> getIds() { return ids; }
    public void setIds(List<Long> ids) { this.ids = ids; }
}
