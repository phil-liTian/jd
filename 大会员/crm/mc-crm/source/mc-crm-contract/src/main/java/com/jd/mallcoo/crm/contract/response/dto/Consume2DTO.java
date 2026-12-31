package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModel;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-16
 */
@ApiModel
public class Consume2DTO {
    /**
     * 主键
     */
    private Long id;

    /**
     * 集团ID
     */
    private Long groupId;

    /**
     * 项目ID
     */
    private Long projectId;

    /**
     * 用户ID from user id
     */
    private Long userId;

    /**
     * 会员ID
     */
    private Long memberId;

    /**
     * 积分ID
     */
    private Long bonusId;

    /**
     * 内部交易编号
     */
    private String tradeId;

    /**
     * 业务关联ID
     */
    private String refId;

    /**
     * 商户ID
     */
    private Long shopId;

    /**
     * 第三方商户编号
     */
    private String shopCode;

    /**
     * 交易金额
     */
    private BigDecimal amount;

    /**
     * 交易流水号
     */
    private String tradeSerialNo;

    /**
     * 交易单号
     */
    private String tradeNo;

    /**
     * 设备ID
     */
    private String deviceId;

    /**
     * 交易时间
     */
    private LocalDateTime tradeTime;

    /**
     * 是否整单 0:否|1:是
     */
    private Integer isComplate;

    /**
     * 消费积分来源 0:未配置
     */
    private Integer consBonusorigin;

    /**
     * 描述
     */
    private String cDesc;

    /**
     * 预留拓展字段
     */
    private String other;

    /**
     * 订单总金额 应付金额+优惠金额
     */
    private BigDecimal totalAmount;

    /**
     * 优惠金额
     */
    private BigDecimal promotionAmount;

    /**
     * 业务ID
     */
    private String businessSourceId;

    /**
     * 业务参数
     */
    private String businessSourceData;

    /**
     * 设备类型 0:未设置|1:android|2:ios|3:web|
     */
    private Integer deviceType;

    /**
     * 应用一级渠道
     */
    private String channel1;

    /**
     * 应用二级渠道
     */
    private String channel2;

    /**
     * 应用三级渠道
     */
    private String channel3;

    /**
     * 拓展渠道
     */
    private String expand;

    /**
     * 购物小票列表
     */
    private List<String> consumePhotoList;

    /**
     * 创建人ID
     */
    private Long createrId;

    /**
     * 创建人
     */
    private String creater;

    /**
     * 创建时间
     */
    private LocalDateTime createTime;

    /**
     * 更新人ID
     */
    private Long updaterId;

    /**
     * 更新人
     */
    private String updater;

    /**
     * 更新时间
     */
    private LocalDateTime updateTime;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除
     */
    private Integer bizStatus;

    /**
     * 是否删除 0:否|1:是
     */
    private Integer isDelete;
    /**
     * 应用渠道ID
     */
    private String appChannelID;
    /**
     * 应用渠道名称
     */
    private String appChannelName;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
    }

    public Long getBonusId() {
        return bonusId;
    }

    public void setBonusId(Long bonusId) {
        this.bonusId = bonusId;
    }

    public String getTradeId() {
        return tradeId;
    }

    public void setTradeId(String tradeId) {
        this.tradeId = tradeId;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public String getTradeNo() {
        return tradeNo;
    }

    public void setTradeNo(String tradeNo) {
        this.tradeNo = tradeNo;
    }

    public String getDeviceId() {
        return deviceId;
    }

    public void setDeviceId(String deviceId) {
        this.deviceId = deviceId;
    }

    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
    }

    public Integer getIsComplate() {
        return isComplate;
    }

    public void setIsComplate(Integer isComplate) {
        this.isComplate = isComplate;
    }

    public Integer getConsBonusorigin() {
        return consBonusorigin;
    }

    public void setConsBonusorigin(Integer consBonusorigin) {
        this.consBonusorigin = consBonusorigin;
    }

    public String getcDesc() {
        return cDesc;
    }

    public void setcDesc(String cDesc) {
        this.cDesc = cDesc;
    }

    public String getOther() {
        return other;
    }

    public void setOther(String other) {
        this.other = other;
    }

    public BigDecimal getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(BigDecimal totalAmount) {
        this.totalAmount = totalAmount;
    }

    public BigDecimal getPromotionAmount() {
        return promotionAmount;
    }

    public void setPromotionAmount(BigDecimal promotionAmount) {
        this.promotionAmount = promotionAmount;
    }

    public String getBusinessSourceId() {
        return businessSourceId;
    }

    public void setBusinessSourceId(String businessSourceId) {
        this.businessSourceId = businessSourceId;
    }

    public String getBusinessSourceData() {
        return businessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        this.businessSourceData = businessSourceData;
    }

    public Integer getDeviceType() {
        return deviceType;
    }

    public void setDeviceType(Integer deviceType) {
        this.deviceType = deviceType;
    }

    public String getChannel1() {
        return channel1;
    }

    public void setChannel1(String channel1) {
        this.channel1 = channel1;
    }

    public String getChannel2() {
        return channel2;
    }

    public void setChannel2(String channel2) {
        this.channel2 = channel2;
    }

    public String getChannel3() {
        return channel3;
    }

    public void setChannel3(String channel3) {
        this.channel3 = channel3;
    }

    public String getExpand() {
        return expand;
    }

    public void setExpand(String expand) {
        this.expand = expand;
    }

    public List<String> getConsumePhotoList() {
        return consumePhotoList;
    }

    public void setConsumePhotoList(List<String> consumePhotoList) {
        this.consumePhotoList = consumePhotoList;
    }

    public Long getCreaterId() {
        return createrId;
    }

    public void setCreaterId(Long createrId) {
        this.createrId = createrId;
    }

    public String getCreater() {
        return creater;
    }

    public void setCreater(String creater) {
        this.creater = creater;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Long getUpdaterId() {
        return updaterId;
    }

    public void setUpdaterId(Long updaterId) {
        this.updaterId = updaterId;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public Integer getIsDelete() {
        return isDelete;
    }

    public void setIsDelete(Integer isDelete) {
        this.isDelete = isDelete;
    }

    public String getAppChannelID() {
        return appChannelID;
    }

    public void setAppChannelID(String appChannelID) {
        this.appChannelID = appChannelID;
    }

    public String getAppChannelName() {
        return appChannelName;
    }

    public void setAppChannelName(String appChannelName) {
        this.appChannelName = appChannelName;
    }
}
