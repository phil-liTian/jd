package com.jd.mallcoo.custom.contract.response.hjactivity;

import io.swagger.annotations.ApiModelProperty;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

public class GetQueueResponse {

    @ApiModelProperty(value = "排队编号")
    private String configNo;

    @ApiModelProperty(value = "是否开启排队")
    private boolean openQueue;

    @ApiModelProperty(value = "到时排队停止")
    private boolean endQueue;

    @ApiModelProperty(value = "已排队人数")
    private Integer queueNumber;

    @ApiModelProperty(value = "剩余可排队人数")
    private int remainCount;

    @ApiModelProperty(value = "当前用户手机号")
    private String mobile;

    @ApiModelProperty(value = "CardTypeID")
    private Integer cardTypeID;

    @ApiModelProperty(value = "会员卡等级0~20")
    private int cardLevel;


    @ApiModelProperty(value = "当前会员卡名称")
    private String cardTitle;

    @ApiModelProperty(value = "是否开启申请人数限制")
    private boolean enableLimitNumber;

    @ApiModelProperty(value = "限制人数")
    private int limitNumber;

    @ApiModelProperty(value = "排队须知")
    private String queueDes;

    //region 增加
    /**
     * 1：工作日
     * 2：假期
     * 3：自定义时间
     */
    @ApiModelProperty(value = "当前日期类型")
    private int dateType;

    /**
     * 自定义时段 自定义名称
     */
    @Field(value = "DateTypeName")
    private String dateTypeName;

    //当日场次信息
    @ApiModelProperty(value = "当日场次信息")
    private List<SessionInfoDTO> sessionInfoDTOList;

    //卡级收费配置
    @ApiModelProperty(value = "付费设置")
    private FeeSettingDTO feeSetting;

    @ApiModelProperty(value = "联名会员是否当月首次排队免费")
    private boolean firstQueueFree;
    //endregion


    public String getDateTypeName() {
        return dateTypeName;
    }

    public void setDateTypeName(String dateTypeName) {
        this.dateTypeName = dateTypeName;
    }

    public boolean isFirstQueueFree() {
        return firstQueueFree;
    }

    public void setFirstQueueFree(boolean firstQueueFree) {
        this.firstQueueFree = firstQueueFree;
    }

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public int getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(int cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public int getDateType() {
        return dateType;
    }

    public void setDateType(int dateType) {
        this.dateType = dateType;
    }

    public List<SessionInfoDTO> getSessionInfoDTOList() {
        return sessionInfoDTOList;
    }

    public void setSessionInfoDTOList(List<SessionInfoDTO> sessionInfoDTOList) {
        this.sessionInfoDTOList = sessionInfoDTOList;
    }

    public FeeSettingDTO getFeeSetting() {
        return feeSetting;
    }

    public void setFeeSetting(FeeSettingDTO feeSetting) {
        this.feeSetting = feeSetting;
    }

    public String getQueueDes() {
        return queueDes;
    }

    public void setQueueDes(String queueDes) {
        this.queueDes = queueDes;
    }

    public boolean isEnableLimitNumber() {
        return enableLimitNumber;
    }

    public void setEnableLimitNumber(boolean enableLimitNumber) {
        this.enableLimitNumber = enableLimitNumber;
    }

    public int getLimitNumber() {
        return limitNumber;
    }

    public void setLimitNumber(int limitNumber) {
        this.limitNumber = limitNumber;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getConfigNo() {
        return configNo;
    }

    public void setConfigNo(String configNo) {
        this.configNo = configNo;
    }

    public boolean isOpenQueue() {
        return openQueue;
    }

    public void setOpenQueue(boolean openQueue) {
        this.openQueue = openQueue;
    }

    public boolean isEndQueue() {
        return endQueue;
    }

    public void setEndQueue(boolean endQueue) {
        this.endQueue = endQueue;
    }

    public Integer getQueueNumber() {
        return queueNumber;
    }

    public void setQueueNumber(Integer queueNumber) {
        this.queueNumber = queueNumber;
    }

    public int getRemainCount() {
        return remainCount;
    }

    public void setRemainCount(int remainCount) {
        this.remainCount = remainCount;
    }

}
