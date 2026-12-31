package com.jd.mallcoo.custom.contract.dto.xinghe;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-11-21
 */
public class BindCarDto {
    /**
     * 当前商场绑定项目
     */
    @JsonProperty("MallPlateNo")
    private List<PlateNoInfo> mallPlateNo;
    /**
     * 当前
     */
    @JsonProperty("GroupPlateNo")
    private List<PlateNoInfo> groupPlateNo;

    /**
     *当前项目可绑定车牌的总数
     */
    @JsonProperty("BindCarTotalByMall")
    private  int bindCarTotalByMall;

    /**
     * 当前商城已绑定车牌数
     */
    @JsonProperty("BindCarCountByMall")
    private int bindCarCountByMall;

    /**
     *当前集团可绑定车牌的总数
     */
    @JsonProperty("BindCarTotalByGroup")
    private  int bindCarTotalByGroup;
    /**
     * 当前项目已绑定车牌数
     */
    @JsonProperty("BindCarCountByGroup")
    private int bindCarCountByGroup;

    /**
     * 当月剩余绑定次数
     */
    @JsonProperty("SurplusTimesOfMonthByGroup")
    private Integer surplusTimesOfMonthByGroup;


    /**
     * 当月剩余绑定次数
     */
    @JsonProperty("SurplusTimesOfMonthByMall")
    private Integer surplusTimesOfMonthByMall;

    /**
     * 月绑定上线
     */
    @JsonProperty(value = "MonthNumberLimitedByGroup")
    private Integer monthNumberLimitedByGroup;

    /**
     * 月绑定上线
     */
    @JsonProperty(value = "MonthNumberLimitedByMall")
    private Integer monthNumberLimitedByMall;

    public Integer getMonthNumberLimitedByGroup() {
        return monthNumberLimitedByGroup;
    }

    public void setMonthNumberLimitedByGroup(Integer monthNumberLimitedByGroup) {
        this.monthNumberLimitedByGroup = monthNumberLimitedByGroup;
    }

    public Integer getMonthNumberLimitedByMall() {
        return monthNumberLimitedByMall;
    }

    public void setMonthNumberLimitedByMall(Integer monthNumberLimitedByMall) {
        this.monthNumberLimitedByMall = monthNumberLimitedByMall;
    }

    public Integer getSurplusTimesOfMonthByGroup() {
        return surplusTimesOfMonthByGroup;
    }

    public void setSurplusTimesOfMonthByGroup(Integer surplusTimesOfMonthByGroup) {
        this.surplusTimesOfMonthByGroup = surplusTimesOfMonthByGroup;
    }

    public Integer getSurplusTimesOfMonthByMall() {
        return surplusTimesOfMonthByMall;
    }

    public void setSurplusTimesOfMonthByMall(Integer surplusTimesOfMonthByMall) {
        this.surplusTimesOfMonthByMall = surplusTimesOfMonthByMall;
    }

    public int getBindCarCountByMall() {
        return bindCarCountByMall;
    }

    public void setBindCarCountByMall(int bindCarCountByMall) {
        this.bindCarCountByMall = bindCarCountByMall;
    }

    public int getBindCarCountByGroup() {
        return bindCarCountByGroup;
    }

    public void setBindCarCountByGroup(int bindCarCountByGroup) {
        this.bindCarCountByGroup = bindCarCountByGroup;
    }

    public List<PlateNoInfo> getMallPlateNo() {
        return mallPlateNo;
    }

    public void setMallPlateNo(List<PlateNoInfo> mallPlateNo) {
        this.mallPlateNo = mallPlateNo;
    }

    public List<PlateNoInfo> getGroupPlateNo() {
        return groupPlateNo;
    }

    public void setGroupPlateNo(List<PlateNoInfo> groupPlateNo) {
        this.groupPlateNo = groupPlateNo;
    }

    public int getBindCarTotalByMall() {
        return bindCarTotalByMall;
    }

    public void setBindCarTotalByMall(int bindCarTotalByMall) {
        this.bindCarTotalByMall = bindCarTotalByMall;
    }

    public int getBindCarTotalByGroup() {
        return bindCarTotalByGroup;
    }

    public void setBindCarTotalByGroup(int bindCarTotalByGroup) {
        this.bindCarTotalByGroup = bindCarTotalByGroup;
    }

    public static  class  PlateNoInfo{
        /**
         * 车牌号
         */
        @JsonProperty("PlateNo")
        private String plateNo;
        /**
         * 车牌输入类别  0  标准， 1  港澳台支持
         */
        @JsonProperty("CarInputType")
        private  Integer carInputType;

        public String getPlateNo() {
            return plateNo;
        }

        public void setPlateNo(String plateNo) {
            this.plateNo = plateNo;
        }

        public Integer getCarInputType() {
            return carInputType;
        }

        public void setCarInputType(Integer carInputType) {
            this.carInputType = carInputType;
        }
    }
}
