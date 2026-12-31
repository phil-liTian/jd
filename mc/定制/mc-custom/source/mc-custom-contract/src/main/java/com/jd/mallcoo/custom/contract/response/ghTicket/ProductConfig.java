package com.jd.mallcoo.custom.contract.response.ghTicket;

import io.swagger.annotations.ApiModelProperty;

public class ProductConfig {


    /**
     * 使用说明
     */
    @ApiModelProperty(value = "使用说明")
    private String useRemind;

    /**
     * 入园地址
     */
    @ApiModelProperty(value = "入园地址")
    private String passAddress;

    /**
     * 未支付自动取消时间，分
     */
    @ApiModelProperty(value = "未支付自动取消时间，分")
    private int autoCancelTime;

    /**
     * 预订限制 0:无限1入园前几天几点前可定2指定时间范围
     */
    @ApiModelProperty(value = "预订限制 0:无限1入园前几天几点前可定2指定时间范围")
    private int bookLimitType;

    /**
     * 提前预订天数，bookLimitType=1时
     */
    @ApiModelProperty(value = "提前预订天数，bookLimitType=1时")
    private int bookAdvanceDay;

    /**
     * 提前预订小时，bookLimitType=1时
     */
    @ApiModelProperty(value = "提前预订小时，bookLimitType=1时")
    private int bookAdvanceHour;

    /**
     * 提前预订分钟，bookLimitType=1时
     */
    @ApiModelProperty(value = "提前预订分钟，bookLimitType=1时")
    private int bookAdvanceMinute;

    /**
     * 预定须知
     */
    @ApiModelProperty(value = "预定须知")
    private String bookRemind;

    /**
     * bookLimitType=2时必填,格式: mm:ss
     */
    @ApiModelProperty(value = "bookLimitType=2时必填,格式: mm:ss")
    private String bookTimeStart;

    /**
     * bookLimitType=2时必填,格式: mm:ss
     */
    @ApiModelProperty(value = "bookLimitType=2时必填,格式: mm:ss")
    private String bookTimeEnd;

    /**
     * 预定后多少小时 能入园
     */
    @ApiModelProperty(value = "预定后多少小时 能入园")
    private int enterDelayBookHour;

    /**
     * 预定后多少分钟 能入园
     */
    @ApiModelProperty(value = "预定后多少分钟 能入园")
    private int enterDelayBookMinute;

    /**
     * 单订单最大购买数量
     */
    @ApiModelProperty(value = "单订单最大购买数量")
    private int maxBuyNum;

    /**
     * 单订单最小购买数量
     */
    @ApiModelProperty(value = "单订单最小购买数量")
    private int minBuyNum;

    /**
     * 是否需要预订人身份证 0否 1是
     */
    @ApiModelProperty(value = "是否需要预订人身份证 0否 1是")
    private int needContactCertNo;

    /**
     * 是否需要预订人姓名 0否 1是
     */
    @ApiModelProperty(value = "是否需要预订人姓名 0否 1是")
    private int needContactName;

    /**
     * 是否需要预订人电话 0否 1是
     */
    @ApiModelProperty(value = "是否需要预订人电话 0否 1是")
    private int needContactPhone;

    /**
     * 游玩人：0不需要 1需要一位 2需要所有游玩人
     */
    @ApiModelProperty(value = "游玩人：0不需要 1需要一位 2需要所有游玩人")
    private int visitorInfoType;

    /**
     * 是否需要游玩人姓名 0否 1是
     */
    @ApiModelProperty(value = "是否需要游玩人姓名 0否 1是")
    private int needVisitorName;

    /**
     * 是否需要游玩人证件号 0否 1是
     */
    @ApiModelProperty(value = "是否需要游玩人证件号 0否 1是")
    private int needVisitorCertNo;

    /**
     * 是否需要游玩人电话 0否 1是
     */
    @ApiModelProperty(value = "是否需要游玩人电话 0否 1是")
    private int needVisitorPhone;

    /**
     * 使用日期类型 0:期票模式  >0选定日期X天有效
     */
    @ApiModelProperty(value = "使用日期类型 0:期票模式  >0选定日期X天有效")
    private int useDateMode;

    /**
     * 有效期开始日期 useDateMode=0时有值
     */
    @ApiModelProperty(value = "有效期开始日期 useDateMode=0时有值")
    private String vsdate;

    /**
     * 有效期结束日期useDateMode=0时有值
     */
    @ApiModelProperty(value = "有效期结束日期useDateMode=0时有值")
    private String vedate;

