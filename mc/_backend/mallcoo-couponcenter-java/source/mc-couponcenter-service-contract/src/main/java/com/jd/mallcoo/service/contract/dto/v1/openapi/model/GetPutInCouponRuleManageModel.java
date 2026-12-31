package com.jd.mallcoo.service.contract.dto.v1.openapi.model;

import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.DailyPartTimeDto;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.JoinShopDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;
import java.time.Duration;
import java.util.List;

/**
 * [获取券模板与对应投放库存信息接口]返回结果
 */
@ApiModel("[获取券模板与对应投放库存信息接口]返回结果")
public class GetPutInCouponRuleManageModel {

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "商场名称", required = false)
    private String MallName;

    @ApiModelProperty(value = "投放ID", required = false)
    private String PICMID;

    @ApiModelProperty(value = "库存总数(大于等于0)", required = false)
    private int StoreCount;

    @ApiModelProperty(value = "剩余库存", required = false)
    private int StoreOverGount;

    @ApiModelProperty(value = "每人最多领取数量（输入数字正整数）", required = false)
    private int EPMaxGet;

    @ApiModelProperty(value = "是否开启每人无限领取", required = false)
    private boolean IsEPMaxGetInfinite;

    @ApiModelProperty(value = "每日最多领取数量（输入数字正整数）", required = false)
    private int EDMaxGet;

    @ApiModelProperty(value = "是否开启每日无限领取", required = false)
    private boolean IsEDMaxGetInfinite;

    @ApiModelProperty(value = "每日最多领取数量剩余（输入数字正整数）", required = false)
    private int EDMaxGetOverplus;

    @ApiModelProperty(value = "卡券模板编号", required = false)
    private String CouponRuleNo;

    @ApiModelProperty(value = "券标题(名称)", required = false)
    private String CouponName;

    @ApiModelProperty(value = "券副标题", required = false)
    private String CouponSubtitle;

    @ApiModelProperty(value = "卡券类型（CardVoucherType枚举）", required = false)
    private int CouponType;

    @ApiModelProperty(value = "简介", required = false)
    private String CouponDesc;

    @ApiModelProperty(value = "客服电话", required = false)
    private String ConsumerHotline;

    @ApiModelProperty(value = "有效期是否为空[true:没有有效期;false:有有效期]", required = false)
    private boolean IsEmptyValidityDate;

    @ApiModelProperty(value = "是否固定日期", required = false)
    private boolean IsFixedDate;

    @ApiModelProperty(value = "有效期类别（IndateType枚举）", required = false)
    private int IndateType;

    @ApiModelProperty(value = "固定日期[开始]", required = false)
    private LocalDateTime FixedDateBegin;

    @ApiModelProperty(value = "固定日期[结束]", required = false)
    private LocalDateTime FixedDateEnd;

    @ApiModelProperty(value = "延后生效天数", required = false)
    private int DelayEffectiveDays;

    @ApiModelProperty(value = "延后生效天数的时分秒", required = false)
    private Duration DelayEffectiveTime;

    @ApiModelProperty(value = "有效天数", required = false)
    private int EffectiveDays;

    @ApiModelProperty(value = "有效天数的时分秒", required = false)
    private Duration EffectiveTime;

    @ApiModelProperty(value = "相对有效期周期类别（DateCycleType枚举）", required = false)
    private int DateCycleType;

    @ApiModelProperty(value = "可用时段集合(存储：1 [代表周一]，2 [代表周二]...)", required = false)
    private List<Integer> PartTimeList;

    @ApiModelProperty(value = "核销方（1:不用核销 2：商场 3：商家）", required = false)
    private int Verification;

    @ApiModelProperty(value = "参与商家集合（核销商户）", required = false)
    private List<JoinShopDto> JoinShopList;

    @ApiModelProperty(value = "是否开启口令验证", required = false)
    private boolean IsPwdForVerify;

    @ApiModelProperty(value = "展示类型 二维码|1 条形码|2（CouponShowType枚举）", required = false)
    private int ShowType;

    @ApiModelProperty(value = "每日可用时段", required = false)
    private List<DailyPartTimeDto> DPTList;

    @ApiModelProperty(value = "操作提示(例如：到店请主动出示券，由店员核销。)", required = false)
    private String OperationTips;

    @ApiModelProperty(value = "使用须知(请包含兑换的具体时间（几点到几点），兑换的地点，与注意事项)", required = false)
    private String UseDesc;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public String getMallName() {
        return MallName;
    }

    public void setMallName(String mallName) {
        MallName = mallName;
    }

    public String getPICMID() {
        return PICMID;
    }

    public void setPICMID(String PICMID) {
        this.PICMID = PICMID;
    }

    public int getStoreCount() {
        return StoreCount;
    }

    public void setStoreCount(int storeCount) {
        StoreCount = storeCount;
    }

    public int getStoreOverGount() {
        return StoreOverGount;
    }

    public void setStoreOverGount(int storeOverGount) {
        StoreOverGount = storeOverGount;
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

    public void setIsEPMaxGetInfinite(boolean isEPMaxGetInfinite) {
        IsEPMaxGetInfinite = isEPMaxGetInfinite;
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

    public void setIsEDMaxGetInfinite(boolean isEDMaxGetInfinite) {
        IsEDMaxGetInfinite = isEDMaxGetInfinite;
    }

    public int getEDMaxGetOverplus() {
        return EDMaxGetOverplus;
    }

    public void setEDMaxGetOverplus(int EDMaxGetOverplus) {
        this.EDMaxGetOverplus = EDMaxGetOverplus;
    }

    public String getCouponRuleNo() {
        return CouponRuleNo;
    }

    public void setCouponRuleNo(String couponRuleNo) {
        CouponRuleNo = couponRuleNo;
    }

    public String getCouponName() {
        return CouponName;
    }

    public void setCouponName(String couponName) {
        CouponName = couponName;
    }

    public String getCouponSubtitle() {
        return CouponSubtitle;
    }

    public void setCouponSubtitle(String couponSubtitle) {
        CouponSubtitle = couponSubtitle;
    }

    public int getCouponType() {
        return CouponType;
    }

    public void setCouponType(int couponType) {
        CouponType = couponType;
    }

    public String getCouponDesc() {
        return CouponDesc;
    }

    public void setCouponDesc(String couponDesc) {
        CouponDesc = couponDesc;
    }

    public String getConsumerHotline() {
        return ConsumerHotline;
    }

    public void setConsumerHotline(String consumerHotline) {
        ConsumerHotline = consumerHotline;
    }

    public boolean getIsEmptyValidityDate() {
        return IsEmptyValidityDate;
    }

    public void setIsEmptyValidityDate(boolean isEmptyValidityDate) {
        IsEmptyValidityDate = isEmptyValidityDate;
    }

    public boolean getIsFixedDate() {
        return IsFixedDate;
    }

    public void setIsFixedDate(boolean isFixedDate) {
        IsFixedDate = isFixedDate;
    }

    public int getIndateType() {
        return IndateType;
    }

    public void setIndateType(int indateType) {
        IndateType = indateType;
    }

    public LocalDateTime getFixedDateBegin() {
        return FixedDateBegin;
    }

    public void setFixedDateBegin(LocalDateTime fixedDateBegin) {
        FixedDateBegin = fixedDateBegin;
    }

    public LocalDateTime getFixedDateEnd() {
        return FixedDateEnd;
    }

    public void setFixedDateEnd(LocalDateTime fixedDateEnd) {
        FixedDateEnd = fixedDateEnd;
    }

    public int getDelayEffectiveDays() {
        return DelayEffectiveDays;
    }

    public void setDelayEffectiveDays(int delayEffectiveDays) {
        DelayEffectiveDays = delayEffectiveDays;
    }

    public Duration getDelayEffectiveTime() {
        return DelayEffectiveTime;
    }

    public void setDelayEffectiveTime(Duration delayEffectiveTime) {
        DelayEffectiveTime = delayEffectiveTime;
    }

    public int getEffectiveDays() {
        return EffectiveDays;
    }

    public void setEffectiveDays(int effectiveDays) {
        EffectiveDays = effectiveDays;
    }

    public Duration getEffectiveTime() {
        return EffectiveTime;
    }

    public void setEffectiveTime(Duration effectiveTime) {
        EffectiveTime = effectiveTime;
    }

    public int getDateCycleType() {
        return DateCycleType;
    }

    public void setDateCycleType(int dateCycleType) {
        DateCycleType = dateCycleType;
    }

    public List<Integer> getPartTimeList() {
        return PartTimeList;
    }

    public void setPartTimeList(List<Integer> partTimeList) {
        PartTimeList = partTimeList;
    }

    public int getVerification() {
        return Verification;
    }

    public void setVerification(int verification) {
        Verification = verification;
    }

    public List<JoinShopDto> getJoinShopList() {
        return JoinShopList;
    }

    public void setJoinShopList(List<JoinShopDto> joinShopList) {
        JoinShopList = joinShopList;
    }

    public boolean getIsPwdForVerify() {
        return IsPwdForVerify;
    }

    public void setIsPwdForVerify(boolean isPwdForVerify) {
        IsPwdForVerify = isPwdForVerify;
    }

    public int getShowType() {
        return ShowType;
    }

    public void setShowType(int showType) {
        ShowType = showType;
    }

    public List<DailyPartTimeDto> getDPTList() {
        return DPTList;
    }

    public void setDPTList(List<DailyPartTimeDto> DPTList) {
        this.DPTList = DPTList;
    }

    public String getOperationTips() {
        return OperationTips;
    }

    public void setOperationTips(String operationTips) {
        OperationTips = operationTips;
    }

    public String getUseDesc() {
        return UseDesc;
    }

    public void setUseDesc(String useDesc) {
        UseDesc = useDesc;
    }
}
