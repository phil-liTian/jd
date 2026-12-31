package com.jd.mallcoo.custom.mpcore.client.gift.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-07-06
 */
public class GiftListResponse extends ResultVO<List<GiftModel>> {
    /**
     * 总数量
     */
    @JsonProperty("c")
    private long count;

    public long getCount() {
        return count;
    }

    public void setCount(long count) {
        this.count = count;
    }
}
