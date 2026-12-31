package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;
import com.jd.mallcoo.crm.pojo.typehandles.ListStringTypeHandle;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * <p>
 * 消费表
 * </p>
 *
 * @author zzc
 * @since 2020-09-09
 * 查询索引：group_id + project_id + biz_status + trade_id
 */
@TableName(value = "consume", autoResultMap = true)
public class Consume implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 主键
     */
    @TableId(value = "id", type = IdType.AUTO)
    private Long id;

    /**
     * 集团ID
     */
    @TableField("group_id")
    private Long groupId;

    /**
     * 项目ID
     */
    @TableField("project_id")
    private Long projectId;

    /**
     * 用户ID from user id
     */
    @TableField("user_id")
    private Long userId;

    /**
     * 会员ID
     */
    @TableField("member_id")
    private Long memberId;

    /**
     * 积分ID
     */
    @TableField("bonus_id")
    private Long bonusId;

    /**
     * 内部交易编号
     */
    @TableField("trade_id")
    private String tradeId;

    /**
     * 业务关联ID
     */
    @TableField("ref_id")
    private String refId;

    /**
     * 商户ID
     */
    @TableField("shop_id")
    private Long shopId;

    /**
     * 第三方商户编号
     */
    @TableField("shop_code")
    private String shopCode;

    /**
     * 交易金额
     */
    @TableField("amount")
    private BigDecimal amount;

    /**
     * 交易流水号
     */
    @TableField("trade_serial_no")
    private String tradeSerialNo;

    /**
     * 交易单号
     */
    @TableField("trade_no")
    private String tradeNo;

    /**
     * 设备ID
     */
    @TableField("device_id")
    private String deviceId;

    /**
     * 交易时间
     */
    @TableField("trade_time")
    private LocalDateTime tradeTime;

    /**
     * 是否整单 0:否|1:是
     */
    @TableField("is_complate")
    private Integer isComplate;

    /**
     * 消费积分来源 0:未配置
     */
    @TableField("cons_bonusorigin")
    private Integer consBonusorigin;

    /**
     * 描述
     */
    @TableField("c_desc")
    private String cDesc;

    /**
     * 预留拓展字段
     */
    @TableField("other")
    private String other;

    /**
     * 订单总金额 应付金额+优惠金额
     */
    @TableField("total_amount")
    private BigDecimal totalAmount;

    /**
     * 优惠金额
     */
    @TableField("promotion_amount")
    private BigDecimal promotionAmount;

    /**
     * 业务ID
     */
    @TableField("business_source_id")
    private String businessSourceId;

    /**
     * 业务参数
     */
    @TableField("business_source_data")
    private String businessSourceData;

    /**
     * 设备类型 0:未设置|1:android|2:ios|3:web|
     */
    @TableField("device_type")
    private Integer deviceType;

    /**
     * 应用一级渠道
     */
    @TableField("channel1")
    private String channel1;

    /**
     * 应用二级渠道
     */
    @TableField("channel2")
    private String channel2;

    /**
     * 应用三级渠道
     */
    @TableField("channel3")
    private String channel3;

    /**
     * 拓展渠道
     */
    @TableField("expand")
    private String expand;

    /**
     * 购物小票列表
     */
    @TableField(value = "consume_photo_list", typeHandler = ListStringTypeHandle.class)
    private List<String> consumePhotoList;

    /**
     * 作废状态
     */
    @TableField("discard_status")
    private Integer discardStatus;

    /**
     * 作废时间
     */
    @TableField("discard_time")
    private LocalDateTime discardTime;

    /**
     * 创建人ID
     */
    @TableField("creater_id")
    private Long createrId;

    /**
     * 创建人
     */
    @TableField("creater")
    private String creater;

    /**
     * 创建时间
     */
    @TableField("create_time")
    private LocalDateTime createTime;

    /**
     * 更新人ID
     */
    @TableField("updater_id")
    private Long updaterId;

    /**
     * 更新人
     */
    @TableField("updater")
    private String updater;

    /**
     * 更新时间
     */
    @TableField(value = "update_time", updateStrategy = FieldStrategy.NEVER)
    private LocalDateTime updateTime;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除
     */
    @TableField("biz_status")
    private Integer bizStatus;

    /**
     * 是否删除 0:否|1:是
     */
    @TableField("is_delete")
    private Integer isDelete;
    /**
     * 应用渠道ID
     */
    @TableField("app_channel_id")
    private String appChannelID;
    /**
     * 应用渠道名称
     */
    @TableField("app_channel_name")
    private String appChannelName;

    public static long getSerialVersionUID() {
        return serialVersionUID;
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

    public Integer getDiscardStatus() {
        return discardStatus;
    }

    public void setDiscardStatus(Integer discardStatus) {
        this.discardStatus = discardStatus;
    }

    public LocalDateTime getDiscardTime() {
        return discardTime;
    }

    public void setDiscardTime(LocalDateTime discardTime) {
        this.discardTime = discardTime;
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

    @Override
    public String toString() {
        return "Consume{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", projectId=" + projectId +
                ", userId=" + userId +
                ", memberId=" + memberId +
                ", bonusId=" + bonusId +
                ", tradeId=" + tradeId +
                ", refId=" + refId +
                ", shopId=" + shopId +
                ", shopCode=" + shopCode +
                ", amount=" + amount +
                ", tradeSerialNo=" + tradeSerialNo +
                ", tradeNo=" + tradeNo +
                ", deviceId=" + deviceId +
                ", tradeTime=" + tradeTime +
                ", isComplate=" + isComplate +
                ", consBonusorigin=" + consBonusorigin +
                ", cDesc=" + cDesc +
                ", other=" + other +
                ", totalAmount=" + totalAmount +
                ", promotionAmount=" + promotionAmount +
                ", businessSourceId=" + businessSourceId +
                ", businessSourceData=" + businessSourceData +
                ", deviceType=" + deviceType +
                ", channel1=" + channel1 +
                ", channel2=" + channel2 +
                ", channel3=" + channel3 +
                ", expand=" + expand +
                ", consumePhotoList=" + consumePhotoList +
                ", appChannelId=" + appChannelID +
                ", appChannelName=" + appChannelName +
                ", discardStatus=" + discardStatus +
                ", discardTime=" + discardTime +
                ", createrId=" + createrId +
                ", creater=" + creater +
                ", createTime=" + createTime +
                ", updaterId=" + updaterId +
                ", updater=" + updater +
                ", updateTime=" + updateTime +
                ", bizStatus=" + bizStatus +
                ", isDelete=" + isDelete +
                "}";
    }
}
