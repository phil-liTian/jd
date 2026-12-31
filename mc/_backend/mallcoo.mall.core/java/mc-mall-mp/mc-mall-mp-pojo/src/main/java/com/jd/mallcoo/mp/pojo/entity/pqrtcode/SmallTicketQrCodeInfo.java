package com.jd.mallcoo.mp.pojo.entity.pqrtcode;

import com.jd.mallcoo.mp.common.entity.IEntity;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 小票二维码详情
 */
@Document(collection = "SmallTicketQrCodeInfo")
public class SmallTicketQrCodeInfo implements IEntity<String> {

    /**
     * 小票二维码详情ID
     */
    public static final String STQCIID = "STQCIID";

    /**
     * 小票二维码详情ID
     */
    @Id
    private String id;

    /**
     * 小票二维码ID
     */
    @Field("STQCID")
    private Long smallTicketQrCodeID;

    /**
     * 投放渠道ID
     */
    @Field("PICID")
    private Long putInChannelID;

    /**
     * 投放ID
     */
    @Field("DPID")
    private Long deliveryPointID;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 微信带参二维码唯一ID
     */
    @Field("QrID")
    private String qrID;

    /**
     * 微信带参二维码内容
     */
    @Field("QrString")
    private String qrString;

    /**
     * 是否已经生成PDF
     */
    @Field("IsGeneratePDF")
    private Boolean isGeneratePDF;

    /**
     * 生成顺序
     */
    @Field("GenerateIndex")
    private Integer generateIndex;

    /**
     * 第三方ID【券ID、优惠ID、抽奖ID...】[由C端赋值]
     */
    @Field("ThirdPartyID")
    private String thirdPartyID;

    /**
     * 扫码状态[由C端赋值]
     */
    @Field("ScanCodeState")
    private Integer scanCodeState;

    /**
     * 领取用户ID[由C端赋值]
     */
    @Field("ReceiveUserID")
    private Long receiveUserID;

    /**
     * 领取状态[由C端赋值]
     */
    @Field("ReceiveState")
    private Integer receiveState;

    /**
     * 领取时间[由C端赋值]
     */
    @Field("ReceiveTime")
    private LocalDateTime receiveTime;

    /**
     * 创建人ID[后台用户]
     */
    @Field("CreateID")
    private Long createID;

    /**
     * 创建人名称[后台用户]
     */
    @Field("CreateName")
    private String createName;

    /**
     * 创建时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 是否锁定当前数据（true：表示已经被锁住）
     */
    @Field("IsLock")
    private Boolean isLock;

    /**
     * 锁创建时间
     */
    @Field("LockTime")
    private LocalDateTime lockTime;

    /**
     * 默认构造函数
     */
    public SmallTicketQrCodeInfo() {
        this.scanCodeState = 0; // ScanCodeState.NotScan
        this.receiveState = 0; // ReceiveState.NotReceive
        this.createTime = LocalDateTime.now();
        this.isGeneratePDF = false;
        this.isLock = false;
    }

    // Getters and Setters
    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public Long getSmallTicketQrCodeID() {
        return smallTicketQrCodeID;
    }

    public void setSmallTicketQrCodeID(Long smallTicketQrCodeID) {
        this.smallTicketQrCodeID = smallTicketQrCodeID;
    }

    public Long getPutInChannelID() {
        return putInChannelID;
    }

    public void setPutInChannelID(Long putInChannelID) {
        this.putInChannelID = putInChannelID;
    }

    public Long getDeliveryPointID() {
        return deliveryPointID;
    }

    public void setDeliveryPointID(Long deliveryPointID) {
        this.deliveryPointID = deliveryPointID;
    }

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public String getQrID() {
        return qrID;
    }

    public void setQrID(String qrID) {
        this.qrID = qrID;
    }

    public String getQrString() {
        return qrString;
    }

    public void setQrString(String qrString) {
        this.qrString = qrString;
    }

    public Boolean getIsGeneratePDF() {
        return isGeneratePDF;
    }

    public void setIsGeneratePDF(Boolean isGeneratePDF) {
        this.isGeneratePDF = isGeneratePDF;
    }

    public Integer getGenerateIndex() {
        return generateIndex;
    }

    public void setGenerateIndex(Integer generateIndex) {
        this.generateIndex = generateIndex;
    }

    public String getThirdPartyID() {
        return thirdPartyID;
    }

    public void setThirdPartyID(String thirdPartyID) {
        this.thirdPartyID = thirdPartyID;
    }

    public Integer getScanCodeState() {
        return scanCodeState;
    }

    public void setScanCodeState(Integer scanCodeState) {
        this.scanCodeState = scanCodeState;
    }

    public Long getReceiveUserID() {
        return receiveUserID;
    }

    public void setReceiveUserID(Long receiveUserID) {
        this.receiveUserID = receiveUserID;
    }

    public Integer getReceiveState() {
        return receiveState;
    }

    public void setReceiveState(Integer receiveState) {
        this.receiveState = receiveState;
    }

    public LocalDateTime getReceiveTime() {
        return receiveTime;
    }

    public void setReceiveTime(LocalDateTime receiveTime) {
        this.receiveTime = receiveTime;
    }

    public Long getCreateID() {
        return createID;
    }

    public void setCreateID(Long createID) {
        this.createID = createID;
    }

    public String getCreateName() {
        return createName;
    }

    public void setCreateName(String createName) {
        this.createName = createName;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Boolean getIsLock() {
        return isLock;
    }

    public void setIsLock(Boolean isLock) {
        this.isLock = isLock;
    }

    public LocalDateTime getLockTime() {
        return lockTime;
    }

    public void setLockTime(LocalDateTime lockTime) {
        this.lockTime = lockTime;
    }
}
