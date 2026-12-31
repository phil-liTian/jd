package com.jd.mallcoo.custom.contract.request.hj;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.dto.hj.HuiJuPageDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-04-13
 */
@ApiModel(value = "分页获取广播登记记录")
public class BroadcastRegistrationRecordRequest extends BaseMallIDRequest {
    /**
     * 分页数据
     */
    @ApiModelProperty(value = "分页数据",name = "Page")
    @JsonProperty("Page")
    private HuiJuPageDto page;

    /**
     * 下单状态
     * -1：已取消
     * 1:已下单
     */
    @ApiModelProperty(value = "下单状态（-1：已取消，1：已下单）",name = "OrderStatus")
    @JsonProperty("OrderStatus")
    private  Integer orderStatus;

    public Integer getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(Integer orderStatus) {
        this.orderStatus = orderStatus;
    }

    public HuiJuPageDto getPage() {
        return page;
    }

    public void setPage(HuiJuPageDto page) {
        this.page = page;
    }
}
