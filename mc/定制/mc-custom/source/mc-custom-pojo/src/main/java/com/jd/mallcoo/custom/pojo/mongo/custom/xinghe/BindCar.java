package com.jd.mallcoo.custom.pojo.mongo.custom.xinghe;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-11-19
 */
@Document(collection = "XingHeBindCar")
public class BindCar extends BaseIDEntity {
    /**
     * 集团ID
     */
    @Field("GroupId")
    private long groupId;
    /**
     * 商场名称
     */
    @Field("MallName")
    private  String mallName;
    /**
     * 车牌号
     */
    @Field("PlateNo")
    private String plateNo;
    /**
     * 车牌输入类别  0  标准， 1  港澳台支持
     */
    @Field("CarInputType")
    private  Integer carInputType;
    /**
     * 用户id
     */
    @Field("UserId")
    private long userId;
    /**
     * 用户名称
     */
    @Field("UserName")
    private String userName;
    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;
    /**
     * 绑定时间
     */
    @Field("BindTime")
    private LocalDateTime bindTime;
    /**
     * 绑定调用标准的日志
     */
    @Field("BindLog")
    private  String  bindLog;
    /**
     * 是否绑定
     */
    @Field("IsBind")
    private  boolean hasBind;
    /**
     * 解绑时间
     */
    @Field("UnBindTime")
    private LocalDateTime unBindTime;

    /**
     * 解绑商场
     */
    @Field("UnBindMallId")
    private long UnBindMallId;

    /**
     *解绑方式
     * 1.定制后台解绑
     * 2.定制用户自行解绑
     * 3.标准
     * 4.他人解绑
     */
    @Field("UnBindType")
    private  Integer unBindType;
    /**
     * 解绑备注
     */
    @Field("UnBindRemarks")
    private  String  unBindRemarks;

    /**
     * 解绑调用标准的日志
     */
    @Field("UnBindLog")
    private  String  unBindLog;

    /**
     * 来源
     * 1.初始化数据
     * 2.标准绑定
     * 3.定制
     * 4.标准解绑
     * 5.定制后台
     */
    @Field("Source")
    private  Integer source;

    //region 后台操作才有的数据
    /**
     * 绑定操作人
     */
    @Field("BindOperatorId")
    private long bindOperatorId;

    /**
     * 绑定操作人
     */
    @Field("BindOperator")
    private String bindOperator;

    /**
     * 解绑操作人
     */
    @Field("UnBindOperatorId")
    private  long unBindOperatorId;

    /**
     *解绑操作人
     */
    @Field("UnBindOperator")
    private String unBindOperator;
    //endregion

    public String getBindLog() {
        return bindLog;
    }

    public void setBindLog(String bindLog) {
        this.bindLog = bindLog;
    }

    public String getUnBindLog() {
        return unBindLog;
    }

    public void setUnBindLog(String unBindLog) {
        this.unBindLog = unBindLog;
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

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public long getUnBindMallId() {
        return UnBindMallId;
    }

    public void setUnBindMallId(long unBindMallId) {
        UnBindMallId = unBindMallId;
    }

    public long getGroupId() {
        return groupId;
    }

    public void setGroupId(long groupId) {
        this.groupId = groupId;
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
}
