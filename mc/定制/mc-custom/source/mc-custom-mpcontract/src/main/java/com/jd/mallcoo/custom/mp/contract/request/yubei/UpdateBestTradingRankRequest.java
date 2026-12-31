package com.jd.mallcoo.custom.mp.contract.request.yubei;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class UpdateBestTradingRankRequest extends BaseMallIDRequest {
    /*ID*/
    @ApiModelProperty(value = "ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }


    /*权重*/
    @ApiModelProperty(value = "权重")
    private Integer rank;

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
    }
}
