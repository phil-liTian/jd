package com.jd.mallcoo.custom.pojo.mongo.custom.receipt;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 消费小票
 */
@Document(collection = "ConsumptionReceipt")
public class ConsumptionReceipt extends BaseMallIdEntity {


    /**
     * 用户ID
     */
    private Long userId;

    /**
     * 录入Id
     */
    private String enterId;

    /**
     * 手机号码
     */
    private String mobile;

    /**
     * 会员卡号
     */
    private String cardNo;

    /**
     * 小票活动Id
     */
    private Long receiptActivityId;

    /**
     * 小票活动名称
     */
    private String receiptActivityName;

    /**
     * 消费时间
     */
    private LocalDateTime consumptionTime;

    /**
     * 消费金额
     */
    private BigDecimal consumptionAmount;

    /**
     * 消费店铺Id
     */
    private Long consumptionStoreId;

    /**
     * 消费店铺名称
     */
    private String consumptionStoreName;

    /**
     * 交易流水号
     */
    private String transactionSerialNumber;

    /**
     * POS机号
     */
    private String pos;

    /**
     * 是否积分
     */
    private Boolean isBonus;

    /**
     * 是否定金单
     */
    private Boolean isDepositForm;

    /**
     * 小票
     */
    private String receiptUrl;

    /**
     * 状态
     * 1：营销成功
     * 2：营销失败
     * 3：累计中
     * 4：未返回
     * 0：保存失败
     */
    private Integer status;

    /**
     * 积分状态
     * 0：无意义
     * 1：已积分
     * 2：未积分
     */
    private Integer bonusStatus;

    /**
     * 备注
     */
    private String desc;

    /**
     * 数据唯一标识哈希值
     * 由消费时间+消费金额+消费店铺ID+活动ID进行MD5加密生成
     */
    private String dataHash;
    /**
     * 领取方式
     * 1：自领
     * 2：代领
     */
    private Integer receiveType;

    /**
     * 计划id
     */
    private Long planId;

    /**
     * 项目id
     */
    private Long projectID;

    /**
     * 是否返回库存
     */
    private Boolean returnStock;

    //region


    /**
     * 录入NO
     */
    private String enterNo;

    /**
     * 消费金额（分）
     */
    private Long consumptionAmountLong;

    /**
     * 实际营销金额（分）
     */
    private Long marketingAmountLong;

    /**
     * 礼宾台ID
     */
    private Long conciergeId;

    /**
     * 礼宾台名称
     */
    private String conciergeName;

    /**
     * 是否为主小票
     */
    private boolean hasMasterReceipt;
    /**
     * 锁定了库存值
     */
    private int inventoryLocked;

    /**
     * 活动分类ID
     */
    private Long classifyId;
    /**
     * 活动分类名称
     */
    private String classifyName;
    //endregion


    public String getClassifyName() {
        return classifyName;
    }

    public void setClassifyName(String classifyName) {
        this.classifyName = classifyName;
    }

    public Long getClassifyId() {
        return classifyId;
    }

    public void setClassifyId(Long classifyId) {
        this.classifyId = classifyId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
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

    public Long getReceiptActivityId() {
        return receiptActivityId;
    }

    public void setReceiptActivityId(Long receiptActivityId) {
        this.receiptActivityId = receiptActivityId;
    }

    public String getReceiptActivityName() {
        return receiptActivityName;
    }

    public void setReceiptActivityName(String receiptActivityName) {
        this.receiptActivityName = receiptActivityName;
    }

    public LocalDateTime getConsumptionTime() {
        return consumptionTime;
    }

    public void setConsumptionTime(LocalDateTime consumptionTime) {
        this.consumptionTime = consumptionTime;
    }

    public BigDecimal getConsumptionAmount() {
        return consumptionAmount;
    }

    public void setConsumptionAmount(BigDecimal consumptionAmount) {
        this.consumptionAmount = consumptionAmount;
    }

    public Long getConsumptionStoreId() {
        return consumptionStoreId;
    }

    public void setConsumptionStoreId(Long consumptionStoreId) {
        this.consumptionStoreId = consumptionStoreId;
    }

    public String getConsumptionStoreName() {
        return consumptionStoreName;
    }

    public void setConsumptionStoreName(String consumptionStoreName) {
        this.consumptionStoreName = consumptionStoreName;
    }

    public String getTransactionSerialNumber() {
        return transactionSerialNumber;
    }

    public void setTransactionSerialNumber(String transactionSerialNumber) {
        this.transactionSerialNumber = transactionSerialNumber;
    }

    public String getPos() {
        return pos;
    }

    public void setPos(String pos) {
        this.pos = pos;
    }

    public Boolean getIsBonus() {
        return isBonus;
    }

    public void setIsBonus(Boolean isBonus) {
        this.isBonus = isBonus;
    }

    public Boolean getIsDepositForm() {
        return isDepositForm;
    }

    public void setIsDepositForm(Boolean isDepositForm) {
        this.isDepositForm = isDepositForm;
    }

    public String getReceiptUrl() {
        return receiptUrl;
    }

    public void setReceiptUrl(String receiptUrl) {
        this.receiptUrl = receiptUrl;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getBonusStatus() {
        return bonusStatus;
    }

    public void setBonusStatus(Integer bonusStatus) {
        this.bonusStatus = bonusStatus;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getEnterId() {
        return enterId;
    }

    public void setEnterId(String enterId) {
        this.enterId = enterId;
    }

    public String getDataHash() {
        return dataHash;
    }

    public void setDataHash(String dataHash) {
        this.dataHash = dataHash;
    }
    public Integer getReceiveType() {
        return receiveType;
    }

    public void setReceiveType(Integer receiveType) {
        this.receiveType = receiveType;
    }

    public Long getPlanId() {
        return planId;
    }

    public void setPlanId(Long planId) {
        this.planId = planId;
    }

    public Long getProjectID() {
        return projectID;
    }

    public void setProjectID(Long projectID) {
        this.projectID = projectID;
    }

    public Boolean getReturnStock() {
        return returnStock;
    }

    public void setReturnStock(Boolean returnStock) {
        this.returnStock = returnStock;
    }

    public Long getConsumptionAmountLong() {
        return consumptionAmountLong;
    }

    public void setConsumptionAmountLong(Long consumptionAmountLong) {
        this.consumptionAmountLong = consumptionAmountLong;
    }

    public Long getMarketingAmountLong() {
        return marketingAmountLong;
    }

    public void setMarketingAmountLong(Long marketingAmountLong) {
        this.marketingAmountLong = marketingAmountLong;
    }

    public Long getConciergeId() {
        return conciergeId;
    }

    public void setConciergeId(Long conciergeId) {
        this.conciergeId = conciergeId;
    }

    public String getConciergeName() {
        return conciergeName;
    }

    public void setConciergeName(String conciergeName) {
        this.conciergeName = conciergeName;
    }

    public String getEnterNo() {
        return enterNo;
    }

    public void setEnterNo(String enterNo) {
        this.enterNo = enterNo;
    }

    public boolean isHasMasterReceipt() {
        return hasMasterReceipt;
    }

    public void setHasMasterReceipt(boolean hasMasterReceipt) {
        this.hasMasterReceipt = hasMasterReceipt;
    }

    public int getInventoryLocked() {
        return inventoryLocked;
    }

    public void setInventoryLocked(int inventoryLocked) {
        this.inventoryLocked = inventoryLocked;
    }
}

