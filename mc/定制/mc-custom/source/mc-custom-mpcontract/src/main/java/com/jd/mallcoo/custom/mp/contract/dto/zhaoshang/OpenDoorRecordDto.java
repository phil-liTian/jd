package com.jd.mallcoo.custom.mp.contract.dto.zhaoshang;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-04-21
 */
public class OpenDoorRecordDto {

    /**
     * 配置ID
     */
    @JsonProperty("ConfigId")
    @ExcelIgnore
    private  long configId;
    /**
     * 通道名称
     */
    @JsonProperty("ChannelName")
    @ExcelProperty(value="通道名称",index=3)
    private String channelName;

    /**
     * 对应第三方通道号
     */
    @JsonProperty("ChannelID")
    @ExcelProperty(value="通道编号",index=2)
    private String channelId;
    /**
     * 用户id
     */
    @JsonProperty("UserId")
    @ExcelIgnore
    private  long userId;
    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    @ExcelProperty(value="会员卡号",index=1)
    private  String cardNo;
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    @ExcelProperty(value="手机号",index=0)
    private  String mobile;

    /**
     * 所需积分值
     */
    @JsonProperty("Bonus")
    @ExcelProperty(value="所需积分",index=4)
    private Double bonus ;
    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelIgnore
    private LocalDateTime createTime;


    @ExcelProperty(value="开门时间",index=5)
    private String createTimeStr;

    public String getCreateTimeStr() {
        return createTimeStr;
    }

    //public void setCreateTimeStr(String createTimeStr) {
    //    this.createTimeStr = createTimeStr;
    //}

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {

        this.createTime = createTime;
        try {
               this.createTimeStr= DateTimeUtil.getLocalDateTimeToStr(createTime,"yyyy-MM-dd HH:mm:ss") ;
        }catch (Exception ex){

        }
    }

    public long getConfigId() {
        return configId;
    }

    public void setConfigId(long configId) {
        this.configId = configId;
    }

    public String getChannelName() {
        return channelName;
    }

    public void setChannelName(String channelName) {
        this.channelName = channelName;
    }

    public String getChannelId() {
        return channelId;
    }

    public void setChannelId(String channelId) {
        this.channelId = channelId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }
}
