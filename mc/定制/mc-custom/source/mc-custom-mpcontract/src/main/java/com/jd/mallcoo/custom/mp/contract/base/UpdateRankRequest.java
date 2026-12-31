package com.jd.mallcoo.custom.mp.contract.base;

import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-12-09
 */
public class UpdateRankRequest  extends IdRequest{

    @ApiModelProperty(value = "权重",name = "rank")
    private long rank;

    public long getRank() {
        return rank;
    }

    public void setRank(long rank) {
        this.rank = rank;
    }
}
