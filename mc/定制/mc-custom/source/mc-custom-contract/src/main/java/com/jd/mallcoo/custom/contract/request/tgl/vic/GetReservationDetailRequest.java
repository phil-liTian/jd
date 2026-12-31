package com.jd.mallcoo.custom.contract.request.tgl.vic;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;

/**
 * 预约详情请求
 * 用于查询指定预约记录的详细信息
 * @author system
 * @date 2025/10/16
 */
public class GetReservationDetailRequest extends BaseUserIdRequest {

    /**
     * 预约记录ID
     * 用于唯一标识预约记录
     */
    @ApiModelProperty(value = "预约记录ID", required = true)
    @NotBlank(message = "预约记录ID不能为空")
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