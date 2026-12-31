package com.jd.mallcoo.custom.contract.response.tgl.vic;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;

/**
 * 预约详情响应
 * 返回指定预约记录的完整详细信息，包含预约状态、时间节点、套餐信息等
 *
 * @author system
 * @date 2025/10/16
 */
public class GetReservationDetailModel {

    /**
     * 预约记录ID
     */
    @ApiModelProperty(value = "预约记录ID", required = true, example = "123456")
    private Long reservationId;

    /**
     * 预约单号
     * 系统生成的唯一预约编号
     */
    @ApiModelProperty(value = "预约单号")
    private String reservationNo;

    /**
     * 预约状态
     * 1：待使用，2：已使用，3：已取消，4：已过期等
     */
    @ApiModelProperty(value = "预约状态")
    private Integer status;

    /**
     * 预约状态描述
     * 对应预约状态的中文描述
     */
    @ApiModelProperty(value = "预约状态描述")
    private String statusDesc;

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
    private AfternoonTeaPackageInfo afternoonTeaPackage;

    /**
     * 下单时间
     * 用户确认预约的时间，格式：yyyy-MM-dd HH:mm:ss
     */
    @ApiModelProperty(value = "下单时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime reservationTime;

    /**
     * 取消返还积分或免费次数的时间
     * 预约取消后积分或免费次数返还的时间，格式：yyyy-MM-dd HH:mm:ss
     */
    @ApiModelProperty(value = "取消返还积分或免费次数的时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime cancelReturnTime;

    /**
     * 下午茶扣减权益可返回时间(取消预约后在该时间之前可返还)
     */
    @ApiModelProperty(value = "下午茶扣减权益可返回时间(取消预约后在该时间之前可返还)")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime teaReturnTime;

    /**
     * 入场时间
     * 用户实际入场的时间，格式：yyyy-MM-dd HH:mm:ss
     */
    @ApiModelProperty(value = "入场时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime entryTime;

    /**
     * 出场时间
     * 用户实际离场的时间，格式：yyyy-MM-dd HH:mm:ss
     */
    @ApiModelProperty(value = "出场时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime leaveTime;

    /**
     * 消耗积分
     * 本次预约实际消耗的积分数量
     */
    @ApiModelProperty(value = "消耗积分")
    private Integer consumedPoints;

    @ApiModelProperty(value = "更新时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime updateTime;

    /**
     * 预约说明
     */
    @ApiModelProperty(value = "预约说明")
    private String reservationDesc;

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
         *
         * @return 套餐ID
         */
        public String getPackageId() {
            return packageId;
        }

        /**
         * 设置套餐ID
         *
         * @param packageId 套餐ID
         */
        public void setPackageId(String packageId) {
            this.packageId = packageId;
        }

        /**
         * 获取套餐名称
         *
         * @return 套餐名称
         */
        public String getPackageName() {
            return packageName;
        }

        /**
         * 设置套餐名称
         *
         * @param packageName 套餐名称
         */
        public void setPackageName(String packageName) {
            this.packageName = packageName;
        }

        /**
         * 获取套餐描述
         *
         * @return 套餐描述
         */
        public String getPackageDescription() {
            return packageDescription;
        }

        /**
         * 设置套餐描述
         *
         * @param packageDescription 套餐描述
         */
        public void setPackageDescription(String packageDescription) {
            this.packageDescription = packageDescription;
        }

        /**
         * 获取套餐图片URL
         *
         * @return 套餐图片URL
         */
        public String getPackageImage() {
            return packageImage;
        }

        /**
         * 设置套餐图片URL
         *
         * @param packageImage 套餐图片URL
         */
        public void setPackageImage(String packageImage) {
            this.packageImage = packageImage;
        }
    }

    /**
     * 获取预约单号
     *
     * @return 预约单号
     */
    public String getReservationNo() {
        return reservationNo;
    }

    /**
     * 设置预约单号
     *
     * @param reservationNo 预约单号
     */
    public void setReservationNo(String reservationNo) {
        this.reservationNo = reservationNo;
    }

    /**
     * 获取预约状态
     *
     * @return 预约状态
     */
    public Integer getStatus() {
        return status;
    }

    /**
     * 设置预约状态
     *
     * @param status 预约状态
     */
    public void setStatus(Integer status) {
        this.status = status;
    }

    /**
     * 获取预约状态描述
     *
     * @return 预约状态描述
     */
    public String getStatusDesc() {
        // 预约状态（1:待使用, 2:使用中, 3:已使用, 4:已取消, 5:已过期, 6:预约失败）
        switch (status) {
            case 1:
                return "待使用";
            case 2:
                return "使用中";
            case 3:
                return "已使用";
            case 4:
                return "已取消";
            case 5:
                return "已过期";
        }
        return "";
    }

    /**
     * 设置预约状态描述
     *
     * @param statusDesc 预约状态描述
     */
    public void setStatusDesc(String statusDesc) {
        this.statusDesc = statusDesc;
    }

    /**
     * 获取预约日期
     *
     * @return 预约日期
     */
    public LocalDate getReservationDate() {
        return reservationDate;
    }

    /**
     * 设置预约日期
     *
     * @param reservationDate 预约日期
     */
    public void setReservationDate(LocalDate reservationDate) {
        this.reservationDate = reservationDate;
    }

    /**
     * 获取预约场次时间
     *
     * @return 预约场次时间
     */
    public LocalTime getReservationSession() {
        return reservationSession;
    }

    /**
     * 设置预约场次时间
     *
     * @param reservationSession 预约场次时间
     */
    public void setReservationSession(LocalTime reservationSession) {
        this.reservationSession = reservationSession;
    }

    /**
     * 获取预约人数
     *
     * @return 预约人数
     */
    public Integer getPersonCount() {
        return personCount;
    }

    /**
     * 设置预约人数
     *
     * @param personCount 预约人数
     */
    public void setPersonCount(Integer personCount) {
        this.personCount = personCount;
    }

    /**
     * 获取是否预约下午茶
     *
     * @return 是否预约下午茶
     */
    public Boolean getHasAfternoonTea() {
        return hasAfternoonTea;
    }

    /**
     * 设置是否预约下午茶
     *
     * @param hasAfternoonTea 是否预约下午茶
     */
    public void setHasAfternoonTea(Boolean hasAfternoonTea) {
        this.hasAfternoonTea = hasAfternoonTea;
    }

    /**
     * 获取下午茶套餐信息
     *
     * @return 下午茶套餐信息
     */
    public AfternoonTeaPackageInfo getAfternoonTeaPackage() {
        return afternoonTeaPackage;
    }

    /**
     * 设置下午茶套餐信息
     *
     * @param afternoonTeaPackage 下午茶套餐信息
     */
    public void setAfternoonTeaPackage(AfternoonTeaPackageInfo afternoonTeaPackage) {
        this.afternoonTeaPackage = afternoonTeaPackage;
    }

    /**
     * 获取下单时间
     *
     * @return 下单时间
     */
    public LocalDateTime getReservationTime() {
        return reservationTime;
    }

    /**
     * 设置下单时间
     *
     * @param reservationTime 下单时间
     */
    public void setReservationTime(LocalDateTime reservationTime) {
        this.reservationTime = reservationTime;
    }

    /**
     * 获取取消返还积分或免费次数的时间
     *
     * @return 取消返还积分或免费次数的时间
     */
    public LocalDateTime getCancelReturnTime() {
        return cancelReturnTime;
    }

    /**
     * 设置取消返还积分或免费次数的时间
     *
     * @param cancelReturnTime 取消返还积分或免费次数的时间
     */
    public void setCancelReturnTime(LocalDateTime cancelReturnTime) {
        this.cancelReturnTime = cancelReturnTime;
    }

    /**
     * 获取入场时间
     *
     * @return 入场时间
     */
    public LocalDateTime getEntryTime() {
        return entryTime;
    }

    /**
     * 设置入场时间
     *
     * @param entryTime 入场时间
     */
    public void setEntryTime(LocalDateTime entryTime) {
        this.entryTime = entryTime;
    }

    /**
     * 获取出场时间
     *
     * @return 出场时间
     */
    public LocalDateTime getLeaveTime() {
        return leaveTime;
    }

    /**
     * 设置出场时间
     *
     * @param leaveTime 出场时间
     */
    public void setLeaveTime(LocalDateTime leaveTime) {
        this.leaveTime = leaveTime;
    }

    /**
     * 获取消耗积分
     *
     * @return 消耗积分
     */
    public Integer getConsumedPoints() {
        return consumedPoints;
    }

    public String getReservationDatePre() {
        return reservationDatePre;
    }

    public void setReservationDatePre(String reservationDatePre) {
        this.reservationDatePre = reservationDatePre;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    /**
     * 设置消耗积分
     *
     * @param consumedPoints 消耗积分
     */
    public void setConsumedPoints(Integer consumedPoints) {
        this.consumedPoints = consumedPoints;
    }

    public Long getReservationId() {
        return reservationId;
    }

    public void setReservationId(Long reservationId) {
        this.reservationId = reservationId;
    }

    public LocalDateTime getTeaReturnTime() {
        return teaReturnTime;
    }

    public void setTeaReturnTime(LocalDateTime teaReturnTime) {
        this.teaReturnTime = teaReturnTime;
    }

    public String getReservationDesc() {
        return reservationDesc;
    }

    public void setReservationDesc(String reservationDesc) {
        this.reservationDesc = reservationDesc;
    }
}