package com.jd.mallcoo.tuan.task.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.common.enums.OperationMethod;
import com.jd.mallcoo.tuan.common.enums.ReceiveState;
import com.jd.mallcoo.tuan.task.core.client.dto.SendCouponUserInfo;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.ArrayList;
import java.util.List;

/**
 * 多券领取接口[参数]
 */
@Data
public class SendCouponParam {

    /**
     * 用户信息集合【必填】
     */
    @Schema(description = "用户信息集合【必填】")
    @JsonProperty("UserList")
    private List<SendCouponUserInfo> userList;

    /**
     * 集团ID【集团业务发券必填，否则请勿填写】
     */
    @Schema(description = "集团ID【集团业务发券必填，否则请勿填写】")
    @JsonProperty("GroupID")
    private Long groupID;

    /**
     * 商场ID【必填】
     */
    @Schema(description = "商场ID【必填】")
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 是否必须全部成功（如果此字段等于true，则有一张券发送失败则全部券都将发送失败）【必填】
     */
    @Schema(description = "是否必须全部成功（如果此字段等于true，则有一张券发送失败则全部券都将发送失败）【必填】")
    @JsonProperty("IsAllSuccess")
    private Boolean isAllSuccess;

    /**
     * 领取平台类型【必填】
     */
    @Schema(description = "领取平台类型【必填】")
    @JsonProperty("ChangePlatform")
    private Integer changePlatform;

    /**
     * 操作渠道【必填】
     */
    @Schema(description = "操作渠道【必填】")
    @JsonProperty("ChangeChannel")
    private Integer changeChannel;

    /**
     * 领取状态【必填】
     */
    @Schema(description = "领取状态【必填】")
    @JsonProperty("ReceiveState")
    private Integer receiveState;

    /**
     * 发券人ID【选填】
     */
    @Schema(description = "发券人ID【选填】")
    @JsonProperty("ChangePeopleID")
    private Long changePeopleID;

    /**
     * 发券人【选填】
     */
    @Schema(description = "发券人【选填】")
    @JsonProperty("ChangePeople")
    private String changePeople;

    /**
     * 发券商户ID（主动发券请务必照实填写（没有为0），用户手动领取请无视） 猫管家发券、后台发券、盒子发券、……
     */
    @Schema(description = "发券商户ID（主动发券请务必照实填写（没有为0），用户手动领取请无视） 猫管家发券、后台发券、盒子发券、……")
    @JsonProperty("SendShopID")
    private Long sendShopID;

    /**
     * 发券方（主动发券请务必照实填写，用户手动领取请无视） 猫管家发券、后台发券、盒子发券
     */
    @Schema(description = "发券方（主动发券请务必照实填写，用户手动领取请无视） 猫管家发券、后台发券、盒子发券")
    @JsonProperty("SendType")
    private Integer sendType;

    /**
     * 默认构造函数
     */
    public SendCouponParam() {
        this.userList = new ArrayList<>();
        this.receiveState = ReceiveState.Receive.getCode();
        this.sendShopID = 0L;
        this.sendType = OperationMethod.None.getCode();
    }
}
