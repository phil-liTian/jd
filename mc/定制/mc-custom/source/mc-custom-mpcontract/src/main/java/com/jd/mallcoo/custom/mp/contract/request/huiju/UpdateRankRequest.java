package com.jd.mallcoo.custom.mp.contract.request.huiju;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-07-27
 */
public class UpdateRankRequest extends BaseMallIDRequest {
    /**
     * 标签名称
     */
    @ApiModelProperty(value = "标签ID",name = "ID")
    @JsonProperty("Id")
    private long id;
    /**
     * 权重
     */
    @ApiModelProperty(value = "权重",name = "Rank")
    @JsonProperty("Rank")
    private  long rank;

    public long getRank() {
        return rank;
    }

    public void setRank(long rank) {
        this.rank = rank;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }
}
