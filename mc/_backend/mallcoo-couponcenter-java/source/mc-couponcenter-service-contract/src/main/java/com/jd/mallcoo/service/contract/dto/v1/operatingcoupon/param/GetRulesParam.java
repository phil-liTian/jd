package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 获取可用券模板入参[参数]
 */
@ApiModel("获取可用券模板入参[参数]")
public class GetRulesParam {

    @ApiModelProperty(value = "集团ID【集团业务必填，否则请勿传入】", required = false)
    private long GroupID;

    @ApiModelProperty(value = "商场ID【商场和商家业务必填，集团业务请勿传入】", required = false)
    private long MallID;

    @ApiModelProperty(value = "商家ID【商家业务必填，集团业务请勿传入】", required = false)
    private long ShopID;

    @ApiModelProperty(value = "券平台类别", required = false)
    private int PlatformType;

    @ApiModelProperty(value = "券模板名称（标题）", required = false)
    private String Name;

    @ApiModelProperty(value = "券模板编号(各券模块自己的编号)", required = false)
    private String PlatformRuleNo;

    @ApiModelProperty(value = "每页数量，默认为10", required = true)
    private int pageSize;

    @ApiModelProperty(value = "分页 页码，默认为1", required = true)
    private int pageIndex;

    @ApiModelProperty(value = "卡券类型【猫酷券专用，传入枚举值，逗号隔开，例\"1,4,5\",可空\"\" Vouchers|1，DiscountCoupon|2，ExchangeVoucher|3，Coupon|4，ParkingTicket|5，BuyCoupons|6，EntranceVoucher|7】", required = false)
    private String Type;

    @ApiModelProperty(value = "核销方【猫酷券专用，传入枚举值，只能传一个。默认为0，表示不限制】 1:不用核销 2：商场 3：商家）", required = false)
    private int Verification;

    @ApiModelProperty(value = "券模板状态", required = false)
    private int CardVoucherRuleStatus;

    @ApiModelProperty(value = "是否仅获取有效可用的数据", required = false)
    private boolean isOnlyValidData;

    @ApiModelProperty(value = "集团券模板编号", required = false)
    private String GroupRuleNo;

    @ApiModelProperty(value = "所属方类别（查询用）（BlevelType枚举）", required = false)
    private int BlevelType;

    @ApiModelProperty(value = "支持的适用业务集合", required = false)
    private List<Integer> ApplyChannelList;

    @ApiModelProperty(value = "创建时间-开始时间", required = false)
    private LocalDateTime CreateTimeStart;

    @ApiModelProperty(value = "创建时间-结束时间", required = false)
    private LocalDateTime CreateTimeEnd;

    @ApiModelProperty(value = "修改时间-开始时间", required = false)
    private LocalDateTime UpdateTimeStart;

    @ApiModelProperty(value = "修改时间-结束时间", required = false)
    private LocalDateTime UpdateTimeEnd;

    public long getGroupID() {
        return GroupID;
    }

    public void setGroupID(long groupID) {
        GroupID = groupID;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public long getShopID() {
        return ShopID;
    }

    public void setShopID(long shopID) {
        ShopID = shopID;
    }

    public int getPlatformType() {
        return PlatformType;
    }

    public void setPlatformType(int platformType) {
        PlatformType = platformType;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getPlatformRuleNo() {
        return PlatformRuleNo;
    }

    public void setPlatformRuleNo(String platformRuleNo) {
        PlatformRuleNo = platformRuleNo;
    }

    public int getPageSize() {
        return pageSize;
    }

    public void setPageSize(int pageSize) {
        this.pageSize = pageSize;
    }

    public int getPageIndex() {
        return pageIndex;
    }

    public void setPageIndex(int pageIndex) {
        this.pageIndex = pageIndex;
    }

    public String getType() {
        return Type;
    }

    public void setType(String type) {
        Type = type;
    }

    public int getVerification() {
        return Verification;
    }

    public void setVerification(int verification) {
        Verification = verification;
    }

    public int getCardVoucherRuleStatus() {
        return CardVoucherRuleStatus;
    }

    public void setCardVoucherRuleStatus(int cardVoucherRuleStatus) {
        CardVoucherRuleStatus = cardVoucherRuleStatus;
    }

    public boolean getIsOnlyValidData() {
        return isOnlyValidData;
    }

    public void setIsOnlyValidData(boolean isOnlyValidData) {
        this.isOnlyValidData = isOnlyValidData;
    }

    public String getGroupRuleNo() {
        return GroupRuleNo;
    }

    public void setGroupRuleNo(String groupRuleNo) {
        GroupRuleNo = groupRuleNo;
    }

    public int getBlevelType() {
        return BlevelType;
    }

    public void setBlevelType(int blevelType) {
        BlevelType = blevelType;
    }

    public List<Integer> getApplyChannelList() {
        return ApplyChannelList;
    }

    public void setApplyChannelList(List<Integer> applyChannelList) {
        ApplyChannelList = applyChannelList;
    }

    public LocalDateTime getCreateTimeStart() {
        return CreateTimeStart;
    }

    public void setCreateTimeStart(LocalDateTime createTimeStart) {
        CreateTimeStart = createTimeStart;
    }

    public LocalDateTime getCreateTimeEnd() {
        return CreateTimeEnd;
    }

    public void setCreateTimeEnd(LocalDateTime createTimeEnd) {
        CreateTimeEnd = createTimeEnd;
    }

    public LocalDateTime getUpdateTimeStart() {
        return UpdateTimeStart;
    }

    public void setUpdateTimeStart(LocalDateTime updateTimeStart) {
        UpdateTimeStart = updateTimeStart;
    }

    public LocalDateTime getUpdateTimeEnd() {
        return UpdateTimeEnd;
    }

    public void setUpdateTimeEnd(LocalDateTime updateTimeEnd) {
        UpdateTimeEnd = updateTimeEnd;
    }

    public GetRulesParam() {
        pageSize = 10;
        pageIndex = 1;
        Verification = 0;
        PlatformType = 1; // 默认为猫酷券
        isOnlyValidData = false;
        BlevelType = 4; // BlevelType.Mall_GroupToMall_ShopToMall
    }
}
