package com.jd.mallcoo.custom.core.client.custom.dto;

import java.io.Serializable;
import java.math.BigDecimal;

/**
 * 物品租借 - 物品信息模型（与 .NET 端 LeaseItemModel 字段对齐）
 */
public class LeaseItemModel implements Serializable {

    private Long ID;

    /**
     * 物品名称
     */
    private String Name;

    /**
     * 库存
     */
    private Integer Inventory;

    /**
     * 押金金额
     */
    private Double Amount;

    /**
     * 图片
     */
    private String Image;

    /**
     * 单人重复租借数
     */
    private Integer LeaseLimit;

    /**
     * 租借期限-天
     */
    private Integer LeaseDateLimit;

    /**
     * 该用户已借数量
     */
    private Integer count;

    /**
     * 物品状态
     */
    private Integer Status;

    /**
     * 临近租借时间
     */
    private String NearTime;

    /**
     * 提醒文案
     */
    private String RemindTip;

    /**
     * 不可用 置灰
     */
    private Boolean DisableLease;

    /**
     * 物品租借期限类型
     */
    private Integer DateLimitType;

    /**
     * 物品租借期限
     */
    private Double LeaseTimeLimitEF;

    /**
     * 是否开启积分兑换
     */
    private Boolean IsOpenBonusExchange;

    /**
     * 会员卡样ID
     */
    private Long CardTypeID;

    /**
     * 积分兑换比例
     */
    private Integer BonusExchange;

    /**
     * 物品备注
     */
    private String ItemRemark;

    /**
     * 使用费配置
     */
    private ServiceCharge ServiceCharge;

    /**
     * 元/小时， 不足半小时不收费
     */
    private BigDecimal OverTimeMoney;

    /**
     * 超时费上限
     */
    private BigDecimal OverTimeMoneyLimit;

    /**
     * 当前会员是否可专享
     */
    private Boolean IsForVIP;

    /**
     * 是否开启会员专享配置
     */
    private Boolean IsOpenMemberCardConfig;

    /**
     * 引导升级页地址
     */
    private String UpgradeUrl;

    /**
     * 物品报失退货租借机会
     */
    private Boolean IsLossReturned;

    /**
     * 归还和领取是否同一点
     */
    private Boolean IsSameAddress;

    /**
     * 详情页URL
     */
    private String DetailUrl;

    // getters / setters
    public Long getID() { return ID; }
    public void setID(Long ID) { this.ID = ID; }

    public String getName() { return Name; }
    public void setName(String name) { Name = name; }

    public Integer getInventory() { return Inventory; }
    public void setInventory(Integer inventory) { Inventory = inventory; }

    public Double getAmount() { return Amount; }
    public void setAmount(Double amount) { Amount = amount; }

    public String getImage() { return Image; }
    public void setImage(String image) { Image = image; }

    public Integer getLeaseLimit() { return LeaseLimit; }
    public void setLeaseLimit(Integer leaseLimit) { LeaseLimit = leaseLimit; }

    public Integer getLeaseDateLimit() { return LeaseDateLimit; }
    public void setLeaseDateLimit(Integer leaseDateLimit) { LeaseDateLimit = leaseDateLimit; }

    public Integer getCount() { return count; }
    public void setCount(Integer count) { this.count = count; }

    public Integer getStatus() { return Status; }
    public void setStatus(Integer status) { Status = status; }

    public String getNearTime() { return NearTime; }
    public void setNearTime(String nearTime) { NearTime = nearTime; }

    public String getRemindTip() { return RemindTip; }
    public void setRemindTip(String remindTip) { RemindTip = remindTip; }

    public Boolean getDisableLease() { return DisableLease; }
    public void setDisableLease(Boolean disableLease) { DisableLease = disableLease; }

    public Integer getDateLimitType() { return DateLimitType; }
    public void setDateLimitType(Integer dateLimitType) { DateLimitType = dateLimitType; }

    public Double getLeaseTimeLimitEF() { return LeaseTimeLimitEF; }
    public void setLeaseTimeLimitEF(Double leaseTimeLimitEF) { LeaseTimeLimitEF = leaseTimeLimitEF; }

    public Boolean getIsOpenBonusExchange() { return IsOpenBonusExchange; }
    public void setIsOpenBonusExchange(Boolean isOpenBonusExchange) { IsOpenBonusExchange = isOpenBonusExchange; }

    public Long getCardTypeID() { return CardTypeID; }
    public void setCardTypeID(Long cardTypeID) { CardTypeID = cardTypeID; }

    public Integer getBonusExchange() { return BonusExchange; }
    public void setBonusExchange(Integer bonusExchange) { BonusExchange = bonusExchange; }

    public String getItemRemark() { return ItemRemark; }
    public void setItemRemark(String itemRemark) { ItemRemark = itemRemark; }

    public ServiceCharge getServiceCharge() { return ServiceCharge; }
    public void setServiceCharge(ServiceCharge serviceCharge) { ServiceCharge = serviceCharge; }

    public BigDecimal getOverTimeMoney() { return OverTimeMoney; }
    public void setOverTimeMoney(BigDecimal overTimeMoney) { OverTimeMoney = overTimeMoney; }

    public BigDecimal getOverTimeMoneyLimit() { return OverTimeMoneyLimit; }
    public void setOverTimeMoneyLimit(BigDecimal overTimeMoneyLimit) { OverTimeMoneyLimit = overTimeMoneyLimit; }

    public Boolean getIsForVIP() { return IsForVIP; }
    public void setIsForVIP(Boolean isForVIP) { IsForVIP = isForVIP; }

    public Boolean getIsOpenMemberCardConfig() { return IsOpenMemberCardConfig; }
    public void setIsOpenMemberCardConfig(Boolean isOpenMemberCardConfig) { IsOpenMemberCardConfig = isOpenMemberCardConfig; }

    public String getUpgradeUrl() { return UpgradeUrl; }
    public void setUpgradeUrl(String upgradeUrl) { UpgradeUrl = upgradeUrl; }

    public Boolean getIsLossReturned() { return IsLossReturned; }
    public void setIsLossReturned(Boolean isLossReturned) { IsLossReturned = isLossReturned; }

    public Boolean getIsSameAddress() { return IsSameAddress; }
    public void setIsSameAddress(Boolean isSameAddress) { IsSameAddress = isSameAddress; }

    public String getDetailUrl() { return DetailUrl; }
    public void setDetailUrl(String detailUrl) { DetailUrl = detailUrl; }
}