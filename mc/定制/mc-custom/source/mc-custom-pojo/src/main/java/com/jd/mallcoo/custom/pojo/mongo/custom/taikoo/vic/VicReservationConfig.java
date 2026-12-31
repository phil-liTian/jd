package com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.CardTypeEntity;
import com.jd.mallcoo.custom.pojo.mongo.common.PostionLot;
import org.springframework.data.mongodb.core.mapping.Document;


import java.time.LocalTime;
import java.util.List;

/**
 * 预约配置表
 */
@Document(collection = "VicReservationConfig")
public class VicReservationConfig extends BaseMallIdEntity {

    /**
     * 人数限制
     */
    private int personLimitCount;

    /**
     * 支持预约的卡级集合
     */
    private List<SupportCardLevel> supportCardLevels;

    /**
     * 预约时间（未来几天）
     */
    private int reservationDays;

    /**
     * 单次预约时长（小时）
     */
    private int reservationDuration;

    /**
     * 预约场次间隔（分钟）
     */
    private int reservationInterval;

    /**
     * 预约开始前多久可以开始进入（分钟）
     */
    private Integer comeInBefore;

    /**
     * 每日可预约开始时段
     */
    private LocalTime dailyReservationStartTime;

    /**
     * 每日可预约结束时段
     */
    private LocalTime dailyReservationEndTime;

    /**
     * 下午茶预约取消截止时间点
     * 表示前一天几点前取消才能退还权益（如18点、19点）
     */
    private LocalTime teaCancellationDeadlineTime;

    /**
     * 桌台图片
     */
    private String tableImage;

    /**
     * 下午茶套餐列表
     */
    private List<VicAfternoonTeaPackage> afternoonTeaPackages;

    /**
     * 下午茶套餐免费次数/月
     */
    private Integer afternoonTeaFreeCount;


    /**
     * 预约说明
     */
    private String reservationDesc;


    /**
     * 扫码入场距离（米）
     */
    private int scanCodeDistance;

    /**
     * Vic场地坐标
     */
    private PostionLot vicLocation;

    /**
     * Vic场地名称
     */
    private String vicName;

    /**
     * Vic场地地址
     */
    private String vicAddress;

    /**
     * 首页图片
     */
    private String homePageImg;

    /**
     * 会员码刷新时间（秒）
     */
    private Integer codeRefreshSecs;



    public static class SupportCardLevel extends CardTypeEntity {
        /**
         * 提前预约免费次数/月
         */
        private int advanceReservationFreeCount;

        /**
         * 超出后需支付积分/次
         */
        private int exceedPointsPerTime;

        /**
         * 临时入场免费次数/月
         */
        private int tempEntryFreeCount;

        /**
         * 超出后提示文案
         */
        private String exceedPromptText;

        public int getAdvanceReservationFreeCount() {
            return advanceReservationFreeCount;
        }

        public void setAdvanceReservationFreeCount(int advanceReservationFreeCount) {
            this.advanceReservationFreeCount = advanceReservationFreeCount;
        }

        public int getExceedPointsPerTime() {
            return exceedPointsPerTime;
        }

        public void setExceedPointsPerTime(int exceedPointsPerTime) {
            this.exceedPointsPerTime = exceedPointsPerTime;
        }

        public int getTempEntryFreeCount() {
            return tempEntryFreeCount;
        }

        public void setTempEntryFreeCount(int tempEntryFreeCount) {
            this.tempEntryFreeCount = tempEntryFreeCount;
        }

        public String getExceedPromptText() {
            return exceedPromptText;
        }

        public void setExceedPromptText(String exceedPromptText) {
            this.exceedPromptText = exceedPromptText;
        }
    }

    /**
     * 下午茶套餐表
     */
    public static class VicAfternoonTeaPackage {

        /**
         * 套餐ID
         */
        private String packageId;

        /**
         * 套餐编码
         */
        private String packageCode;

        /**
         * 套餐名称
         */
        private String packageName;

        /**
         * 套餐描述
         */
        private String packageDescription;

        /**
         * 套餐图片
         */
        private String packageImage;

        /**
         * 下午茶套餐超出抵扣积分
         */
        private Integer exceedDeductPoints = 0;

        /**
         * 套餐状态 (0:禁用, 1:启用)
         */
        private int status = 1;

        public String getPackageId() {
            return packageId;
        }

        public void setPackageId(String packageId) {
            this.packageId = packageId;
        }

        public String getPackageName() {
            return packageName;
        }

        public void setPackageName(String packageName) {
            this.packageName = packageName;
        }

        public String getPackageDescription() {
            return packageDescription;
        }

