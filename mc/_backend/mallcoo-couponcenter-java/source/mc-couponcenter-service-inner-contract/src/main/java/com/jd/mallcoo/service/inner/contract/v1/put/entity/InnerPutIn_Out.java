package com.jd.mallcoo.service.inner.contract.v1.put.entity;

import java.time.LocalDateTime;
import java.util.List;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 卡券投放返回实体
 */
@ApiModel("卡券投放返回实体")
public class InnerPutIn_Out {

    @ApiModelProperty(value = "卡券模板ID", required = false)
    private long CardVoucherRuleID;

    @ApiModelProperty(value = "卡券模板编号（各券模块自己的编号（前提是不允许重复））", required = false)
    private String CardVoucherRuleNo;

    @ApiModelProperty(value = "券名称(标题)", required = false)
    private String Name;

    @ApiModelProperty(value = "副标题", required = false)
    private String Subtitle;

    @ApiModelProperty(value = "投放ID", required = false)
    private long PutInID;

    @ApiModelProperty(value = "卡券类型", required = false)
    private int Type;

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "投放渠道ID", required = false)
    private long PutInChannelID;

    @ApiModelProperty(value = "投放渠道编号", required = false)
    private String PutInChannelNo;

    @ApiModelProperty(value = "投放渠道名称", required = false)
    private String PutInChannelName;

    @ApiModelProperty(value = "库存总数(大于等于0)", required = false)
    private int StoreCount;

    @ApiModelProperty(value = "剩余库存", required = false)
    private int StoreOverGount;

    @ApiModelProperty(value = "撤销数量", required = false)
    private int CancelCount;

    @ApiModelProperty(value = "操作库存（新增时是新增的库存、修改时是修改的库存（正数+，复数-）、删除时是退还的库存）", required = false)
    private int OperationCount;

    @ApiModelProperty(value = "第三方ID", required = false)
    private String ThirdPartyID;

    @ApiModelProperty(value = "第三方名称", required = false)
    private String ThirdPartyName;

    @ApiModelProperty(value = "第三方ID子项ID(比如优惠的奖励计划ID)", required = false)
    private String ThirdPartyItemID;

    @ApiModelProperty(value = "每人最多领取数量（输入数字正整数）", required = false)
    private int EPMaxGet;

    @ApiModelProperty(value = "是否开启每人无限领取", required = false)
    private boolean IsEPMaxGetInfinite;

    @ApiModelProperty(value = "每日最多领取数量（输入数字正整数）", required = false)
    private int EDMaxGet;

    @ApiModelProperty(value = "是否开启每日无限领取", required = false)
    private boolean IsEDMaxGetInfinite;

    @ApiModelProperty(value = "每人每日最多领取数量（输入数字正整数）", required = false)
    private int EPEDMaxGet;

    @ApiModelProperty(value = "是否开启每人每日无限领取（加?是为了兼容老的数据和操作）", required = false)
    private Boolean IsEPEDMaxGetInfinite;

    @ApiModelProperty(value = "支持的能力集合（SupportAbility枚举）", required = false)
    private List<Integer> IncludeSupportList;

    @ApiModelProperty(value = "创建人ID", required = false)
    private long CreateID;

    @ApiModelProperty(value = "创建人名称", required = false)
    private String CreateName;

    @ApiModelProperty(value = "创建时间", required = false)
    private LocalDateTime CreateTime;

    @ApiModelProperty(value = "最后修改人ID[后台用户]", required = false)
    private long UpdateID;

    @ApiModelProperty(value = "最后修改人名称[后台用户]", required = false)
    private String UpdateName;

    @ApiModelProperty(value = "最后修改时间", required = false)
    private LocalDateTime UpdateTime;

    @ApiModelProperty(value = "状态", required = false)
    private int State;

    public long getCardVoucherRuleID() {
        return CardVoucherRuleID;
    }

    public void setCardVoucherRuleID(long CardVoucherRuleID) {
        this.CardVoucherRuleID = CardVoucherRuleID;
    }

    public String getCardVoucherRuleNo() {
        return CardVoucherRuleNo;
    }

    public void setCardVoucherRuleNo(String CardVoucherRuleNo) {
        this.CardVoucherRuleNo = CardVoucherRuleNo;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getSubtitle() {
        return Subtitle;
    }

    public void setSubtitle(String Subtitle) {
        this.Subtitle = Subtitle;
    }

    public long getPutInID() {
        return PutInID;
    }

    public void setPutInID(long PutInID) {
        this.PutInID = PutInID;
    }

    public int getType() {
        return Type;
    }

    public void setType(int Type) {
        this.Type = Type;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public long getPutInChannelID() {
        return PutInChannelID;
    }

    public void setPutInChannelID(long PutInChannelID) {
        this.PutInChannelID = PutInChannelID;
    }

    public String getPutInChannelNo() {
        return PutInChannelNo;
    }

    public void setPutInChannelNo(String PutInChannelNo) {
        this.PutInChannelNo = PutInChannelNo;
    }

    public String getPutInChannelName() {
        return PutInChannelName;
    }

    public void setPutInChannelName(String PutInChannelName) {
        this.PutInChannelName = PutInChannelName;
    }

    public int getStoreCount() {
        return StoreCount;
    }

    public void setStoreCount(int StoreCount) {
        this.StoreCount = StoreCount;
    }

    public int getStoreOverGount() {
        return StoreOverGount;
    }

    public void setStoreOverGount(int StoreOverGount) {
        this.StoreOverGount = StoreOverGount;
    }

    public int getCancelCount() {
        return CancelCount;
    }

    public void setCancelCount(int CancelCount) {
        this.CancelCount = CancelCount;
    }

    public int getOperationCount() {
        return OperationCount;
    }

    public void setOperationCount(int OperationCount) {
        this.OperationCount = OperationCount;
    }

    public String getThirdPartyID() {
        return ThirdPartyID;
    }

    public void setThirdPartyID(String ThirdPartyID) {
        this.ThirdPartyID = ThirdPartyID;
    }

    public String getThirdPartyName() {
        return ThirdPartyName;
    }

    public void setThirdPartyName(String ThirdPartyName) {
        this.ThirdPartyName = ThirdPartyName;
    }

    public String getThirdPartyItemID() {
        return ThirdPartyItemID;
    }

    public void setThirdPartyItemID(String ThirdPartyItemID) {
        this.ThirdPartyItemID = ThirdPartyItemID;
    }

    public int getEPMaxGet() {
        return EPMaxGet;
    }

    public void setEPMaxGet(int EPMaxGet) {
        this.EPMaxGet = EPMaxGet;
    }

    public boolean getIsEPMaxGetInfinite() {
        return IsEPMaxGetInfinite;
    }

    public void setIsEPMaxGetInfinite(boolean IsEPMaxGetInfinite) {
        this.IsEPMaxGetInfinite = IsEPMaxGetInfinite;
    }

    public int getEDMaxGet() {
        return EDMaxGet;
    }

    public void setEDMaxGet(int EDMaxGet) {
        this.EDMaxGet = EDMaxGet;
    }

    public boolean getIsEDMaxGetInfinite() {
        return IsEDMaxGetInfinite;
    }

    public void setIsEDMaxGetInfinite(boolean IsEDMaxGetInfinite) {
        this.IsEDMaxGetInfinite = IsEDMaxGetInfinite;
    }

    public int getEPEDMaxGet() {
        return EPEDMaxGet;
    }

    public void setEPEDMaxGet(int EPEDMaxGet) {
        this.EPEDMaxGet = EPEDMaxGet;
    }

    public Boolean getIsEPEDMaxGetInfinite() {
        return IsEPEDMaxGetInfinite;
    }

    public void setIsEPEDMaxGetInfinite(Boolean IsEPEDMaxGetInfinite) {
        this.IsEPEDMaxGetInfinite = IsEPEDMaxGetInfinite;
    }

    public List<Integer> getIncludeSupportList() {
        return IncludeSupportList;
    }

    public void setIncludeSupportList(List<Integer> IncludeSupportList) {
        this.IncludeSupportList = IncludeSupportList;
    }

    public long getCreateID() {
        return CreateID;
    }

    public void setCreateID(long CreateID) {
        this.CreateID = CreateID;
    }

    public String getCreateName() {
        return CreateName;
    }

    public void setCreateName(String CreateName) {
        this.CreateName = CreateName;
    }

    public LocalDateTime getCreateTime() {
        return CreateTime;
    }

    public void setCreateTime(LocalDateTime CreateTime) {
        this.CreateTime = CreateTime;
    }

    public long getUpdateID() {
        return UpdateID;
    }

    public void setUpdateID(long UpdateID) {
        this.UpdateID = UpdateID;
    }

    public String getUpdateName() {
        return UpdateName;
    }

    public void setUpdateName(String UpdateName) {
        this.UpdateName = UpdateName;
    }

    public LocalDateTime getUpdateTime() {
        return UpdateTime;
    }

    public void setUpdateTime(LocalDateTime UpdateTime) {
        this.UpdateTime = UpdateTime;
    }

    public int getState() {
        return State;
    }

    public void setState(int State) {
        this.State = State;
    }
}