    /**
     * 可用星期,多个逗号分隔  1=星期一,2=星期二,3=星期 三,4=星期四,5=星期五,6=星期 六,7=星期天
     */
    @ApiModelProperty(value = "可用星期,多个逗号分隔  1=星期一,2=星期二,3=星期 三,4=星期四,5=星期五,6=星期 六,7=星期天")
    private String weeks;

    /**
     * 使用时间限制, 0不限 1限制时间
     */
    @ApiModelProperty(value = "使用时间限制, 0不限 1限制时间")
    private int limitUseTimeRange;

    /**
     * 限制开始时间 配合limitUseTimeRange=1 使用
     */
    @ApiModelProperty(value = "限制开始时间 配合limitUseTimeRange=1 使用")
    private String useTimeRangeStart;

    /**
     * 限制结束时间 配合limitUseTimeRange=1 使用
     */
    @ApiModelProperty(value = "限制结束时间 配合limitUseTimeRange=1 使用")
    private String useTimeRangeEnd;

    /**
     * 是否可退 0不可退 1可退
     */
    @ApiModelProperty(value = "是否可退 0不可退 1可退")
    private int canRefund;

    /**
     * 是否支持部分退 0不支持1支持
     */
    @ApiModelProperty(value = "是否支持部分退 0不支持1支持")
    private int partRefund;

    /**
     * 可退款时效类型, 0:无 1:有效期截止前 2有效期截止后
     */
    @ApiModelProperty(value = "可退款时效类型, 0:无 1:有效期截止前 2有效期截止后")
    private int refundValidType;

    /**
     * 使用有效期截止前的 x 天可退款,配合 canRefund=1 refundValidType=1 时生效
     */
    @ApiModelProperty(value = "使用有效期截止前的 x 天可退款,配合 canRefund=1 refundValidType=1 时生效")
    private int refundAdvanceDay;

    /**
     * 使用有效期截止前的 x 天可退款,配合 canRefund=1 refundValidType=1 时生效
     */
    @ApiModelProperty(value = "使用有效期截止前的 x 天可退款,配合 canRefund=1 refundValidType=1 时生效")
    private int refundAdvanceHour;

    /**
     * 使用有效期截止 后的 x 天可退, 配合 can_refund=1 时生效， refund_valid_type=2 时生效
     */
    @ApiModelProperty(value = "使用有效期截止 后的 x 天可退, 配合 can_refund=1 时生效， refund_valid_type=2 时生效")
    private String refundAfterValidEndDay;

    /**
     * 限制可检终端
     */
    @ApiModelProperty(value = "限制可检终端")
    private String canCheckMachine;


    public String getUseRemind() {
        return useRemind;
    }

    public void setUseRemind(String useRemind) {
        this.useRemind = useRemind;
    }

    public String getPassAddress() {
        return passAddress;
    }

    public void setPassAddress(String passAddress) {
        this.passAddress = passAddress;
    }

    public int getAutoCancelTime() {
        return autoCancelTime;
    }

    public void setAutoCancelTime(int autoCancelTime) {
        this.autoCancelTime = autoCancelTime;
    }

    public int getBookLimitType() {
        return bookLimitType;
    }

    public void setBookLimitType(int bookLimitType) {
        this.bookLimitType = bookLimitType;
    }

    public int getBookAdvanceDay() {
        return bookAdvanceDay;
    }

    public void setBookAdvanceDay(int bookAdvanceDay) {
        this.bookAdvanceDay = bookAdvanceDay;
    }

    public int getBookAdvanceHour() {
        return bookAdvanceHour;
    }

    public void setBookAdvanceHour(int bookAdvanceHour) {
        this.bookAdvanceHour = bookAdvanceHour;
    }

    public int getBookAdvanceMinute() {
        return bookAdvanceMinute;
    }

    public void setBookAdvanceMinute(int bookAdvanceMinute) {
        this.bookAdvanceMinute = bookAdvanceMinute;
    }

    public String getBookRemind() {
        return bookRemind;
    }

    public void setBookRemind(String bookRemind) {
        this.bookRemind = bookRemind;
    }

    public String getBookTimeStart() {
        return bookTimeStart;
    }

    public void setBookTimeStart(String bookTimeStart) {
        this.bookTimeStart = bookTimeStart;
    }

    public String getBookTimeEnd() {
        return bookTimeEnd;
    }

    public void setBookTimeEnd(String bookTimeEnd) {
        this.bookTimeEnd = bookTimeEnd;
    }

    public int getEnterDelayBookHour() {
        return enterDelayBookHour;
    }

    public void setEnterDelayBookHour(int enterDelayBookHour) {
        this.enterDelayBookHour = enterDelayBookHour;
    }

