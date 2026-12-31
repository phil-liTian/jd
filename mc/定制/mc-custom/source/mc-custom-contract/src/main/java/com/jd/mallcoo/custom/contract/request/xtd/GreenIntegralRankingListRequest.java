package com.jd.mallcoo.custom.contract.request.xtd;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-08-11
 */
public class GreenIntegralRankingListRequest extends BasePageRequest {
    /**
     * 数量
     */
    @ApiModelProperty(value = "类型(1:周排行榜；2：总排行榜)",name = "Type")
    @JsonProperty("Type")
    private int type;

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }
}
