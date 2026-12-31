package com.jd.mallcoo.custom.mp.contract.request.zhuoyue;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.util.List;

/**
 * @author liuxiaoqing
 * @date 2025-02-16
 * @description
 */
public class UpdateSearchFoundStatusRequest extends BaseMallIDRequest {

    /**
     * 状态
     */
    private int status;
    /**
     * id
     */
    private  Long id;
    /**
     * id列表
     */
    private List<Long> ids;

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public List<Long> getIds() {
        return ids;
    }

    public void setIds(List<Long> ids) {
        this.ids = ids;
    }
}
