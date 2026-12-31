package com.jd.mallcoo.custom.contract.request.hj;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 查询便民服务（GOODSCOLLECTION）物品列表请求
 * 用于 host-service 内部服务调用
 */
public class HJReceiveServiceItemListRequest extends BaseMallIDRequest {

    /**
     * 用户ID，用于匹配卡级对应的支付金额/积分；不传则不返回价格信息
     */
    @JsonProperty("UserID")
    @ApiModelProperty(value = "用户ID")
    private Long userId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

}