        public void setPackageDescription(String packageDescription) {
            this.packageDescription = packageDescription;
        }

        public String getPackageImage() {
            return packageImage;
        }

        public void setPackageImage(String packageImage) {
            this.packageImage = packageImage;
        }

        public Integer getExceedDeductPoints() {
            return exceedDeductPoints;
        }

        public void setExceedDeductPoints(Integer exceedDeductPoints) {
            this.exceedDeductPoints = exceedDeductPoints;
        }

        public int getStatus() {
            return status;
        }

        public void setStatus(int status) {
            this.status = status;
        }

        public String getPackageCode() {
            return packageCode;
        }

        public void setPackageCode(String packageCode) {
            this.packageCode = packageCode;
        }
    }

    public List<SupportCardLevel> getSupportCardLevels() {
        return supportCardLevels;
    }

    public void setSupportCardLevels(List<SupportCardLevel> supportCardLevels) {
        this.supportCardLevels = supportCardLevels;
    }

    public int getReservationDays() {
        return reservationDays;
    }

    public void setReservationDays(int reservationDays) {
        this.reservationDays = reservationDays;
    }

    public int getReservationDuration() {
        return reservationDuration;
    }

    public void setReservationDuration(int reservationDuration) {
        this.reservationDuration = reservationDuration;
    }

    public int getReservationInterval() {
        return reservationInterval;
    }

    public void setReservationInterval(int reservationInterval) {
        this.reservationInterval = reservationInterval;
    }

    public LocalTime getDailyReservationStartTime() {
        return dailyReservationStartTime;
    }

    public void setDailyReservationStartTime(LocalTime dailyReservationStartTime) {
        this.dailyReservationStartTime = dailyReservationStartTime;
    }

    public LocalTime getDailyReservationEndTime() {
        return dailyReservationEndTime;
    }

    public void setDailyReservationEndTime(LocalTime dailyReservationEndTime) {
        this.dailyReservationEndTime = dailyReservationEndTime;
    }

    public LocalTime getTeaCancellationDeadlineTime() {
        return teaCancellationDeadlineTime;
    }

    public void setTeaCancellationDeadlineTime(LocalTime teaCancellationDeadlineTime) {
        this.teaCancellationDeadlineTime = teaCancellationDeadlineTime;
    }

    public String getTableImage() {
        return tableImage;
    }

    public void setTableImage(String tableImage) {
        this.tableImage = tableImage;
    }

    public List<VicAfternoonTeaPackage> getAfternoonTeaPackages() {
        return afternoonTeaPackages;
    }

    public void setAfternoonTeaPackages(List<VicAfternoonTeaPackage> afternoonTeaPackages) {
        this.afternoonTeaPackages = afternoonTeaPackages;
    }

    public Integer getAfternoonTeaFreeCount() {
        return afternoonTeaFreeCount;
    }

    public void setAfternoonTeaFreeCount(Integer afternoonTeaFreeCount) {
        this.afternoonTeaFreeCount = afternoonTeaFreeCount;
    }

    public String getReservationDesc() {
        return reservationDesc;
    }

    public void setReservationDesc(String reservationDesc) {
        this.reservationDesc = reservationDesc;
    }

    public int getScanCodeDistance() {
        return scanCodeDistance;
    }

    public void setScanCodeDistance(int scanCodeDistance) {
        this.scanCodeDistance = scanCodeDistance;
    }

    public Integer getComeInBefore() {
        return comeInBefore;
    }

    public void setComeInBefore(Integer comeInBefore) {
        this.comeInBefore = comeInBefore;
    }

    public PostionLot getVicLocation() {
        return vicLocation;
    }

    public void setVicLocation(PostionLot vicLocation) {
        this.vicLocation = vicLocation;
    }

    public String getVicName() {
        return vicName;
    }

    public void setVicName(String vicName) {
        this.vicName = vicName;
    }

    public String getVicAddress() {
        return vicAddress;
    }

    public void setVicAddress(String vicAddress) {
        this.vicAddress = vicAddress;
    }

    public String getHomePageImg() {
        return homePageImg;
    }

    public void setHomePageImg(String homePageImg) {
        this.homePageImg = homePageImg;
    }

    public Integer getCodeRefreshSecs() {
        return codeRefreshSecs;
    }

    public void setCodeRefreshSecs(Integer codeRefreshSecs) {
        this.codeRefreshSecs = codeRefreshSecs;
    }

    public int getPersonLimitCount() {
        return personLimitCount;
    }

    public void setPersonLimitCount(int personLimitCount) {
        this.personLimitCount = personLimitCount;
    }
}