package com.jd.mallcoo.custom.contract.dto.sm;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.pojo.mongo.custom.sm.CommercialInfo;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.temporal.ChronoUnit;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-09-26
 */
public class ConsumeStatDto {
    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @ApiModelProperty(value = "用户ID",name = "UserID")
    private  long userId;

    /**
     * 是否有消费
     */
    @JsonProperty("HasConsume")
    @ApiModelProperty(value = "是否有消费",name = "HasConsume")
    private  boolean hasConsume;
    /**
     * 用户昵称
     */
    @JsonProperty("UserName")
    @ApiModelProperty(value = "用户昵称",name = "UserName")
    private  String userName;
    /**
     * 注册时间
     */
    @JsonProperty("RegisterTime")
    @ApiModelProperty(value = "注册时间",name = "RegisterTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime registerTime;
    /**
     * 注册天数
     */
    @JsonProperty("RegisterData")
    @ApiModelProperty(value = "注册天数",name = "RegisterData")
    private  long registerData;

    /**
     * ①（计算逻辑：无消费人群）
     * 随薪锁欲、市外高人
     * 大隐隐于市，富豪还是对我有太多的保留
     * ②（计算逻辑：消费金额排名全场后25%）
     * 乐在其中“负”贵逼人
     * 优雅的省钱方式，是一分也不多花
     * ③（计算逻辑：消费金额排名全场前25.01%-75%）
     * 有钱不任性又枢又大方
     * 逆风如解意，我爱人民币
     * ④（计算逻辑：消费金额排名全场前10.01%-25%）
     * 逛gai圣体、拔草自由人
     * 花钱一时爽，一直花钱一直爽
     * 5（计算逻辑：消费金额排名全场前10%）
     * 财华横亿全能“钞”人
     * 以亿钞能力快乐横扫SM
     */
    @JsonProperty("TagIndex")
    @ApiModelProperty(value = "①（计算逻辑：无消费人群）\n" +
            "随薪锁欲、市外高人\n" +
            "大隐隐于市，富豪还是对我有太多的保留\n" +
            "②（计算逻辑：消费金额排名全场后25%）\n" +
            "乐在其中“负”贵逼人\n" +
            "优雅的省钱方式，是一分也不多花\n" +
            "③（计算逻辑：消费金额排名全场前25.01%-75%）\n" +
            "有钱不任性又枢又大方\n" +
            "逆风如解意，我爱人民币\n" +
            "④（计算逻辑：消费金额排名全场前10.01%-25%）\n" +
            "逛gai圣体、拔草自由人\n" +
            "花钱一时爽，一直花钱一直爽\n" +
            "5（计算逻辑：消费金额排名全场前10%）\n" +
            "财华横亿全能“钞”人\n" +
            "以亿钞能力快乐横扫SM",name = "TagIndex")
    private int tagIndex;
    /**
     * 累计消费次数
     */
    @JsonProperty("ConsumeCount")
    @ApiModelProperty(value = "累计消费次数",name = "ConsumeCount")
    private  long consumeCount;

    /**
     * 累计消费金额
     */
    @JsonProperty("Amount")
    @ApiModelProperty(value = "累计消费金额",name = "Amount")
    private  Double amount;
    /**
     * 消费总商户数
     */
    @ApiModelProperty(value = "消费总商户数",name = "ShopCount")
    @JsonProperty("ShopCount")
    private  long shopCount;
    /**
     * 消费积分总和
     */
    @JsonProperty("Bonus")
    @ApiModelProperty(value = "消费积分总和",name = "Bonus")
    private  Double bonus;

    /**
     * 首次消费店铺
     */
    @JsonProperty("FirstConsumeShop")
    @ApiModelProperty(value = "首次消费店铺",name = "FirstConsumeShop")
    private  String firstConsumeShop;
    /**
     * 累计消费金额排名百分比
     */
    @JsonProperty("AmountRank")
    @ApiModelProperty(value = "首次消费店铺",name = "AmountRank")
    private  Double amountRank;
    /**
     * 不同业态消费次数
     */
    @JsonProperty("CommercialCount")
    @ApiModelProperty(value = "不同业态消费次数",name = "CommercialCount")
    private List<CommercialInfo> commercialCount;
    /**
     * 积分兑换红包数量
     */
    @JsonProperty("BonusExchange")
    @ApiModelProperty(value = "积分兑换红包数量",name = "BonusExchange")
    private  long bonusExchange;
    /**
     * 积分换礼次数
     */
    @JsonProperty("GiftExchange")
    @ApiModelProperty(value = "积分换礼次数",name = "GiftExchange")
    private  long giftExchange;

    /**
     * 免费停车时长（小时）
     */
    @JsonProperty("FreeParkDuration")
    @ApiModelProperty(value = "免费停车时长（小时）",name = "FreeParkDuration")
    private  Double freeParkDuration;
    /**
     * 会员消费次数的 TOP 3 店铺
     */
    @JsonProperty("Top3Consume")
    @ApiModelProperty(value = "会员消费次数的 TOP 3 店铺",name = "Top3Consume")
    private List<String> top3Consume;

    public boolean isHasConsume() {
        if (amount != null && amount > 0) {
            return true;
        } else {
            return false;
        }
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

    public LocalDateTime getRegisterTime() {
        return registerTime;
    }

    public void setRegisterTime(LocalDateTime registerTime) {
        this.registerTime = registerTime;
    }

    public long getConsumeCount() {
        return consumeCount;
    }

    public void setConsumeCount(long consumeCount) {
        this.consumeCount = consumeCount;
    }

    public Double getAmount() {
        return amount;
    }

    public void setAmount(Double amount) {
        this.amount = amount;
    }

    public long getShopCount() {
        return shopCount;
    }

    public void setShopCount(long shopCount) {
        this.shopCount = shopCount;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }

    public String getFirstConsumeShop() {
        return firstConsumeShop;
    }

    public void setFirstConsumeShop(String firstConsumeShop) {
        this.firstConsumeShop = firstConsumeShop;
    }

    public Double getAmountRank() {
        return amountRank;
    }

    public void setAmountRank(Double amountRank) {
        this.amountRank = amountRank;
    }

    public List<CommercialInfo> getCommercialCount() {
        return commercialCount;
    }

    public void setCommercialCount(List<CommercialInfo> commercialCount) {
        this.commercialCount = commercialCount;
    }

    public long getBonusExchange() {
        return bonusExchange;
    }

    public void setBonusExchange(long bonusExchange) {
        this.bonusExchange = bonusExchange;
    }

    public long getGiftExchange() {
        return giftExchange;
    }

    public void setGiftExchange(long giftExchange) {
        this.giftExchange = giftExchange;
    }

    public Double getFreeParkDuration() {
        return freeParkDuration;
    }

    public void setFreeParkDuration(Double freeParkDuration) {
        this.freeParkDuration = freeParkDuration;
    }

    public List<String> getTop3Consume() {
        return top3Consume;
    }

    public void setTop3Consume(List<String> top3Consume) {
        this.top3Consume = top3Consume;
    }

    public long getRegisterData() {
        if(this.registerTime==null){
            return  0;
        }
        return ChronoUnit.DAYS.between(this.registerTime.toLocalDate(), LocalDateTime.now().toLocalDate())+1;
    }

    //public void setRegisterData(long registerData) {
    //    this.registerData = registerData;
    //}

    public int getTagIndex() {
        //"①（计算逻辑：无消费人群）\n" +
        //        "随薪锁欲、市外高人\n" +
        //        "大隐隐于市，富豪还是对我有太多的保留\n" +
        //        "②（计算逻辑：消费金额排名全场后25%）\n" +
        //        "乐在其中“负”贵逼人\n" +
        //        "优雅的省钱方式，是一分也不多花\n" +
        //        "③（计算逻辑：消费金额排名全场前25.01%-75%）\n" +
        //        "有钱不任性又枢又大方\n" +
        //        "逆风如解意，我爱人民币\n" +
        //        "④（计算逻辑：消费金额排名全场前10.01%-25%）\n" +
        //        "逛gai圣体、拔草自由人\n" +
        //        "花钱一时爽，一直花钱一直爽\n" +
        //        "5（计算逻辑：消费金额排名全场前10%）\n" +
        //        "财华横亿全能“钞”人\n" +
        //        "以亿钞能力快乐横扫SM",name = "TagIndex"
        if (amountRank == null) {
            return 1;
        }
        BigDecimal amountRankDec = new BigDecimal(amountRank.toString());
        BigDecimal rank = BigDecimal.ONE.subtract(amountRankDec);

        if (rank.compareTo(new BigDecimal("0.0007")) > 0 && rank.compareTo(new BigDecimal("0.0091")) <= 0) {
            return 4;
        } else if (rank.compareTo(new BigDecimal("0.0091")) > 0 && rank.compareTo(new BigDecimal("0.0832")) <= 0) {
            return 3;
        } else if (rank.compareTo(new BigDecimal("0.0832")) > 0) {
            return 2;
        } else {
            return 5;
        }
    }

    //public void setTagIndex(int tagIndex) {
    //    this.tagIndex = tagIndex;
    //}
}
