package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity;

import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.JoinMallDto;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.JoinShopDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 获取可用券模板【输出】
 */
@ApiModel("获取可用券模板【输出】")
public class GetRules_Out {

    @ApiModelProperty(value = "卡券模板ID【券中心】", required = false)
    private long ID;

    @ApiModelProperty(value = "券平台的券模板ID，由券模块提供", required = false)
    private long PlatformID;

    @ApiModelProperty(value = "券平台名称，如“猫酷券”", required = false)
    private String PlatformName;

    @ApiModelProperty(value = "卡券模板编号(券中心)", required = false)
    private String RuleNo;

    @ApiModelProperty(value = "卡券模板编号(各券平台自己的编号)", required = false)
    private String PlatformRuleNo;

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "券名称(标题)", required = false)
    private String Name;

    @ApiModelProperty(value = "副标题", required = false)
    private String Subtitle;

    @ApiModelProperty(value = "卡券类型（CardVoucherType枚举）", required = false)
    private int Type;

    @ApiModelProperty(value = "类型名称", required = false)
    private String TypeName;

    @ApiModelProperty(value = "单张成本[元]", required = false)
    private double SingleCosts;

    @ApiModelProperty(value = "单张补贴【元】", required = false)
    private double Subsidy;

    @ApiModelProperty(value = "减免金额【代金券专用】", required = false)
    private Double ReduceMoney;

    @ApiModelProperty(value = "抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】", required = false)
    private Double Deductible;

    @ApiModelProperty(value = "折扣额度【折扣券专用】", required = false)
    private Double DiscountAmount;

    @ApiModelProperty(value = "核销方（1:不用核销 2：商场 3：商家）（VerificationType枚举）", required = false)
    private int Verification;

    @ApiModelProperty(value = "如果核销放是商家，此处存储商家ID集合", required = false)
    private List<Long> ShopIDList;

    @ApiModelProperty(value = "如果核销放是商家，此处存储商家名称集合", required = false)
    private String ShopNameList;

    @ApiModelProperty(value = "有效期（拼接后的描述）", required = false)
    private String YXQ;

    @ApiModelProperty(value = "优惠内容", required = false)
    private String Desc;

    @ApiModelProperty(value = "库存总数(大于等于0)", required = false)
    private int StoreCount;

    @ApiModelProperty(value = "剩余库存", required = false)
    private int StoreOverCount;

    @ApiModelProperty(value = "是否第三方券", required = false)
    private boolean IsThirdVCode;

    @ApiModelProperty(value = "是否开启口令核销", required = false)
    private boolean IsPwdForVerify;

    @ApiModelProperty(value = "商场或商家名称", required = false)
    private String MallOrShopName;

    @ApiModelProperty(value = "适用商场集合", required = false)
    private List<JoinMallDto> JoinMallList;

    @ApiModelProperty(value = "参与商家集合（核销商户）", required = false)
    private List<JoinShopDto> JoinShopList;

    @ApiModelProperty(value = "抵用金额(元)", required = false)
    private double InsteadMoney;

    @ApiModelProperty(value = "抵消时常(分钟)", required = false)
    private long InsteadTime;

    @ApiModelProperty(value = "最后修改人名称", required = false)
    private String UpdateName;

    @ApiModelProperty(value = "最后修改时间", required = false)
    private LocalDateTime UpdateTime;

    @ApiModelProperty(value = "微信审核状态", required = false)
    private int WXCheckState;

    @ApiModelProperty(value = "微信审核状态描述", required = false)
    private String StatuName;

    @ApiModelProperty(value = "券模板有效期类别（IndateType枚举）", required = false)
    private int IndateType;

    @ApiModelProperty(value = "券模板有效期开始时间【仅当 IndateType = 2 时有值】", required = false)
    private LocalDateTime FixedDateBegin;

    @ApiModelProperty(value = "券模板有效期结束时间【仅当 IndateType = 2 时有值】", required = false)
    private LocalDateTime FixedDateEnd;

    @ApiModelProperty(value = "集团ID【集团券有值】", required = false)
    private long GroupID;

    @ApiModelProperty(value = "集团券模板ID【仅集团券模板分配到商场去的此列有值】", required = false)
    private long GroupRuleID;

    @ApiModelProperty(value = "集团券模板编号【仅集团券模板分配到商场去的此列有值】", required = false)
    private String GroupRuleNo;

    @ApiModelProperty(value = "券所属层级（LevelType枚举）", required = false)
    private int LevelType;

    @ApiModelProperty(value = "券层级创建类别（CreateLevelType枚举）", required = false)
    private int CreateLevelType;

    @ApiModelProperty(value = "商户ID（商户券有值）", required = false)
    private long ShopID;

    @ApiModelProperty(value = "创建时间", required = false)
    private LocalDateTime CreateTime;

    public long getID() {
        return ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    public long getPlatformID() {
        return PlatformID;
    }

    public void setPlatformID(long PlatformID) {
        this.PlatformID = PlatformID;
    }

    public String getPlatformName() {
        return PlatformName;
    }

    public void setPlatformName(String PlatformName) {
        this.PlatformName = PlatformName;
    }

    public String getRuleNo() {
        return RuleNo;
    }

    public void setRuleNo(String RuleNo) {
        this.RuleNo = RuleNo;
    }

    public String getPlatformRuleNo() {
        return PlatformRuleNo;
    }

    public void setPlatformRuleNo(String PlatformRuleNo) {
        this.PlatformRuleNo = PlatformRuleNo;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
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

    public int getType() {
        return Type;
    }

    public void setType(int Type) {
        this.Type = Type;
    }

    public String getTypeName() {
        return TypeName;
    }

    public void setTypeName(String TypeName) {
        this.TypeName = TypeName;
    }

    public double getSingleCosts() {
        return SingleCosts;
    }

    public void setSingleCosts(double SingleCosts) {
        this.SingleCosts = SingleCosts;
    }

    public double getSubsidy() {
        return Subsidy;
    }

    public void setSubsidy(double Subsidy) {
        this.Subsidy = Subsidy;
    }

    public Double getReduceMoney() {
        return ReduceMoney;
    }

    public void setReduceMoney(Double ReduceMoney) {
        this.ReduceMoney = ReduceMoney;
    }

    public Double getDeductible() {
        return Deductible;
    }

    public void setDeductible(Double Deductible) {
        this.Deductible = Deductible;
    }

    public Double getDiscountAmount() {
        return DiscountAmount;
    }

    public void setDiscountAmount(Double DiscountAmount) {
        this.DiscountAmount = DiscountAmount;
    }

    public int getVerification() {
        return Verification;
    }

    public void setVerification(int Verification) {
        this.Verification = Verification;
    }

    public List<Long> getShopIDList() {
        return ShopIDList;
    }

    public void setShopIDList(List<Long> ShopIDList) {
        this.ShopIDList = ShopIDList;
    }

    public String getShopNameList() {
        return ShopNameList;
    }

    public void setShopNameList(String ShopNameList) {
        this.ShopNameList = ShopNameList;
    }

    public String getYXQ() {
        return YXQ;
    }

    public void setYXQ(String YXQ) {
        this.YXQ = YXQ;
    }

    public String getDesc() {
        return Desc;
    }

    public void setDesc(String Desc) {
        this.Desc = Desc;
    }

    public int getStoreCount() {
        return StoreCount;
    }

    public void setStoreCount(int StoreCount) {
        this.StoreCount = StoreCount;
    }

    public int getStoreOverCount() {
        return StoreOverCount;
    }

    public void setStoreOverCount(int StoreOverCount) {
        this.StoreOverCount = StoreOverCount;
    }

    public boolean getIsThirdVCode() {
        return IsThirdVCode;
    }

    public void setIsThirdVCode(boolean IsThirdVCode) {
        this.IsThirdVCode = IsThirdVCode;
    }

    public boolean getIsPwdForVerify() {
        return IsPwdForVerify;
    }

    public void setIsPwdForVerify(boolean IsPwdForVerify) {
        this.IsPwdForVerify = IsPwdForVerify;
    }

    public String getMallOrShopName() {
        return MallOrShopName;
    }

    public void setMallOrShopName(String MallOrShopName) {
        this.MallOrShopName = MallOrShopName;
    }

    public List<JoinMallDto> getJoinMallList() {
        return JoinMallList;
    }

    public void setJoinMallList(List<JoinMallDto> JoinMallList) {
        this.JoinMallList = JoinMallList;
    }

    public List<JoinShopDto> getJoinShopList() {
        return JoinShopList;
    }

    public void setJoinShopList(List<JoinShopDto> JoinShopList) {
        this.JoinShopList = JoinShopList;
    }

    public double getInsteadMoney() {
        return InsteadMoney;
    }

    public void setInsteadMoney(double InsteadMoney) {
        this.InsteadMoney = InsteadMoney;
    }

    public long getInsteadTime() {
        return InsteadTime;
    }

    public void setInsteadTime(long InsteadTime) {
        this.InsteadTime = InsteadTime;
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

    public int getWXCheckState() {
        return WXCheckState;
    }

    public void setWXCheckState(int WXCheckState) {
        this.WXCheckState = WXCheckState;
    }

    public String getStatuName() {
        return StatuName;
    }

    public void setStatuName(String StatuName) {
        this.StatuName = StatuName;
    }

    public int getIndateType() {
        return IndateType;
    }

    public void setIndateType(int IndateType) {
        this.IndateType = IndateType;
    }

    public LocalDateTime getFixedDateBegin() {
        return FixedDateBegin;
    }

    public void setFixedDateBegin(LocalDateTime FixedDateBegin) {
        this.FixedDateBegin = FixedDateBegin;
    }

    public LocalDateTime getFixedDateEnd() {
        return FixedDateEnd;
    }

    public void setFixedDateEnd(LocalDateTime FixedDateEnd) {
        this.FixedDateEnd = FixedDateEnd;
    }

    public long getGroupID() {
        return GroupID;
    }

    public void setGroupID(long GroupID) {
        this.GroupID = GroupID;
    }

    public long getGroupRuleID() {
        return GroupRuleID;
    }

    public void setGroupRuleID(long GroupRuleID) {
        this.GroupRuleID = GroupRuleID;
    }

    public String getGroupRuleNo() {
        return GroupRuleNo;
    }

    public void setGroupRuleNo(String GroupRuleNo) {
        this.GroupRuleNo = GroupRuleNo;
    }

    public int getLevelType() {
        return LevelType;
    }

    public void setLevelType(int LevelType) {
        this.LevelType = LevelType;
    }

    public int getCreateLevelType() {
        return CreateLevelType;
    }

    public void setCreateLevelType(int CreateLevelType) {
        this.CreateLevelType = CreateLevelType;
    }

    public long getShopID() {
        return ShopID;
    }

    public void setShopID(long ShopID) {
        this.ShopID = ShopID;
    }

    public LocalDateTime getCreateTime() {
        return CreateTime;
    }

    public void setCreateTime(LocalDateTime CreateTime) {
        this.CreateTime = CreateTime;
    }

    public GetRules_Out() {
        this.ShopIDList = new ArrayList<>();
    }
}
