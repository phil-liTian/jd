package com.jd.mallcoo.custom.mp.contract.dto.xinghe;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.OperateLogDto;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-02-19
 */
public class PreUpgradeBlackCardRecordDto {

    @JsonProperty("Id")
    private long id;

    /**
     * 集团ID
     */
    @JsonProperty("GroupId")
    private long groupId;
    /**
     * 用户Id
     */
    @JsonProperty("UserId")
    private long userId;
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;
    /**
     * 昵称
     */
    @JsonProperty("NickName")
    private String nickName;
    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;
    /**
     * 开卡商场mallId
     */
    @JsonProperty("CardOpenMallId")
    private long cardOpenMallId;

    /**
     * 开卡商场mallId
     */
    @JsonProperty("CardOpenMallName")
    private String cardOpenMallName;
    /**
     * 最后一次消费的MallID
     */
    @JsonProperty("LastConsumeMallId")
    private long lastConsumeMallId;
    /**
     * 最后一次消费的商场
     */
    @JsonProperty("LastConsumeMallName")
    private String lastConsumeMallName;
    /**
     * 最后一次消费时间
     */
    @JsonProperty("LastConsumeTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime lastConsumeTime;
    /**
     * 0:待处理
     * 1：暂不处理
     * 2：已处理
     * 3：不予处理
     * -1:废弃
     */
    @JsonProperty("Status")
    private int status;
    /**
     * 元数据
     */
    @JsonProperty("Metadata")
    private String metadata;
    /**
     * 备注
     */
    @JsonProperty("Remarks")
    private String remarks;

    /**
     * 近一年消费
     */
    @JsonProperty("YearConsume")
    private String yearConsume;

    /**
     * 做题消费
     */
    @JsonProperty("YesterdayConsume")
    private String yesterdayConsume;

    /**
     * 操作信息
     */
    @JsonProperty("OperateInfoList")
    private List<OperateLogDto> operateInfoList;
    /**
     * 调整前的卡等级名称
     */
    @JsonProperty("CardTypeNameBefore")
    private String cardTypeNameBefore;


    /**
     * 调整前的卡等级ID
     */
    @JsonProperty("CardTypeIdBefore")
    private Integer cardTypeIdBefore;

    /**
     * 调整后的卡等级名称
     */
    @JsonProperty("CardTypeNameAfter")
    private String cardTypeNameAfter;


    /**
     * 调整后的卡等级ID
     */
    @JsonProperty("CardTypeIdAfter")
    private Long cardTypeIdAfter;

    public String getCardTypeNameBefore() {
        return cardTypeNameBefore;
    }

    public void setCardTypeNameBefore(String cardTypeNameBefore) {
        this.cardTypeNameBefore = cardTypeNameBefore;
    }

    public Integer getCardTypeIdBefore() {
        return cardTypeIdBefore;
    }

    public void setCardTypeIdBefore(Integer cardTypeIdBefore) {
        this.cardTypeIdBefore = cardTypeIdBefore;
    }

    public String getCardTypeNameAfter() {
        return cardTypeNameAfter;
    }

    public void setCardTypeNameAfter(String cardTypeNameAfter) {
        this.cardTypeNameAfter = cardTypeNameAfter;
    }

    public Long getCardTypeIdAfter() {
        return cardTypeIdAfter;
    }

    public void setCardTypeIdAfter(Long cardTypeIdAfter) {
        this.cardTypeIdAfter = cardTypeIdAfter;
    }

    public List<OperateLogDto> getOperateInfoList() {
        return operateInfoList;
    }

    public void setOperateInfoList(List<OperateLogDto> operateInfoList) {
        this.operateInfoList = operateInfoList;
    }

    public String getYearConsume() {
        return yearConsume;
    }

    public void setYearConsume(String yearConsume) {
        this.yearConsume = yearConsume;
    }

    public String getYesterdayConsume() {
        return yesterdayConsume;
    }

    public void setYesterdayConsume(String yesterdayConsume) {
        this.yesterdayConsume = yesterdayConsume;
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

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public long getCardOpenMallId() {
        return cardOpenMallId;
    }

    public void setCardOpenMallId(long cardOpenMallId) {
        this.cardOpenMallId = cardOpenMallId;
    }

    public String getCardOpenMallName() {
        return cardOpenMallName;
    }

    public void setCardOpenMallName(String cardOpenMallName) {
        this.cardOpenMallName = cardOpenMallName;
    }

    public long getLastConsumeMallId() {
        return lastConsumeMallId;
    }

    public void setLastConsumeMallId(long lastConsumeMallId) {
        this.lastConsumeMallId = lastConsumeMallId;
    }

    public String getLastConsumeMallName() {
        return lastConsumeMallName;
    }

    public void setLastConsumeMallName(String lastConsumeMallName) {
        this.lastConsumeMallName = lastConsumeMallName;
    }

    public LocalDateTime getLastConsumeTime() {
        return lastConsumeTime;
    }

    public void setLastConsumeTime(LocalDateTime lastConsumeTime) {
        this.lastConsumeTime = lastConsumeTime;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getMetadata() {
        return metadata;
    }

    public void setMetadata(String metadata) {
        this.metadata = metadata;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }
}
