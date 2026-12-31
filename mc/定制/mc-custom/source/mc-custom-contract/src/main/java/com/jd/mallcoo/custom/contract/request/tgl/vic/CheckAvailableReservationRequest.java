package com.jd.mallcoo.custom.contract.request.tgl.vic;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.time.LocalDate;

/**
 * 查询是否可预约请求
 * @author system
 * @date 2025/10/16
 */
public class CheckAvailableReservationRequest extends BaseUserIdRequest {

    /**
     * 预约人数，必须大于等于1
     */
    @ApiModelProperty(value = "预约人数", required = true)
    @NotNull(message = "预约人数不能为空")
    @Min(value = 1, message = "预约人数至少为1")
    private Integer personCount;

    /**
     * 预约日期，格式：yyyy-MM-dd
     */
    @ApiModelProperty(value = "预约日期", required = true)
    @NotNull(message = "预约日期不能为空")
    @JsonFormat(pattern = "yyyy-MM-dd")
    private LocalDate reservationDate;

    /**
     * 查询所有场次还是可用场次
     */
    @ApiModelProperty(value = "是否查询所有场次", required = false)
    private Boolean allSessions;

    public Boolean getAllSessions() {
        return allSessions;
    }

    public void setAllSessions(Boolean allSessions) {
        this.allSessions = allSessions;
    }

    /**
     * 获取预约人数
     * @return 预约人数
     */
    public Integer getPersonCount() {
        return personCount;
    }

    /**
     * 设置预约人数
     * @param personCount 预约人数
     */
    public void setPersonCount(Integer personCount) {
        this.personCount = personCount;
    }

    /**
     * 获取预约日期
     * @return 预约日期
     */
    public LocalDate getReservationDate() {
        return reservationDate;
    }

    /**
     * 设置预约日期
     * @param reservationDate 预约日期
     */
    public void setReservationDate(LocalDate reservationDate) {
        this.reservationDate = reservationDate;
    }
}