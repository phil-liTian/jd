package com.jd.mallcoo.custom.contract.request.ifc;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetVenueOrderRequest extends BasePageRequest {

    @ApiModelProperty(value = "用户id")
    private long userId;

    /**
     * 订单状态: 待审核 已审核 已驳回 已取消
     * 0:待审核
     * 1:已审核(管理员审核通过)
     * 2:已驳回(管理员审核驳回)
     * 3:已取消
     */
    @ApiModelProperty(value = "订单状态")
    private Integer status;

    /**
     * 排序: 0:顺序 1:倒序
     * 0:顺序
     * 1:倒序
     */
    @ApiModelProperty(value = "排序: 0:顺序 1:倒序")
    private int type;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }
}
