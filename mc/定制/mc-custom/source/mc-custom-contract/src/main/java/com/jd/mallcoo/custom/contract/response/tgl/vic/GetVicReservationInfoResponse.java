package com.jd.mallcoo.custom.contract.response.tgl.vic;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDate;
import java.time.LocalTime;
import java.util.List;

/**
 * 查询预约信息响应
 * 返回用户的VIC预约信息，包含预约时间、人数、下午茶套餐等详情
 * @author system
 * @date 2025/10/16
 */
public class GetVicReservationInfoResponse {

    /**
     * 预约日期
     * 格式：今天
     */
    @ApiModelProperty(value = "预约时间前缀")
    private String reservationDatePre;

    /**
     * 预约日期
     * 格式：yyyy-MM-dd
     */
    @ApiModelProperty(value = "预约时间")
    @JsonFormat(pattern = "MM月dd日")
    private LocalDate reservationDate;

    /**
     * 预约场次时间
     * 格式：HH:mm
     */
    @ApiModelProperty(value = "预约场次")
    @JsonFormat(pattern = "HH:mm")
    private LocalTime reservationSession;

    /**
     * 预约人数
     */
    @ApiModelProperty(value = "预约人数")
    private Integer personCount;

    /**
     * 是否预约下午茶
     * true：已预约下午茶，false：未预约下午茶
     */
    @ApiModelProperty(value = "是否预约下午茶")
    private Boolean hasAfternoonTea;

    /**
     * 下午茶套餐信息
     * 当hasAfternoonTea为true时返回套餐详情
     */
    @ApiModelProperty(value = "下午茶套餐信息")
    private AfternoonTeaPackageInfoDto afternoonTeaPackage;

    /**
     * 预约说明
     */
    @ApiModelProperty(value = "预约说明")
    private String reservationDesc;

    /**
     * 预约时间（未来几天）
     */
    @ApiModelProperty(value = "预约时间（未来几天）", example = "7")
    private int reservationDays;

    /**
     * 扫码入场距离（米）
     */
    @ApiModelProperty(value = "扫码入场距离（米）")
    private int scanCodeDistance = 2000;

    public int getScanCodeDistance() {
        return scanCodeDistance;
    }

    public void setScanCodeDistance(int scanCodeDistance) {
        this.scanCodeDistance = scanCodeDistance;
    }

    public int getReservationDays() {
        return reservationDays;
    }

    public void setReservationDays(int reservationDays) {
        this.reservationDays = reservationDays;
    }

    public String getReservationDesc() {
        return reservationDesc;
    }

    public void setReservationDesc(String reservationDesc) {
        this.reservationDesc = reservationDesc;
    }

    public String getReservationDatePre() {
        return reservationDatePre;
    }

    public void setReservationDatePre(String reservationDatePre) {
        this.reservationDatePre = reservationDatePre;
    }

    /**
     * 下午茶套餐信息内部类
     * 包含套餐的详细信息
     */
    public static class AfternoonTeaPackageInfoDto {
        
        /**
         * 套餐ID
         */
        @ApiModelProperty(value = "套餐ID")
        private String packageId;

        /**
         * 套餐名称
         */
        @ApiModelProperty(value = "套餐名称")
        private String packageName;

        /**
         * 套餐描述
         */
        @ApiModelProperty(value = "套餐描述")
        private String packageDescription;

        /**
         * 套餐图片URL
         */
        @ApiModelProperty(value = "套餐图片")
        private String packageImage;

        /**
         * 获取套餐ID
         * @return 套餐ID
         */
        public String getPackageId() {
            return packageId;
        }

        /**
         * 设置套餐ID
         * @param packageId 套餐ID
         */
        public void setPackageId(String packageId) {
            this.packageId = packageId;
        }

        /**
         * 获取套餐名称
         * @return 套餐名称
         */
        public String getPackageName() {
            return packageName;
        }

        /**
         * 设置套餐名称
         * @param packageName 套餐名称
         */
        public void setPackageName(String packageName) {
            this.packageName = packageName;
        }

        /**
         * 获取套餐描述
         * @return 套餐描述
         */
        public String getPackageDescription() {
            return packageDescription;
        }

        /**
         * 设置套餐描述
         * @param packageDescription 套餐描述
         */
        public void setPackageDescription(String packageDescription) {
            this.packageDescription = packageDescription;
        }

        /**
         * 获取套餐图片URL
         * @return 套餐图片URL
         */
        public String getPackageImage() {
            return packageImage;
        }

        /**
         * 设置套餐图片URL
         * @param packageImage 套餐图片URL
         */
        public void setPackageImage(String packageImage) {
            this.packageImage = packageImage;
        }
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
     * 获取下午茶套餐信息
     * @return 下午茶套餐信息
     */
    public AfternoonTeaPackageInfoDto getAfternoonTeaPackage() {
        return afternoonTeaPackage;
    }

    /**
     * 设置下午茶套餐信息
     * @param afternoonTeaPackage 下午茶套餐信息
     */
    public void setAfternoonTeaPackage(AfternoonTeaPackageInfoDto afternoonTeaPackage) {
        this.afternoonTeaPackage = afternoonTeaPackage;
    }
}