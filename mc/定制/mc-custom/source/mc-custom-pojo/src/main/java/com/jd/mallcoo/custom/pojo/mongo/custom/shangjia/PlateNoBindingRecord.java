package com.jd.mallcoo.custom.pojo.mongo.custom.shangjia;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 车牌绑定记录
 */
@Document(collection = "ParkPlateNoBindingRecord")
public class PlateNoBindingRecord extends BaseIDEntity {

    /**
     * 记录编号
     */
    @Field(value = "RecordNo")
    private String recordNo;

    /**
     * 用户id
     */
    @Field(value = "UserId")
    private long userId;
    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;

    /**
     * 姓名
     */
    @Field(value = "UserName")
    private String userName;

    /**
     * 车牌号
     */
    @Field(value = "PlateNo")
    private String plateNo;

    /**
     * 车牌号类型： 1:普通车牌（可用户自行解绑）; 2:至尊会员车牌（只能 管理员解绑/系统自动解绑);
     */
    @Field(value = "Type")
    private Integer type;

    /**
     * 绑定时间
     */
    @Field(value = "BindingTime")
    private LocalDateTime bindingTime;

    /**
     * 绑定状态: 1:正常 2:已解绑
     */
    @Field(value = "BindingStatus")
    private Integer bindingStatus;

    /**
     * 解绑时间
     */
    @Field(value = "UnbindingTime")
    private LocalDateTime unbindingTime;

    /**
     * 解绑方式: 1:用户自行解绑;  2:管理员后台解绑; 3:系统自动解绑
     */
    @Field(value = "UnbindingType")
    private Integer unbindingType;

    /**
     * 解绑操作管理员
     */
    @Field("UpdatorID")
    private long updatorId;

    /**
     * 解绑操作管理员
     */
    @Field("Updator")
    private String updator;

    //region 新增，会员信息
    /**
     * 会员卡号
     */
    @Field(value = "CardNo")
    private String cardNo;

    @Field("CardTitle")
    private String cardTitle;

    @Field("CardTypeID")
    private Integer cardTypeID;

    @Field("CardLevel")
    private Integer cardLevel;

    /**
     * 是否已同步至用户中心
     */
    @Field("HasSync")
    private Boolean hasSync;

    //endregion

    //region 增 解绑备注 证件及备注
    @Field("CertificateImage")
    private String certificateImage;

    @Field("Remark")
    private String remark;
    //endregion


    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getPlateNo() {
        return plateNo;
    }

    public void setPlateNo(String plateNo) {
        this.plateNo = plateNo;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public LocalDateTime getBindingTime() {
        return bindingTime;
    }

    public void setBindingTime(LocalDateTime bindingTime) {
        this.bindingTime = bindingTime;
    }

    public Integer getBindingStatus() {
        return bindingStatus;
    }

    public void setBindingStatus(Integer bindingStatus) {
        this.bindingStatus = bindingStatus;
    }

    public LocalDateTime getUnbindingTime() {
        return unbindingTime;
    }

    public void setUnbindingTime(LocalDateTime unbindingTime) {
        this.unbindingTime = unbindingTime;
    }

    public Integer getUnbindingType() {
        return unbindingType;
    }

    public void setUnbindingType(Integer unbindingType) {
        this.unbindingType = unbindingType;
    }

    public long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(long updatorId) {
        this.updatorId = updatorId;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public Boolean getHasSync() {
        return hasSync;
    }

    public void setHasSync(Boolean hasSync) {
        this.hasSync = hasSync;
    }

    public String getCertificateImage() {
        return certificateImage;
    }

    public void setCertificateImage(String certificateImage) {
        this.certificateImage = certificateImage;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
