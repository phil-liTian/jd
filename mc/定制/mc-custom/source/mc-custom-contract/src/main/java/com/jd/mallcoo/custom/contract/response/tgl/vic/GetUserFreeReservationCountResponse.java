package com.jd.mallcoo.custom.contract.response.tgl.vic;

import io.swagger.annotations.ApiModelProperty;

/**
 * 查询用户免费预约次数响应
 * 返回用户的免费预约次数、下午茶次数以及积分信息
 * @author system
 * @date 2025/10/16
 */
public class GetUserFreeReservationCountResponse {

    /**
     * 免费预约次数
     * 用户剩余的免费VIC预约次数
     */
    @ApiModelProperty(value = "免费预约次数")
    private Integer freeReservationCount;

    /**
     * 超出扣积分数
     * 当免费次数用完后，每次预约需要扣除的积分数
     */
    @ApiModelProperty(value = "超出扣积分数")
    private Integer exceedReservationPoints;

    /**
     * 下午茶免费次数
     * 用户剩余的免费下午茶次数
     */
    @ApiModelProperty(value = "下午茶免费次数")
    private Integer freeAfternoonTeaCount;

    /**
     * 当前可用积分
     * 用户当前账户的可用积分余额
     */
    @ApiModelProperty(value = "当前可用积分")
    private double currentAvailablePoints;

    /**
     * 获取免费预约次数
     * @return 免费预约次数
     */
    public Integer getFreeReservationCount() {
        return freeReservationCount;
    }

    /**
     * 设置免费预约次数
     * @param freeReservationCount 免费预约次数
     */
    public void setFreeReservationCount(Integer freeReservationCount) {
        this.freeReservationCount = freeReservationCount;
    }

    /**
     * 获取超出扣积分数
     * @return 超出扣积分数
     */
    public Integer getExceedReservationPoints() {
        return exceedReservationPoints;
    }

    /**
     * 设置超出扣积分数
     * @param exceedReservationPoints 超出扣积分数
     */
    public void setExceedReservationPoints(Integer exceedReservationPoints) {
        this.exceedReservationPoints = exceedReservationPoints;
    }

    /**
     * 获取下午茶免费次数
     * @return 下午茶免费次数
     */
    public Integer getFreeAfternoonTeaCount() {
        return freeAfternoonTeaCount;
    }

    /**
     * 设置下午茶免费次数
     * @param freeAfternoonTeaCount 下午茶免费次数
     */
    public void setFreeAfternoonTeaCount(Integer freeAfternoonTeaCount) {
        this.freeAfternoonTeaCount = freeAfternoonTeaCount;
    }

    /**
     * 获取当前可用积分
     * @return 当前可用积分
     */
    public double getCurrentAvailablePoints() {
        return currentAvailablePoints;
    }

    /**
     * 设置当前可用积分
     * @param currentAvailablePoints 当前可用积分
     */
    public void setCurrentAvailablePoints(double currentAvailablePoints) {
        this.currentAvailablePoints = currentAvailablePoints;
    }
}