    public int getEnterDelayBookMinute() {
        return enterDelayBookMinute;
    }

    public void setEnterDelayBookMinute(int enterDelayBookMinute) {
        this.enterDelayBookMinute = enterDelayBookMinute;
    }

    public int getMaxBuyNum() {
        return maxBuyNum;
    }

    public void setMaxBuyNum(int maxBuyNum) {
        this.maxBuyNum = maxBuyNum;
    }

    public int getMinBuyNum() {
        return minBuyNum;
    }

    public void setMinBuyNum(int minBuyNum) {
        this.minBuyNum = minBuyNum;
    }

    public int getNeedContactCertNo() {
        return needContactCertNo;
    }

    public void setNeedContactCertNo(int needContactCertNo) {
        this.needContactCertNo = needContactCertNo;
    }

    public int getNeedContactName() {
        return needContactName;
    }

    public void setNeedContactName(int needContactName) {
        this.needContactName = needContactName;
    }

    public int getNeedContactPhone() {
        return needContactPhone;
    }

    public void setNeedContactPhone(int needContactPhone) {
        this.needContactPhone = needContactPhone;
    }

    public int getVisitorInfoType() {
        return visitorInfoType;
    }

    public void setVisitorInfoType(int visitorInfoType) {
        this.visitorInfoType = visitorInfoType;
    }

    public int getNeedVisitorName() {
        return needVisitorName;
    }

    public void setNeedVisitorName(int needVisitorName) {
        this.needVisitorName = needVisitorName;
    }

    public int getNeedVisitorCertNo() {
        return needVisitorCertNo;
    }

    public void setNeedVisitorCertNo(int needVisitorCertNo) {
        this.needVisitorCertNo = needVisitorCertNo;
    }

    public int getNeedVisitorPhone() {
        return needVisitorPhone;
    }

    public void setNeedVisitorPhone(int needVisitorPhone) {
        this.needVisitorPhone = needVisitorPhone;
    }

    public int getUseDateMode() {
        return useDateMode;
    }

    public void setUseDateMode(int useDateMode) {
        this.useDateMode = useDateMode;
    }

    public String getVsdate() {
        return vsdate;
    }

    public void setVsdate(String vsdate) {
        this.vsdate = vsdate;
    }

    public String getVedate() {
        return vedate;
    }

    public void setVedate(String vedate) {
        this.vedate = vedate;
    }

    public String getWeeks() {
        return weeks;
    }

    public void setWeeks(String weeks) {
        this.weeks = weeks;
    }

    public int getLimitUseTimeRange() {
        return limitUseTimeRange;
    }

    public void setLimitUseTimeRange(int limitUseTimeRange) {
        this.limitUseTimeRange = limitUseTimeRange;
    }

    public String getUseTimeRangeStart() {
        return useTimeRangeStart;
    }

    public void setUseTimeRangeStart(String useTimeRangeStart) {
        this.useTimeRangeStart = useTimeRangeStart;
    }

    public String getUseTimeRangeEnd() {
        return useTimeRangeEnd;
    }

    public void setUseTimeRangeEnd(String useTimeRangeEnd) {
        this.useTimeRangeEnd = useTimeRangeEnd;
    }

    public int getCanRefund() {
        return canRefund;
    }

    public void setCanRefund(int canRefund) {
        this.canRefund = canRefund;
    }

    public int getPartRefund() {
        return partRefund;
    }

    public void setPartRefund(int partRefund) {
        this.partRefund = partRefund;
    }

    public int getRefundValidType() {
        return refundValidType;
    }

    public void setRefundValidType(int refundValidType) {
        this.refundValidType = refundValidType;
    }

    public int getRefundAdvanceDay() {
        return refundAdvanceDay;
    }

    public void setRefundAdvanceDay(int refundAdvanceDay) {
        this.refundAdvanceDay = refundAdvanceDay;
    }

    public int getRefundAdvanceHour() {
        return refundAdvanceHour;
    }

    public void setRefundAdvanceHour(int refundAdvanceHour) {
        this.refundAdvanceHour = refundAdvanceHour;
    }

    public String getRefundAfterValidEndDay() {
        return refundAfterValidEndDay;
    }

    public void setRefundAfterValidEndDay(String refundAfterValidEndDay) {
        this.refundAfterValidEndDay = refundAfterValidEndDay;
    }

    public String getCanCheckMachine() {
        return canCheckMachine;
    }

    public void setCanCheckMachine(String canCheckMachine) {
        this.canCheckMachine = canCheckMachine;
    }
}
