package com.jd.mallcoo.service.contract.dto.v1.lifecycle.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 根据券ID或VCode获取其对应的所有生命周期的列表 实体
 */
@ApiModel("根据券ID或VCode获取其对应的所有生命周期的列表 实体")
public class GetListByIDOrVCode_Out {

    @ApiModelProperty(value = "主键", required = false)
    private String ID;

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "操作商场ID【变更券生命的商场ID】", required = false)
    private long OperatMallID;

    @ApiModelProperty(value = "操作商场名称【变更券生命的商场名称】注：核销时此列一定要传值", required = false)
    private String OperatMallName;

    @ApiModelProperty(value = "商户ID（没值是0）", required = false)
    private long ShopID;

    @ApiModelProperty(value = "商户Name", required = false)
    private String ShopName;

    @ApiModelProperty(value = "操作方(OperationMethod枚举)", required = false)
    private int OperationType;

    @ApiModelProperty(value = "卡券模板ID（新增）", required = false)
    private long CardVoucherRuleID;

    @ApiModelProperty(value = "卡券ID", required = false)
    private long CardVoucherInfoID;

    @ApiModelProperty(value = "用户ID", required = false)
    private long UserID;

    @ApiModelProperty(value = "之前的用户ID", required = false)
    private long UserIDOld;

    @ApiModelProperty(value = "撤销原因状态（1：其他;2：由于服务人员失误，多核销了一张；3：核销错了，应该核销其他的券；）（CancelType枚举）", required = false)
    private List<Integer> CancelTypeList;

    @ApiModelProperty(value = "撤销核销原因描述", required = false)
    private String CancelDesc;

    @ApiModelProperty(value = "变更类型 领取/核销/过期/撤销核销/退回/冻结/删除（CouponChangeType枚举）", required = false)
    private int ChangeType;

    @ApiModelProperty(value = "变更时间", required = false)
    private LocalDateTime ChangeTime;

    @ApiModelProperty(value = "变更渠道（CouponChangeChannelV2枚举）", required = false)
    private int ChangeChannel;

    @ApiModelProperty(value = "变更人ID", required = false)
    private long ChangePeopleID;

    @ApiModelProperty(value = "变更人", required = false)
    private String ChangePeople;

    @ApiModelProperty(value = "变更平台 Web/IOS/Adnroid（CouponChangePlatformV2枚举）", required = false)
    private int ChangePlatform;

    public String getID() {
        return ID;
    }

    public void setID(String ID) {
        this.ID = ID;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getOperatMallID() {
        return OperatMallID;
    }

    public void setOperatMallID(long operatMallID) {
        OperatMallID = operatMallID;
    }

    public String getOperatMallName() {
        return OperatMallName;
    }

    public void setOperatMallName(String operatMallName) {
        OperatMallName = operatMallName;
    }

    public long getShopID() {
        return ShopID;
    }

    public void setShopID(long shopID) {
        ShopID = shopID;
    }

    public String getShopName() {
        return ShopName;
    }

    public void setShopName(String shopName) {
        ShopName = shopName;
    }

    public int getOperationType() {
        return OperationType;
    }

    public void setOperationType(int operationType) {
        OperationType = operationType;
    }

    public long getCardVoucherRuleID() {
        return CardVoucherRuleID;
    }

    public void setCardVoucherRuleID(long cardVoucherRuleID) {
        CardVoucherRuleID = cardVoucherRuleID;
    }

    public long getCardVoucherInfoID() {
        return CardVoucherInfoID;
    }

    public void setCardVoucherInfoID(long cardVoucherInfoID) {
        CardVoucherInfoID = cardVoucherInfoID;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long userID) {
        UserID = userID;
    }

    public long getUserIDOld() {
        return UserIDOld;
    }

    public void setUserIDOld(long userIDOld) {
        UserIDOld = userIDOld;
    }

    public List<Integer> getCancelTypeList() {
        return CancelTypeList;
    }

    public void setCancelTypeList(List<Integer> cancelTypeList) {
        CancelTypeList = cancelTypeList;
    }

    public String getCancelDesc() {
        return CancelDesc;
    }

    public void setCancelDesc(String cancelDesc) {
        CancelDesc = cancelDesc;
    }

    public int getChangeType() {
        return ChangeType;
    }

    public void setChangeType(int changeType) {
        ChangeType = changeType;
    }

    public LocalDateTime getChangeTime() {
        return ChangeTime;
    }

    public void setChangeTime(LocalDateTime changeTime) {
        ChangeTime = changeTime;
    }

    public int getChangeChannel() {
        return ChangeChannel;
    }

    public void setChangeChannel(int changeChannel) {
        ChangeChannel = changeChannel;
    }

    public long getChangePeopleID() {
        return ChangePeopleID;
    }

    public void setChangePeopleID(long changePeopleID) {
        ChangePeopleID = changePeopleID;
    }

    public String getChangePeople() {
        return ChangePeople;
    }

    public void setChangePeople(String changePeople) {
        ChangePeople = changePeople;
    }

    public int getChangePlatform() {
        return ChangePlatform;
    }

    public void setChangePlatform(int changePlatform) {
        ChangePlatform = changePlatform;
    }
}
