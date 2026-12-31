package com.jd.mallcoo.custom.mp.contract.request.taikoo.vic;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 增加用户免费预约次数请求
 */
@ApiModel("增加用户免费预约次数请求")
public class AddUserFreeReservationCountRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "用户手机号", required = false)
    private String mobile;

    @ApiModelProperty("临时预约免费次数")
    private Integer temporaryReservationFreeCount = 0;

    @ApiModelProperty("提前预约免费次数")
    private Integer advanceReservationFreeCount = 0;

    @ApiModelProperty("免费下午茶次数")
    private Integer freeAfternoonTeaCount = 0;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getTemporaryReservationFreeCount() {
        return temporaryReservationFreeCount;
    }

    public void setTemporaryReservationFreeCount(Integer temporaryReservationFreeCount) {
        this.temporaryReservationFreeCount = temporaryReservationFreeCount;
    }

    public Integer getAdvanceReservationFreeCount() {
        return advanceReservationFreeCount;
    }

    public void setAdvanceReservationFreeCount(Integer advanceReservationFreeCount) {
        this.advanceReservationFreeCount = advanceReservationFreeCount;
    }

    public Integer getFreeAfternoonTeaCount() {
        return freeAfternoonTeaCount;
    }

    public void setFreeAfternoonTeaCount(Integer freeAfternoonTeaCount) {
        this.freeAfternoonTeaCount = freeAfternoonTeaCount;
    }
}