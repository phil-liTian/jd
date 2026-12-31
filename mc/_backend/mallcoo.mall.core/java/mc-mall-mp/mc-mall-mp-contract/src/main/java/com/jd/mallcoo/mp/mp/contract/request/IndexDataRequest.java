package com.jd.mallcoo.mp.mp.contract.request;

import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 首页数据请求
 *
 * @author mallcoo
 */
@Schema(description = "首页数据请求")
public class IndexDataRequest {

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 类型 1|总微信粉丝数 2|积分使用数 3|券发放数 4|总会员卡数 5|车场缴费 6|团购
     */
    @Schema(description = "类型 1|总微信粉丝数 2|积分使用数 3|券发放数 4|总会员卡数 5|车场缴费 6|团购")
    private Integer type;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }
}
