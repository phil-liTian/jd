package com.jd.mallcoo.custom.contract.request.tgl.vic;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDate;

/**
 * 查询用户免费预约次数请求
 * 继承BaseUserIdRequest，包含用户ID和商场ID即可查询用户免费预约次数
 * @author system
 * @date 2025/10/16
 */
public class GetUserFreeReservationCountRequest extends BaseUserIdRequest {

    /**
     * 预约类型（1:提前预约, 2:临时入场）
     */
    private Integer reservationCategory;

    /**
     * 下午茶套餐ID
     */
    @ApiModelProperty("下午茶套餐ID")
    private String packageId;

    public Integer getReservationCategory() {
        return reservationCategory;
    }

    public void setReservationCategory(Integer reservationCategory) {
        this.reservationCategory = reservationCategory;
    }

    public String getPackageId() {
        return packageId;
    }

    public void setPackageId(String packageId) {
        this.packageId = packageId;
    }
}