package com.jd.mallcoo.service.contract.dto.v1.querycvr.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;
import java.util.Dictionary;

/**
 * 通过商场ID+券模板ID查询券模板接口 实体
 */
@ApiModel("通过商场ID+券模板ID查询券模板接口 实体")
public class CVRByMallIDAndIDs {

    @ApiModelProperty(value = "券模板ID", required = false)
    private long CVRID;

    @ApiModelProperty(value = "券名称", required = false)
    private String Name;

    @ApiModelProperty(value = "副标题", required = false)
    private String Subtitle;

    @ApiModelProperty(value = "内容描述", required = false)
    private String Desc;

    @ApiModelProperty(value = "使用时段", required = false)
    private String PartTime;

    @ApiModelProperty(value = "商家电话", required = false)
    private String ConsumerHotline;

    @ApiModelProperty(value = "使用须知", required = false)
    private String UseDesc;

    @ApiModelProperty(value = "有效期", required = false)
    private String ExpDate;

    @ApiModelProperty(value = "适用商户", required = false)
    private Dictionary<String, String> ShopListDic;

    @ApiModelProperty(value = "卡券模板编号", required = false)
    private String RuleNo;

    @ApiModelProperty(value = "券种类（CardVoucherType枚举）", required = false)
    private int Type;

    @ApiModelProperty(value = "口令验证", required = false)
    private boolean IsPwdForVerify;

    @ApiModelProperty(value = "核销方（1:不用核销 2：商场 3：商家）（VerificationType枚举）", required = false)
    private int Verification;

    @ApiModelProperty(value = "有效期类别（IndateType枚举）", required = false)
    private int IndateType;

    @ApiModelProperty(value = "固定日期[开始]", required = false)
    private LocalDateTime FixedDateBegin;

    @ApiModelProperty(value = "固定日期[结束]", required = false)
    private LocalDateTime FixedDateEnd;

    @ApiModelProperty(value = "延后生效天数", required = false)
    private int DelayEffectiveDays;

    @ApiModelProperty(value = "延后生效天数的时分秒", required = false)
    private String DelayEffectiveTime;

    @ApiModelProperty(value = "有效天数", required = false)
    private int EffectiveDays;

    @ApiModelProperty(value = "有效天数的时分秒", required = false)
    private String EffectiveTime;

    @ApiModelProperty(value = "相对有效期周期类别（DateCycleType枚举）", required = false)
    private int DateCycleType;

    @ApiModelProperty(value = "是否第三方券", required = false)
    private boolean IsThirdVCode;

    @ApiModelProperty(value = "库存总数(大于等于0)", required = false)
    private int StoreCount;

    @ApiModelProperty(value = "剩余库存", required = false)
    private int StoreOverCount;

    public long getCVRID() {
        return CVRID;
    }

    public void setCVRID(long CVRID) {
        this.CVRID = CVRID;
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

    public String getDesc() {
        return Desc;
    }

    public void setDesc(String Desc) {
        this.Desc = Desc;
    }

    public String getPartTime() {
        return PartTime;
    }

    public void setPartTime(String PartTime) {
        this.PartTime = PartTime;
    }

    public String getConsumerHotline() {
        return ConsumerHotline;
    }

    public void setConsumerHotline(String ConsumerHotline) {
        this.ConsumerHotline = ConsumerHotline;
    }

    public String getUseDesc() {
        return UseDesc;
    }

    public void setUseDesc(String UseDesc) {
        this.UseDesc = UseDesc;
    }

    public String getExpDate() {
        return ExpDate;
    }

    public void setExpDate(String ExpDate) {
        this.ExpDate = ExpDate;
    }

    public Dictionary<String, String> getShopListDic() {
        return ShopListDic;
    }

    public void setShopListDic(Dictionary<String, String> ShopListDic) {
        this.ShopListDic = ShopListDic;
    }

    public String getRuleNo() {
        return RuleNo;
    }

    public void setRuleNo(String RuleNo) {
        this.RuleNo = RuleNo;
    }

    public int getType() {
        return Type;
    }

    public void setType(int Type) {
        this.Type = Type;
    }

    public boolean getIsPwdForVerify() {
        return IsPwdForVerify;
    }

    public void setIsPwdForVerify(boolean IsPwdForVerify) {
        this.IsPwdForVerify = IsPwdForVerify;
    }

    public int getVerification() {
        return Verification;
    }

    public void setVerification(int Verification) {
        this.Verification = Verification;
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

    public int getDelayEffectiveDays() {
        return DelayEffectiveDays;
    }

    public void setDelayEffectiveDays(int DelayEffectiveDays) {
        this.DelayEffectiveDays = DelayEffectiveDays;
    }

    public String getDelayEffectiveTime() {
        return DelayEffectiveTime;
    }

    public void setDelayEffectiveTime(String DelayEffectiveTime) {
        this.DelayEffectiveTime = DelayEffectiveTime;
    }

    public int getEffectiveDays() {
        return EffectiveDays;
    }

    public void setEffectiveDays(int EffectiveDays) {
        this.EffectiveDays = EffectiveDays;
    }

    public String getEffectiveTime() {
        return EffectiveTime;
    }

    public void setEffectiveTime(String EffectiveTime) {
        this.EffectiveTime = EffectiveTime;
    }

    public int getDateCycleType() {
        return DateCycleType;
    }

    public void setDateCycleType(int DateCycleType) {
        this.DateCycleType = DateCycleType;
    }

    public boolean getIsThirdVCode() {
        return IsThirdVCode;
    }

    public void setIsThirdVCode(boolean IsThirdVCode) {
        this.IsThirdVCode = IsThirdVCode;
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
}
