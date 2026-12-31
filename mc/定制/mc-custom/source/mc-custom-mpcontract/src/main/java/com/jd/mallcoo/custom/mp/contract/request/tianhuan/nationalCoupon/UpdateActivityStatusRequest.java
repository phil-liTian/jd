package com.jd.mallcoo.custom.mp.contract.request.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-08-15
 */
public class UpdateActivityStatusRequest extends BaseMallIDRequest {

    /**
     * 状态
     */
    @JsonProperty("Status")
    private int status;
    /**
     * id
     */
    @JsonProperty("Id")
    private  Long id;
    /**
     * id列表
     */
    @JsonProperty("Ids")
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

