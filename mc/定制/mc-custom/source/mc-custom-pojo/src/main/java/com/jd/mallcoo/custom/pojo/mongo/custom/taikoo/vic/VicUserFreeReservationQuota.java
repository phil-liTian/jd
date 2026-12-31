package com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.vic;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;

/**
 * 用户免费预约次数表
 * 基于月份维度记录用户各类型的免费预约次数
 */
@Document(collection = "VicUserFreeReservationQuota")
public class VicUserFreeReservationQuota extends BaseMallIdEntity {

    /**
     * 用户ID
     */
    private Long userId;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 统计年月 (格式：YYYY-MM)
     */
    private String yearMonth;

    /**
     * 临时预约免费次数
     */
    private int temporaryReservationFreeCount = 0;

    /**
     * 提前预约免费次数
     */
    private int advanceReservationFreeCount = 0;

    /**
     * 免费下午茶次数
     */
    private int freeAfternoonTeaCount = 0;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getYearMonth() {
        return yearMonth;
    }

    public void setYearMonth(String yearMonth) {
        this.yearMonth = yearMonth;
    }

    public int getTemporaryReservationFreeCount() {
        return temporaryReservationFreeCount;
    }

    public void setTemporaryReservationFreeCount(int temporaryReservationFreeCount) {
        this.temporaryReservationFreeCount = temporaryReservationFreeCount;
    }

    public int getAdvanceReservationFreeCount() {
        return advanceReservationFreeCount;
    }

    public void setAdvanceReservationFreeCount(int advanceReservationFreeCount) {
        this.advanceReservationFreeCount = advanceReservationFreeCount;
    }

    public int getFreeAfternoonTeaCount() {
        return freeAfternoonTeaCount;
    }

    public void setFreeAfternoonTeaCount(int freeAfternoonTeaCount) {
        this.freeAfternoonTeaCount = freeAfternoonTeaCount;
    }
}