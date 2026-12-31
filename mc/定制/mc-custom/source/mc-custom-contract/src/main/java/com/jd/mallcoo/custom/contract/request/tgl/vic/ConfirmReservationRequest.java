package com.jd.mallcoo.custom.contract.request.tgl.vic;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.time.LocalDate;
import java.time.LocalTime;

/**
 * 确认预约请求
 * 用于用户确认VIC预约的请求参数，包含预约日期、人数、场次等信息
 * @author system
 * @date 2025/10/16
 */
public class ConfirmReservationRequest extends BaseUserIdRequest {

    /**
     * 预约日期
     * 格式：yyyy-MM-dd
     */
    @ApiModelProperty(value = "预约日期", required = true)
    @NotNull(message = "预约日期不能为空")
    @JsonFormat(pattern = "yyyy-MM-dd")
    private LocalDate reservationDate;

    /**
     * 预约人数
     * 最少1人
     */
    @ApiModelProperty(value = "预约人数", required = true)
    @NotNull(message = "预约人数不能为空")
    @Min(value = 1, message = "预约人数至少为1")
    private Integer personCount;

    /**
     * 预约场次时间
     * 格式：HH:mm
     */
    @ApiModelProperty(value = "预约场次", required = true)
    @NotNull(message = "预约场次不能为空")
    @JsonFormat(pattern = "HH:mm")
    private LocalTime reservationSession;

    /**
     * 是否预约下午茶
     * true：预约下午茶，false：不预约下午茶
     */
    @ApiModelProperty(value = "是否预约下午茶", required = true)
    @NotNull(message = "是否预约下午茶不能为空")
    private Boolean hasAfternoonTea;

    /**
     * 下午茶套餐ID
     * 当hasAfternoonTea为true时必填
     */
    @ApiModelProperty(value = "下午茶套餐ID")
    private String afternoonTeaPackageId;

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
     * 获取预约场次时间
     * @return 预约场次时间
     */
    public LocalTime getReservationSession() {
        return reservationSession;
    }

    /**
     * 设置预约场次时间
     * @param reservationSession 预约场次时间
     */
    public void setReservationSession(LocalTime reservationSession) {
        this.reservationSession = reservationSession;
    }

    /**
     * 获取是否预约下午茶
     * @return 是否预约下午茶
     */
    public Boolean getHasAfternoonTea() {
        return hasAfternoonTea;
    }

    /**
     * 设置是否预约下午茶
     * @param hasAfternoonTea 是否预约下午茶
     */
    public void setHasAfternoonTea(Boolean hasAfternoonTea) {
        this.hasAfternoonTea = hasAfternoonTea;
    }

    /**
     * 获取下午茶套餐ID
     * @return 下午茶套餐ID
     */
    public String getAfternoonTeaPackageId() {
        return afternoonTeaPackageId;
    }

    /**
     * 设置下午茶套餐ID
     * @param afternoonTeaPackageId 下午茶套餐ID
     */
    public void setAfternoonTeaPackageId(String afternoonTeaPackageId) {
        this.afternoonTeaPackageId = afternoonTeaPackageId;
    }
}