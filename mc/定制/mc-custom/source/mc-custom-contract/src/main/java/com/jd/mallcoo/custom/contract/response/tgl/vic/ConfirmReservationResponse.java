package com.jd.mallcoo.custom.contract.response.tgl.vic;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDate;
import java.time.LocalTime;

/**
 * 确认预约响应
 * 返回预约成功后的详细信息，包含预约单号、预约详情和消耗积分等
 * @author system
 * @date 2025/10/16
 */
public class ConfirmReservationResponse {

    /**
     * 预约单号
     * 系统生成的唯一预约编号，用于后续查询和管理
     */
    @ApiModelProperty(value = "预约单号")
    private String reservationNo;

    /**
     * 预约日期
     * 格式：yyyy-MM-dd
     */
    @ApiModelProperty(value = "预约时间")
    @JsonFormat(pattern = "yyyy-MM-dd")
    private LocalDate reservationDate;

    /**
     * 预约人数
     */
    @ApiModelProperty(value = "预约人数")
    private Integer personCount;

    /**
     * 预约场次时间
     * 格式：HH:mm
     */
    @ApiModelProperty(value = "预约场次")
    @JsonFormat(pattern = "HH:mm")
    private LocalTime reservationSession;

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
    private AfternoonTeaPackageInfo afternoonTeaPackage;

    /**
     * 消耗积分
     * 本次预约实际消耗的积分数量
     */
    @ApiModelProperty(value = "消耗积分")
    private Integer consumedPoints;

    /**
     * 下午茶套餐信息内部类
     * 包含套餐的详细信息
     */
    public static class AfternoonTeaPackageInfo {
        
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
     * 获取预约单号
     * @return 预约单号
     */
    public String getReservationNo() {
        return reservationNo;
    }

    /**
     * 设置预约单号
     * @param reservationNo 预约单号
     */
    public void setReservationNo(String reservationNo) {
        this.reservationNo = reservationNo;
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
     * 获取下午茶套餐信息
     * @return 下午茶套餐信息
     */
    public AfternoonTeaPackageInfo getAfternoonTeaPackage() {
        return afternoonTeaPackage;
    }

    /**
     * 设置下午茶套餐信息
     * @param afternoonTeaPackage 下午茶套餐信息
     */
    public void setAfternoonTeaPackage(AfternoonTeaPackageInfo afternoonTeaPackage) {
        this.afternoonTeaPackage = afternoonTeaPackage;
    }

    /**
     * 获取消耗积分
     * @return 消耗积分
     */
    public Integer getConsumedPoints() {
        return consumedPoints;
    }

    /**
     * 设置消耗积分
     * @param consumedPoints 消耗积分
     */
    public void setConsumedPoints(Integer consumedPoints) {
        this.consumedPoints = consumedPoints;
    }
}