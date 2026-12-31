package com.jdd.mallcoo.crm.risk.control.mp.client.vo.v2;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author yuanchengman
 * @date 2020-12-18
 */
public class BonusLimitVO {
    /**
     * 异常积分待审核条数
     */
    @JsonProperty("BonusLimitCount")
    private Long count;

    public Long getCount() {
        return count;
    }

    public void setCount(Long count) {
        this.count = count;
    }
}
