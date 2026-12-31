package com.jd.mallcoo.invitelease.service.core.client.game.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import java.util.List;

/**
 * 给用户增加机会参数
 * //
 * // 摘要:
 * //     唯一值
 * public string TracID { get; set; }
 * //
 * // 摘要:
 * //     商场ID
 * public long MallID { get; set; }
 * //
 * // 摘要:
 * //     渠道编号 1|白得
 * public int ChannelNo { get; set; }
 * //
 * // 摘要:
 * //     业务渠道ID
 * public string ChannelBusinessID { get; set; }
 * //
 * // 摘要:
 * //     业务渠道名称
 * public string ChannelBusinessName { get; set; }
 * //
 * // 摘要:
 * //     发放对象集合[多人次多活动]
 * public List<SendUserChance> SendUserChances { get; set; }
 */
public class UserAddChanceParam {
    
    @JsonProperty("TracID")
    private String tracId;
    
    @JsonProperty("MallID")
    private long mallId;
    
    @JsonProperty("ChannelNo")
    private int channelNo;
    
    @JsonProperty("ChannelBusinessID")
    private String channelBusinessId;
    
    @JsonProperty("ChannelBusinessName")
    private String channelBusinessName;
    
    @JsonProperty("SendUserChances")
    private List<SendUserChance> sendUserChances;
    
    @JsonProperty("CallUrl")
    private String callUrl = "";
    
    @JsonProperty("CustomFields")
    private String customFields = "";
    
    @JsonProperty("CustomRemark")
    private String customRemark = "";

    public String getTracId() {
        return tracId;
    }

    public void setTracId(String tracId) {
        this.tracId = tracId;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public int getChannelNo() {
        return channelNo;
    }

    public void setChannelNo(int channelNo) {
        this.channelNo = channelNo;
    }

    public String getChannelBusinessId() {
        return channelBusinessId;
    }

    public void setChannelBusinessId(String channelBusinessId) {
        this.channelBusinessId = channelBusinessId;
    }

    public String getChannelBusinessName() {
        return channelBusinessName;
    }

    public void setChannelBusinessName(String channelBusinessName) {
        this.channelBusinessName = channelBusinessName;
    }

    public List<SendUserChance> getSendUserChances() {
        return sendUserChances;
    }

    public void setSendUserChances(List<SendUserChance> sendUserChances) {
        this.sendUserChances = sendUserChances;
    }

    public String getCallUrl() {
        return callUrl;
    }

    public void setCallUrl(String callUrl) {
        this.callUrl = callUrl;
    }

    public String getCustomFields() {
        return customFields;
    }

    public void setCustomFields(String customFields) {
        this.customFields = customFields;
    }

    public String getCustomRemark() {
        return customRemark;
    }

    public void setCustomRemark(String customRemark) {
        this.customRemark = customRemark;
    }
}