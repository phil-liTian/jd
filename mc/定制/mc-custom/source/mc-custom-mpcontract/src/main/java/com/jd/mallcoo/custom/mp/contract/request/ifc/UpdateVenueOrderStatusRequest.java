package com.jd.mallcoo.custom.mp.contract.request.ifc;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class UpdateVenueOrderStatusRequest extends BaseMallIDRequest {

    /*ID*/
    @ApiModelProperty(value = "ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    /**
     * 订单状态: 待审核 已审核 已驳回 已取消
     * 0:待审核
     * 1:已审核(管理员审核通过)
     * 2:已驳回(管理员审核驳回)
     * 3:已取消
     */
    @ApiModelProperty(value = "卡状态")
    private Integer status;

    @ApiModelProperty(value = "订单备注")
    private String remark;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
