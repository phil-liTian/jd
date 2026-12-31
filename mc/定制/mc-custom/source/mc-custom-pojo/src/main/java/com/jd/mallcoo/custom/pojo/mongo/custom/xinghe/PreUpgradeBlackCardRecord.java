package com.jd.mallcoo.custom.pojo.mongo.custom.xinghe;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-02-19
 */
@Document(collection = "XingHePreUpgradeBlackCardRecord")
public class PreUpgradeBlackCardRecord extends BaseIDEntity {

    /**
     * 集团ID
     */
    @Field("GroupId")
    private long groupId;
    /**
     * 用户Id
     */
    @Field("UserId")
    private long userId;
    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;
    /**
     * 昵称
     */
    @Field("NickName")
    private String nickName;
    /**
     * 会员卡号
     */
    @Field("CardNo")
    private String cardNo;
    /**
     * 开卡商场mallId
     */
    @Field("CardOpenMallId")
    private long cardOpenMallId;

    /**
     * 开卡商场mallId
     */
    @Field("CardOpenMallName")
    private String cardOpenMallName;
    /**
     * 最后一次消费的MallID
     */
    @Field("LastConsumeMallId")
    private long lastConsumeMallId;
    /**
     * 最后一次消费的商场
     */
    @Field("LastConsumeMallName")
    private String lastConsumeMallName;
    /**
     * 最后一次消费时间
     */
    @Field("LastConsumeTime")
    private LocalDateTime lastConsumeTime;

    /**
     * 近一年消费
     */
    @Field("YearConsume")
    private String yearConsume;

    /**
     * 做题消费
     */
    @Field("YesterdayConsume")
    private String yesterdayConsume;
    /**
     * 0:待处理
     * 1：暂不处理
     * 2：已处理
     * 3：不予处理
     * -1:废弃
     */
    @Field("Status")
    private int status;
    /**
     * 元数据
     */
    @Field("Metadata")
    private String metadata;
    /**
     * 备注
     */
    @Field("Remarks")
    private String remarks;

    /**
     * 操作信息
     */
    @Field("OperateInfoList")
    private List<ConciseOperateLog> operateInfoList;
    /**
     * 调整前的卡等级名称
     */
    @Field("CardTypeNameBefore")
    private String cardTypeNameBefore;


    /**
     * 调整前的卡等级ID
     */
    @Field("CardTypeIdBefore")
    private Integer cardTypeIdBefore;

    /**
     * 调整后的卡等级名称
     */
    @Field("CardTypeNameAfter")
    private String cardTypeNameAfter;


    /**
     * 调整后的卡等级ID
     */
    @Field("CardTypeIdAfter")
    private Long cardTypeIdAfter;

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

    public List<ConciseOperateLog> getOperateInfoList() {
        return operateInfoList;
    }

    public void setOperateInfoList(List<ConciseOperateLog> operateInfoList) {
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

    public long getGroupId() {
        return groupId;
    }

    public void setGroupId(long groupId) {
        this.groupId = groupId;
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
}
