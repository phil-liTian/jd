package com.jd.mallcoo.custom.contract.request.tgl.vic;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 查询预约信息请求
 * @author system
 * @date 2025/10/16
 */
public class GetVicReservationInfoRequest extends BaseUserIdRequest {

    /**
     * 预约记录ID，可选参数，不传则查询用户最新预约记录
     */
    @ApiModelProperty(value = "预约记录ID", required = false)
    private Long reservationId;

    /**
     * 获取预约记录ID
     * @return 预约记录ID
     */
    public Long getReservationId() {
        return reservationId;
    }

    /**
     * 设置预约记录ID
     * @param reservationId 预约记录ID
     */
    public void setReservationId(Long reservationId) {
        this.reservationId = reservationId;
    }
}