package com.jd.mallcoo.custom.mp.contract.dto.xinghe;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.enums.CommonEnum;
import com.jd.mallcoo.custom.common.enums.xinghe.BindSourceEnum;
import com.jd.mallcoo.custom.common.enums.xinghe.UnBindTypeEnum;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-11-21
 */
public class BindCarDto {
    /**
     * id
     */
    @JsonProperty("Id")
    private long id;
    /**
     * 商场名称
     */
    @JsonProperty("MallName")
    private  String mallName;
    /**
     * mallId
     */
    @JsonProperty("MallID")
    private Long mallid;
    /**
     * 集团ID
     */
    @JsonProperty("GroupId")
    private long groupId;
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
    /**
     * 用户id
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
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime bindTime;
    /**
     * 是否绑定
     */
    @JsonProperty("IsBind")
    private  boolean hasBind;
    /**
     * 解绑时间
     */
    @JsonProperty("UnBindTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime unBindTime;

    /**
     * 解绑商场
     */
    @JsonProperty("UnBindMallId")
    private long UnBindMallId;

    /**
     *解绑方式
     * 1.定制后台解绑
     * 2.定制用户自行解绑
     * 3.标准
     */
    @JsonProperty("UnBindType")
    private  Integer unBindType;

    /**
     *解绑方式
     * 1.定制后台解绑
     * 2.定制用户自行解绑
     * 3.标准
     */
    @JsonProperty("UnBindTypeName")
    private  String unBindTypeName;
    /**
     * 解绑备注
     */
    @JsonProperty("UnBindRemarks")
    private  String  unBindRemarks;

    /**
     * 来源
     * 1.初始化数据
     * 2.标准绑定
     * 3.定制
     * 4.标准解绑
     *
     */
    @JsonProperty("Source")
    private  Integer source;
    /**
     * 来源
     */
    @JsonProperty("SourceName")
    private String sourceName;

    //region 后台操作才有的数据
    /**
     * 绑定操作人
     */
    @JsonProperty("BindOperatorId")
    private long bindOperatorId;

    /**
     * 绑定操作人
     */
    @JsonProperty("BindOperator")
    private String bindOperator;

    /**
     * 解绑操作人
     */
    @JsonProperty("UnBindOperatorId")
    private  long unBindOperatorId;

    /**
     *解绑操作人
     */
    @JsonProperty("UnBindOperator")
    private String unBindOperator;
    //endregion

    public String getSourceName() {
        if(this.source!=null){
            var enumInfo= CommonEnum.getEnumNoThrow(this.source, BindSourceEnum.class);
            if(enumInfo!=null){
                return enumInfo.getDesc();
            }
        }
        return "";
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

    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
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
        return UnBindMallId;
    }

    public void setUnBindMallId(long unBindMallId) {
        UnBindMallId = unBindMallId;
    }

    public Integer getUnBindType() {
        return unBindType;
    }

    public void setUnBindType(Integer unBindType) {
        this.unBindType = unBindType;
    }

    public String getUnBindTypeName() {
        return this.unBindType==null?"":CommonEnum.getEnum(this.unBindType,UnBindTypeEnum.class).getDesc();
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
