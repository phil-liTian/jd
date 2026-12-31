package com.jd.mallcoo.custom.mp.contract.dto.xtd.bindCar;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import retrofit2.http.Field;

import java.time.LocalDateTime;

/**
 * 新天地 - 车牌绑定数据传输对象
 * @author liuxiaoqing45
 * @date 2024-11-19
 */
public class BindCarDto {
    
    /**
     * 主键ID
     */
    @JsonProperty("Id")
    private long id;
    
    /**
     * 集团ID
     */
    @JsonProperty("GroupId")
    private long groupId;

    /**
     * 商场名称
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 商场名称
     */
    @JsonProperty("MallName")
    private String mallName;
    
    /**
     * 车牌号
     */
    @JsonProperty("PlateNo")
    private String plateNo;
    
    /**
     * 车辆录入类型
     */
    @JsonProperty("CarInputType")
    private Integer carInputType;
    
    /**
     * 用户ID
     */
    @JsonProperty("UserId")
    private long userId;
    
    /**
     * 用户名称
     */
    @JsonProperty("UserName")
    private String userName;
    
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;
    
    /**
     * 绑定时间
     */
    @JsonProperty("BindTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime bindTime;
    
    /**
     * 是否已绑定
     */
    @JsonProperty("IsBind")
    private boolean hasBind;
    
    /**
     * 解绑时间
     */
    @JsonProperty("UnBindTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime unBindTime;
    
    /**
     * 解绑商场ID
     */
    @JsonProperty("UnBindMallId")
    private long unBindMallId;
    
    /**
     * 解绑类型
     */
    @JsonProperty("UnBindType")
    private Integer unBindType;
    
    /**
     * 解绑备注
     */
    @JsonProperty("UnBindRemarks")
    private String unBindRemarks;

    /**
     * 来源
     */
    @JsonProperty("Source")
    private Integer source;
    
    /**
     * 绑定操作员ID
     */
    @JsonProperty("BindOperatorId")
    private long bindOperatorId;
    
    /**
     * 绑定操作员
     */
    @JsonProperty("BindOperator")
    private String bindOperator;
    
    /**
     * 解绑操作员ID
     */
    @JsonProperty("UnBindOperatorId")
    private long unBindOperatorId;
    
    /**
     * 解绑操作员
     */
    @JsonProperty("UnBindOperator")
    private String unBindOperator;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getGroupId() {
        return groupId;
    }

    public void setGroupId(long groupId) {
        this.groupId = groupId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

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

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public LocalDateTime getBindTime() {
        return bindTime;
    }

    public void setBindTime(LocalDateTime bindTime) {
        this.bindTime = bindTime;
    }

    public boolean isHasBind() {
        return hasBind;
    }

    public void setHasBind(boolean hasBind) {
        this.hasBind = hasBind;
    }

    public LocalDateTime getUnBindTime() {
        return unBindTime;
    }

    public void setUnBindTime(LocalDateTime unBindTime) {
        this.unBindTime = unBindTime;
    }

    public long getUnBindMallId() {
        return unBindMallId;
    }

    public void setUnBindMallId(long unBindMallId) {
        this.unBindMallId = unBindMallId;
    }

    public Integer getUnBindType() {
        return unBindType;
    }

    public void setUnBindType(Integer unBindType) {
        this.unBindType = unBindType;
    }

    public String getUnBindRemarks() {
        return unBindRemarks;
    }

    public void setUnBindRemarks(String unBindRemarks) {
        this.unBindRemarks = unBindRemarks;
    }

    public Integer getSource() {
        return source;
    }

    public void setSource(Integer source) {
        this.source = source;
    }

    public long getBindOperatorId() {
        return bindOperatorId;
    }

    public void setBindOperatorId(long bindOperatorId) {
        this.bindOperatorId = bindOperatorId;
    }

    public String getBindOperator() {
        return bindOperator;
    }

    public void setBindOperator(String bindOperator) {
        this.bindOperator = bindOperator;
    }

    public long getUnBindOperatorId() {
        return unBindOperatorId;
    }

    public void setUnBindOperatorId(long unBindOperatorId) {
        this.unBindOperatorId = unBindOperatorId;
    }

    public String getUnBindOperator() {
        return unBindOperator;
    }

    public void setUnBindOperator(String unBindOperator) {
        this.unBindOperator = unBindOperator;
    }
}