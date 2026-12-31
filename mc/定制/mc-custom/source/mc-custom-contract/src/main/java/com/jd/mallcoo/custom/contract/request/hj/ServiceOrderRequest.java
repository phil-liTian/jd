package com.jd.mallcoo.custom.contract.request.hj;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.dto.hj.HuiJuPageDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

@ApiModel(value = "荟聚服务订单接口")
public class ServiceOrderRequest extends BaseMallIDRequest {
    /**
     * 分页数据
     */
    @ApiModelProperty(value = "分页数据",name = "Page")
    @JsonProperty("Page")
    private HuiJuPageDto page;

    public HuiJuPageDto getPage() {
        return page;
    }

    public void setPage(HuiJuPageDto page) {
        this.page = page;
    }

    /**
     * 0:全部订单
     * 1:物品领取
     * 2:礼品包装
     * 3:广播服务
     * 4:失物招领
     * 5:排队订单
     */
    @ApiModelProperty(value = "服务类型",name = "Type")
    @JsonProperty("Type")
    private Integer type;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    @ApiModelProperty(value = "广播登记：下单状态（-1：已取消，1：已下单）；物品/礼品订单：（1:待支付，2：已支付，3：订单关闭）；失物状态( -1:未找到,0：无意义,1:已找到)",name = "OrderStatus")
    @JsonProperty("OrderStatus")
    private  Integer orderStatus;

    public Integer getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(Integer orderStatus) {
        this.orderStatus = orderStatus;
    }

    /**
     * 1：客服台失物招领
     * 2：失物登记
     *项目类型
     */
    @ApiModelProperty(value = "失物招领类型（1：客服台失物招领，2：失物登记）",name="ProjectType")
    @JsonProperty("ProjectType")
    private  int projectType;

    public int getProjectType() {
        return projectType;
    }

    public void setProjectType(int projectType) {
        this.projectType = projectType;
    }


}
