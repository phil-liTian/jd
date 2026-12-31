package com.jd.mallcoo.common.business;

import com.jd.mallcoo.common.utils.DesUtil;
import com.jd.mallcoo.common.utils.Tuple;
import com.jd.mallcoo.enums.CommonEnum;
import com.jd.mallcoo.enums.State;
import com.jd.mallcoo.enums.basic.*;
import com.jd.mallcoo.enums.info.OperationMethod;
import com.jd.mallcoo.enums.statistics.StatisticsType;
import com.jd.mallcoo.pojo.entity.DailyPartTime;
import com.jd.mallcoo.pojo.entity.JoinShop;
import com.jd.mallcoo.pojo.modul.CardVoucherRule;
import com.jd.mallcoo.pojo.rule.VerificationRule;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.format.DateTimeFormatter;
import java.time.temporal.ChronoUnit;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.Random;
import java.util.regex.Pattern;
import java.util.stream.Collectors;

public class CouponBusiness {

    // 消息中心券种类转换成卡券实际的券种类枚举

    /**
     * 获取选中的推送类型（枚举集合）
     *
     * @param ctypelst
     * @return
     */
    public static List<CardVoucherType> getEnumTplst(int ctypelst) {
        List<Integer> list = getTplst(ctypelst);
        if (list == null || list.isEmpty()) {
            return null;
        }
        List<CardVoucherType> typeList = new ArrayList<>();
        for (Integer item : list) {
            typeList.add(CardVoucherType.values()[item]);
        }
        return typeList;
    }

    /**
     * 获取选中的推送类型（int集合）
     *
     * @param ctypelst
     * @return
     */
    public static List<Integer> getTplst(int ctypelst) {
        List<Integer> tplst = new ArrayList<>();
        for (CardVoucherType item : CardVoucherType.values()) {
            int tp = item.getCode();
            if (tp > 0) {
                if (((int) Math.pow(2, tp - 1) & ctypelst) == Math.pow(2, tp - 1)) {
                    tplst.add(tp);
                }
            }
        }
        return tplst;
    }

    // 将券核销方转换成券模板中对应的操作方

    /**
     * 将券核销方转换成券模板中对应的操作方
     *
     * @param verifi 核销方
     * @return
     */
    public static OperationMethod getOperaType(VerificationType verifi) {
        OperationMethod operaType = OperationMethod.None;
        if (verifi.getCode() == VerificationType.MallVerification.getCode()) {
            operaType = OperationMethod.Mall;
        } else if (verifi.getCode() == VerificationType.ShopVerification.getCode()) {
            operaType = OperationMethod.Shop;
        }
        return operaType;
    }

    // 有效期相关

    /**
     * 有效期描述（券模板上的，用户未领券时）
     *
     * @param indateType         券模板有效期类别
     * @param fixedDateBegin     固定日期-开始时间
     * @param fixedDateEnd       固定日期-结束时间
     * @param delayEffectiveDays 领取多少天后生效
     * @param delayEffectiveTime 领取后多少天的几点几分几秒生效
     * @param effectiveDays      领取后多少天有效
     * @param effectiveTime      领取后多少天的几点几分几秒失效
     * @param dateCycleType      领取后生效的相对周期类别
     * @return
     */
    public static String getUseSpanDsc(int indateType, LocalDateTime fixedDateBegin, LocalDateTime fixedDateEnd,
                                       int delayEffectiveDays, String delayEffectiveTime, int effectiveDays,
                                       String effectiveTime, int dateCycleType) {
        IndateType indateTypeEnum = CommonEnum.getEnum(indateType, IndateType.class);
        DateCycleType dateCycleTypeEnum = CommonEnum.getEnum(dateCycleType, DateCycleType.class);

        String useSpanDsc = "";

        switch (indateTypeEnum) {
            case None:
                return "";
            case Empty:
                return "该券有效期在发券后生成";
            case Fixed:
                return getUseSpanDsc_Fixed(fixedDateBegin, fixedDateEnd);
            case RelativeDays:
                return getUseSpanDsc_RelativeDays(delayEffectiveDays, LocalTime.parse(delayEffectiveTime), effectiveDays, LocalTime.parse(effectiveTime));
            case RelativeCycle:
                return getUseSpanDsc_RelativeCycle(dateCycleTypeEnum);
            default:
                return useSpanDsc;
        }
    }

    // 2. 固定日期

    /**
     * 2. 固定日期
     *
     * @param fixedDateBegin 固定日期-开始时间
     * @param fixedDateEnd   固定日期-结束时间
     * @return
     */
    private static String getUseSpanDsc_Fixed(LocalDateTime fixedDateBegin, LocalDateTime fixedDateEnd) {
        LocalTime startTime = fixedDateBegin.toLocalTime();
        LocalTime endTime = fixedDateEnd.toLocalTime();
        String useSpanDsc = String.format("%s %s 至 %s %s",
                fixedDateBegin.toLocalDate(), getUseSpanTimeDsc(startTime, 1),
                fixedDateEnd.toLocalDate(), getUseSpanTimeDsc(endTime, 2));
        return useSpanDsc;
    }

    // 3. 相对有效期（天数）

    /**
     * 3. 相对有效期（天数）
     *
     * @param delayEffectiveDays 领取多少天后生效
     * @param delayEffectiveTime 领取后多少天的几点几分几秒生效
     * @param effectiveDays      领取后多少天有效
     * @param effectiveTime      领取后多少天的几点几分几秒失效
     * @return
     */
    private static String getUseSpanDsc_RelativeDays(int delayEffectiveDays, LocalTime delayEffectiveTime,
                                                     int effectiveDays, LocalTime effectiveTime) {
        // 生效天数描述
        String delayDesc = "当天";
        // 失效天数描述
        String effectiveDesc = "当天";
        // 天数描述模板
        String daysDescFormat = "第%d天";
        if (delayEffectiveDays > 0) { // 延后生效天数从 0 开始
            delayDesc = String.format(daysDescFormat, (delayEffectiveDays + 1));
        }
        if (effectiveDays > 1) { // 有效天数从 1 开始，为了兼容老数据
            effectiveDesc = String.format(daysDescFormat, effectiveDays);
        }
        String useSpanDsc = String.format("领券后%s%s生效，生效%s%s失效", delayDesc,
                getUseSpanTimeDsc(delayEffectiveTime, 1), effectiveDesc, getUseSpanTimeDsc(effectiveTime, 2));
        return useSpanDsc;
    }

    // 4. 相对有效期（周期）

    /**
     * 4. 相对有效期（周期）
     *
     * @param dateCycleType 领取后生效的相对周期类别
     * @return
     */
    private static String getUseSpanDsc_RelativeCycle(DateCycleType dateCycleType) {
        if (dateCycleType.getCode() == DateCycleType.None.getCode()) {
            return "";
        }

        String dateCycleTypeDesc = "";
        switch (dateCycleType) {
            case ThisWeek:
                dateCycleTypeDesc = "当周";
                break;
            case ThisMonth:
                dateCycleTypeDesc = "当月";
                break;
            case ThisYear:
                dateCycleTypeDesc = "当年";
                break;
        }

        String useSpanDsc = String.format("领券后立即生效，%s有效", dateCycleTypeDesc);
        return useSpanDsc;
    }

    /**
     * 有效期 获取其对应的时分秒描述
     *
     * @param time 时分秒
     * @param type 类别（1：起始时间，2：结束时间）
     * @return 时分秒的描述
     */
    private static String getUseSpanTimeDsc(LocalTime time, int type) {
        String timeDesc = "";

        if (time == null) {
            return timeDesc;
        }

        // 起始时间是00:00:00 或 结束时间是23:59:59
        if ((type == 1 && time.isBefore(LocalTime.of(0, 0, 59))) ||
                (type == 2 && time.isAfter(LocalTime.of(23, 59, 0)))) {
            return timeDesc;
        }

        return DateTimeBusiness.timeSpanFormat(time);
    }

    // 得到最后修改的时间和修改人的描述

    /**
     * 得到最后修改的时间和修改人的描述
     *
     * @param createName
     * @param updateName
     * @param updateTime
     * @return
     */
    public static String getUserModifiedDsc(String createName, String updateName, LocalDateTime updateTime) {
        String lastUsername = "";
        if (updateName != null && !updateName.isEmpty()) {
            lastUsername = updateName;
        } else {
            lastUsername = createName;
        }
        return updateTime.format(java.time.format.DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + "," + lastUsername;
    }

    // 生成券列表的有效期描述（用户已领券之后的描述）

    /**
     * 生成券列表的有效期描述（用户已领券之后的描述）
     * 效果：1. 明天 时:分 即将过期、2. 后天 时:分 即将过期、3. 7天内过期、……
     *
     * @param enableTime   券启用时间
     * @param overdueTime  券过期时间
     * @param state
     * @param useState
     * @param partTimeList
     * @param dpTList
     * @return 有效期描述
     */
    public static String getUseSpanDesc_List(LocalDateTime enableTime, LocalDateTime overdueTime, State state,
                                             int useState, List<Integer> partTimeList,
                                             List<DailyPartTime> dpTList) {
        LocalDateTime nowTime = LocalDateTime.now();

        // 1. 处于"冻结"状态的券的有效期说明
        // 只有处于 未使用 的券才可能会显示 不可用 的描述
        if (useState == UseCouponState.Normal.getCode()) {
            if (state.getCode() == State.Freezed.getCode()) {
                return "处于冻结状态暂不可用";
            } else if (state.getCode() == State.Deleted.getCode()) {
                return "处于删除状态不可用";
            }
        }

        // 部分时段可用
        String partTimeUseDesc = "";
        if (isPartTimeUse(partTimeList, dpTList)) {
            partTimeUseDesc = "部分时段可用";
        }

        // 2. 还未到生效时间的，直接展示具体的生效时间
        if (enableTime.isAfter(nowTime)) {
            // 2.1. 非今年生效的有 年
            String enableTimeFormat = "yyyy.MM.dd HH:mm";
            // 2.2. 今年生效的没有 年
            if (enableTime.getYear() == nowTime.getYear()) {
                enableTimeFormat = "MM.dd HH:mm";
            }
            return String.format("将于 %s 生效 %s", enableTime.format(java.time.format.DateTimeFormatter.ofPattern(enableTimeFormat)), partTimeUseDesc);
        }

        // 当前距离该券过期的天数
        int dimDays = (int) java.time.temporal.ChronoUnit.DAYS.between(nowTime.toLocalDate(), overdueTime.toLocalDate());

        // 3. 已经过期的，在列表中不展示过期时间
        if (dimDays < 0) {
            return partTimeUseDesc;
        }

        // 4. 今天、明天、后天、7天内
        switch (dimDays) {
            case 0:
                return String.format("今天 %s 即将过期 %s", overdueTime.format(java.time.format.DateTimeFormatter.ofPattern("HH:mm")), partTimeUseDesc);
            case 1:
                return String.format("明天 %s 即将过期 %s", overdueTime.format(java.time.format.DateTimeFormatter.ofPattern("HH:mm")), partTimeUseDesc);
            case 2:
                return String.format("后天 %s 即将过期 %s", overdueTime.format(java.time.format.DateTimeFormatter.ofPattern("HH:mm")), partTimeUseDesc);
            case 3:
            case 4:
            case 5:
            case 6:
                return String.format("将于 %s 过期 %s", overdueTime.format(java.time.format.DateTimeFormatter.ofPattern("M月d日 HH:mm")), partTimeUseDesc);
            default:
                return partTimeUseDesc;
        }
    }


    /**
     * 生成券列表的有效期描述（用户已领券之后的描述）【老_兼容小程序】
     *
     * @param enableTime  券启用时间
     * @param overdueTime 券过期时间
     * @return
     */
    public static String getUseSpanDescListOld(LocalDateTime enableTime, LocalDateTime overdueTime) {
        LocalDateTime nowTime = LocalDateTime.now();

        // 有效期展示格式
        String useSpanDescFormat = "{0}至{1}";

        // 当前年只需要月日
        String nowYearFormat = "MM-dd HH:mm";
        // 其它年需要年月日
        String otherYearFormat = "yyyy-MM-dd HH:mm";

        // 启用时间描述
        String enableTimeDesc = "";
        // 过期时间描述
        String overdueTimeDesc = "";

        // 启用/过期 时间
        if (enableTime.getYear() == nowTime.getYear()) {
            enableTimeDesc = enableTime.format(DateTimeFormatter.ofPattern(nowYearFormat));
        } else {
            enableTimeDesc = enableTime.format(DateTimeFormatter.ofPattern(otherYearFormat));
        }
        if (overdueTime.getYear() == nowTime.getYear()) {
            overdueTimeDesc = overdueTime.format(DateTimeFormatter.ofPattern(nowYearFormat));
        } else {
            overdueTimeDesc = overdueTime.format(DateTimeFormatter.ofPattern(otherYearFormat));
        }

        // 拼接有效期描述并返回
        return String.format(useSpanDescFormat, enableTimeDesc, overdueTimeDesc);
    }

    /**
     * 生成券详情的有效期描述（用户已领券之后的描述）
     * 效果：2019.1.1 12:00:00 -2019.4.1 23:59:59（一般用于详情页）
     *
     * @param enableTime  券启用时间
     * @param overdueTime 券过期时间
     * @return 有效期描述
     */
    public static String getUseSpanDescInfo(LocalDateTime enableTime, LocalDateTime overdueTime) {
        String enableTimeFormat = "yyyy.MM.dd HH:mm";
        String overdueTimeFormat = enableTimeFormat;
        String useSpanDescFormat = "%s - %s";
        return String.format(useSpanDescFormat, enableTime.format(DateTimeFormatter.ofPattern(enableTimeFormat)), overdueTime.format(DateTimeFormatter.ofPattern(overdueTimeFormat)));
    }

    // 如果是第三方条形码或二维码，则去掉以"957"开头的五位前缀

    /**
     * 如果是第三方条形码或二维码，则去掉以"957"开头的五位前缀
     *
     * @param vCode    原始完整券码
     * @param showType 券码展示类型
     * @return
     */
    public static String getVCodeByShowType(String vCode, int showType) {
        if (vCode == null || vCode.trim().isEmpty()) {
            return vCode;
        }
        if (showType == CouponShowType.ThirdPartyBarCode.getCode() || showType == CouponShowType.ThirdPartyQRCode.getCode()) {
            if (vCode.startsWith("957")) {
                vCode = vCode.substring(5);
            } else {
                vCode = vCode.substring(2);
            }
        }
        return vCode;
    }

    // 券码生成对应的 条码 或 二维码 展示

    /**
     * 券码生成对应的 条码 或 二维码 展示
     *
     * @param vCode          券码
     * @param urlEncodeVCode 用HttpUtility.UrlEncode(vCode)编码过的券码
     * @param showType       券码展示类型
     * @return
     */
    public static String getCodeUrl(String vCode, String urlEncodeVCode, int showType) {
        String codeUrl = "";
        // 有可能卡券刚生成，但VCode还没有值
        if (vCode == null || vCode.trim().isEmpty()) {
            return codeUrl;
        }
        String barCodeUrl = String.format("service/CreateBarCode?code=%s&w=%d&h=%d", vCode, 460, 152);
        if (vCode.length() > 29) {
            barCodeUrl = String.format("service/CreateBarCode?code=%s&w=%d&h=%d", vCode, 540, 178);
        }
        String qrCodeUrl = String.format("service/CreateQrCode?code=%s&w=%d&h=%d", urlEncodeVCode, 288, 288);
        codeUrl = (showType == CouponShowType.QRCode.getCode() || showType == CouponShowType.ThirdPartyQRCode.getCode()) ? qrCodeUrl : barCodeUrl;

        return codeUrl;
    }

    // 获取券Logo

    /**
     * 获取券Logo
     *
     * @param verificationType 核销方
     * @param mallLogo         商场logo
     * @param joinShopList     核销商户集合
     * @param maxCount         获取最大的logo数量（默认：3）
     * @return
     */
    public static List<String> getLogos(int verificationType, String mallLogo, List<JoinShop> joinShopList, int maxCount) {
        List<String> logoList = new ArrayList<>();
        if (verificationType == VerificationType.MallVerification.getCode()) {
            if (mallLogo != null && !mallLogo.trim().isEmpty()) {
                logoList.add(mallLogo);
            }
        } else if (verificationType == VerificationType.ShopVerification.getCode() && joinShopList != null) {
            for (JoinShop joinShop : joinShopList) {
                if (joinShop.getLogo() != null && !joinShop.getLogo().trim().isEmpty() && logoList.size() < maxCount) {
                    logoList.add(joinShop.getLogo());
                }
                if (logoList.size() >= maxCount) {
                    break;
                }
            }
        }

        return logoList;
    }

    // 部分时段可用

    /**
     * 是否为部分时段可用（true：部分时段可用，false：所有时段可用）
     *
     * @param partTimeList 星期配置
     * @param dpTList      时段配置
     * @return
     */
    public static boolean isPartTimeUse(List<Integer> partTimeList, List<DailyPartTime> dpTList) {
        // 配置了星期，且不是一周七天
        if (partTimeList != null && partTimeList.size() > 0 && partTimeList.size() < 7) {
            return true;
        }
        // 配置了使用时段
        if (dpTList != null && dpTList.size() > 0) {
            return true;
        }

        return false;
    }

    // 验证每日可用时段

    /**
     * 验证每日可用时段
     *
     * @param DPTList  每日可用时段集合
     * @param errorMsg 返回错误信息
     * @return
     */
    public static boolean verifyPartTime(List<DailyPartTime> DPTList, StringBuilder errorMsg) {
        if (DPTList == null || DPTList.isEmpty()) {
            return true;
        }

        boolean isError = true;
        LocalTime time = LocalTime.now();
        int week = DateTimeBusiness.getDayOfWeek();
        StringBuilder sb_ErrorMsg = new StringBuilder();
        for (DailyPartTime item1 : DPTList) {
            if (item1.getWeek() == week) {
                LocalTime timeBegin = LocalTime.parse(item1.getTimeBegin());
                LocalTime timeEnd = LocalTime.parse(item1.getTimeEnd());

                if (time.isAfter(timeBegin) && time.isBefore(timeEnd)) {
                    isError = false;
                }
                sb_ErrorMsg.append(String.format(" %s:%s:%s - %s:%s:%s ",
                        (timeBegin.getHour() == 0 ? "00" : String.valueOf(timeBegin.getHour())),
                        (timeBegin.getMinute() == 0 ? "00" : String.valueOf(timeBegin.getMinute())),
                        (timeBegin.getSecond() == 0 ? "00" : String.valueOf(timeBegin.getSecond())),
                        (timeEnd.getHour() == 0 ? "00" : String.valueOf(timeEnd.getHour())),
                        (timeEnd.getMinute() == 0 ? "00" : String.valueOf(timeEnd.getMinute())),
                        (timeEnd.getSecond() == 0 ? "00" : String.valueOf(timeEnd.getSecond()))));
            }
        }
        errorMsg.append(sb_ErrorMsg.toString());
        return isError;
    }

    // 获取统计类别

    /**
     * 获取统计类别
     *
     * @param shopID 商户ID
     * @return
     */
    public static StatisticsType getStatisticsType(long shopID) {
        StatisticsType sType = StatisticsType.Mall;
        if (shopID > 0) {
            sType = StatisticsType.Shop;
        }
        return sType;
    }

    // 生成券简介

    /**
     * 生成券简介
     *
     * @param type
     * @param discountAmount
     * @param insteadMoney
     * @param insteadTime
     * @param deductible
     * @param reduceMoney
     * @param exchangeInfo
     * @param youHuiInfo
     * @param desc
     * @return
     */
    public static String generateCouponDesc(CardVoucherType type, Double discountAmount, double insteadMoney, long insteadTime, Double deductible,
                                            Double reduceMoney, String exchangeInfo, String youHuiInfo, String desc) {
        String descStr = "";

        switch (type) {
            case DiscountCoupon:
                descStr = String.format("凭此券消费打%s折", discountAmount.toString());
                break;
            case ParkingTicket:
                if (insteadTime == 0) {
                    descStr = String.format("凭此券可以抵用停车费%s元", String.valueOf(insteadMoney));
                } else {
                    descStr = String.format("凭此券可以免费停车%s分钟;", String.valueOf(insteadTime));
                }
                break;
            case Vouchers:
                if (deductible == null || deductible == 0) {
                    descStr = String.format("价值%s元代金券一张", reduceMoney.toString());
                } else {
                    descStr = String.format("价值%s元代金券一张，满%s元可以使用", reduceMoney.toString(), deductible.toString());
                }
                break;
            case ExchangeVoucher:
            case EntranceVoucher:   // 入场券的入场说明也放在"ExchangeInfo"中
                descStr = exchangeInfo;
                break;
            case Coupon:
                descStr = youHuiInfo;
                break;
            default:
                descStr = desc;
                break;
        }

        return descStr;
    }


    /**
     * 获取时段
     *
     * @param partTimeList 每周可用时段
     * @param dptList      每日可用时段
     * @return
     */
    public static String getPartTime(List<Integer> partTimeList, List<DailyPartTime> dptList) {
        String msg = "";

        if (partTimeList == null) {
            partTimeList = new ArrayList<>();
        }
        if (dptList == null) {
            dptList = new ArrayList<>();
        }

        if (partTimeList.size() == 7 && partTimeList.contains(1) && partTimeList.contains(2) && partTimeList.contains(3) && partTimeList.contains(4) && partTimeList.contains(5) && partTimeList.contains(6) && partTimeList.contains(7)) {
            msg = "周一至周日";
        }

        if (partTimeList.size() == 6 && partTimeList.contains(1) && partTimeList.contains(2) && partTimeList.contains(3) && partTimeList.contains(4) && partTimeList.contains(5) && partTimeList.contains(6)) {
            msg = "周一至周六";
        }

        if (partTimeList.size() == 5 && partTimeList.contains(1) && partTimeList.contains(2) && partTimeList.contains(3) && partTimeList.contains(4) && partTimeList.contains(5)) {
            msg = "周一至周五";
        }

        if (partTimeList.size() == 4 && partTimeList.contains(1) && partTimeList.contains(2) && partTimeList.contains(3) && partTimeList.contains(4)) {
            msg = "周一至周四";
        }

        if (partTimeList.size() == 3 && partTimeList.contains(1) && partTimeList.contains(2) && partTimeList.contains(3)) {
            msg = "周一至周三";
        }

        if (dptList.isEmpty() && !msg.isEmpty()) {
            return msg;
        }

        if (!dptList.isEmpty() && !msg.isEmpty()) {
            for (DailyPartTime item : dptList.stream().filter(x -> x.getWeek() == 1).collect(Collectors.toList())) {
                LocalTime timeBegin = LocalTime.parse(item.getTimeBegin());
                LocalTime timeEnd = LocalTime.parse(item.getTimeEnd());
                msg += String.format("  %s:%s - %s:%s、", timeConvertToZero(timeBegin.getHour()), timeConvertToZero(timeBegin.getMinute()), timeConvertToZero(timeEnd.getHour()), timeConvertToZero(timeEnd.getMinute()));
            }
            return msg.substring(0, msg.length() - 1);
        }

        String partTime = "";
        int week = 0;

        if (partTimeList.contains(1)) {
            partTime += partTime.isEmpty() ? "周一" : "、周一";
            week = 1;
        }
        if (partTimeList.contains(2)) {
            partTime += partTime.isEmpty() ? "周二" : "、周二";
            week = 2;
        }
        if (partTimeList.contains(3)) {
            partTime += partTime.isEmpty() ? "周三" : "、周三";
            week = 3;
        }
        if (partTimeList.contains(4)) {
            partTime += partTime.isEmpty() ? "周四" : "、周四";
            week = 4;
        }
        if (partTimeList.contains(5)) {
            partTime += partTime.isEmpty() ? "周五" : "、周五";
            week = 5;
        }
        if (partTimeList.contains(6)) {
            partTime += partTime.isEmpty() ? "周六" : "、周六";
            week = 6;
        }
        if (partTimeList.contains(7)) {
            partTime += partTime.isEmpty() ? "周日" : "、周日";
            week = 7;
        }

        if (!dptList.isEmpty()) {
            int finalWeek = week;
            for (DailyPartTime item : dptList.stream().filter(x -> x.getWeek() == finalWeek).collect(Collectors.toList())) {
                LocalTime timeBegin = LocalTime.parse(item.getTimeBegin());
                LocalTime timeEnd = LocalTime.parse(item.getTimeEnd());
                partTime += String.format("  %s:%s - %s:%s、", timeConvertToZero(timeBegin.getHour()), timeConvertToZero(timeBegin.getMinute()), timeConvertToZero(timeEnd.getHour()), timeConvertToZero(timeEnd.getMinute()));
            }
            partTime = partTime.substring(0, partTime.length() - 1);
        }

        return partTime;
    }

    /**
     * 转换
     *
     * @param time
     * @return
     */
    private static String timeConvertToZero(int time) {
        return time == 0 ? "00" : String.format("%02d", time);
    }

    /**
     * 根据券类型获取其要展示的类型描述
     *
     * @param type 券类型枚举
     * @return 券类型枚举对应的描述
     */
    public static String getTypeDesc(CardVoucherType type) {
        switch (type) {
            case Vouchers:
                return "代";
            case DiscountCoupon:
                return "折";
            case ExchangeVoucher:
                return "兑";
            case Coupon:
                return "惠";
            case ParkingTicket:
                return "停";
            case BuyCoupons:
                return "团";
            case EntranceVoucher:
                return "入";
            default:
                return "";
        }
    }

    /**
     * 根据券类型获取其要展示的类型描述2
     *
     * @param type 券类型枚举
     * @return 券类型枚举对应的描述
     */
    public static String getTypeDesc2(CardVoucherType type) {
        switch (type) {
            case Vouchers:
                return "代金券";
            case DiscountCoupon:
                return "折扣券";
            case ExchangeVoucher:
                return "兑换券";
            case Coupon:
                return "优惠券";
            case ParkingTicket:
                return "停车券";
            case BuyCoupons:
                return "团购券";
            case EntranceVoucher:
                return "入场券";
            default:
                return "";
        }
    }

    /**
     * 获取核销方描述
     *
     * @param verification
     * @return
     */
    public static String getVerificationDesc(VerificationType verification) {
        switch (verification) {
            case None:
                return "";
            case NotVerification:
                return "无";
            case MallVerification:
                return "商场";
            case ShopVerification:
                return "商家";
            default:
                return "";
        }
    }

    /**
     * 投放ID加密
     *
     * @param picmIDList
     * @return
     */
    public static List<String> picmIDEncrypt(List<Long> picmIDList) throws Exception {
        List<String> encryptedList = new ArrayList<>();
        for (Long item : picmIDList) {
            encryptedList.add(DesUtil.DES3Encrypt(item.toString()));
        }
        return encryptedList;
    }

    /**
     * 投放ID加密
     *
     * @param PICMID
     * @return
     */
    public static String picmIDEncrypt(long PICMID) throws Exception {
        return DesUtil.DES3Encrypt(String.valueOf(PICMID));
    }

    /**
     * 投放ID解密
     *
     * @param picmIDList
     * @return
     */
    public static List<Long> picmIDDecrypt(List<String> picmIDList) throws Exception {
        List<Long> decryptedList = new ArrayList<>();
        for (String item : picmIDList) {
            decryptedList.add(Long.parseLong(DesUtil.DES3Decrypt(item)));
        }
        return decryptedList;
    }

    /**
     * 投放ID解密
     *
     * @param PICMID
     * @return
     */
    public static long picmIDDecrypt(String PICMID) throws Exception {
        return Long.parseLong(DesUtil.DES3Decrypt(PICMID));
    }

    /**
     * 根据券发送渠道，来限制发券方相关信息的值
     *
     * @param sendType      发券方
     * @param sendShopID    发券商户ID
     * @param changeChannel 券发放渠道
     * @return
     */
    public static Tuple<Integer, Long> getSendInfo(int sendType, long sendShopID, int changeChannel) {
        // 非"后台发券"、"猫管家发券"、"盒子发券"时，不能传入"发券方"和"发券商户ID"
        if (changeChannel != CouponChangeChannelV2.MPSendCoupon.getCode()
                && changeChannel != CouponChangeChannelV2.MallManager.getCode()
                && changeChannel != CouponChangeChannelV2.MallcooShopBox.getCode()) {
            sendType = OperationMethod.None.getCode();
            sendShopID = 0;
        }
        return new Tuple<>(sendType, sendShopID);
    }

    /**
     * 计算券补贴金额
     *
     * @param subsidy        单张补贴
     * @param reduceMoney    减免金额
     * @param isCompensation 是否开启券补差
     * @param isCompenScale  是否开启券补差比例配置
     * @param shopID         使用券的商户ID
     * @param vr             券核销信息
     * @return
     */
    public static double getSubsidy(double subsidy, Double reduceMoney, boolean isCompensation, boolean isCompenScale, long shopID, VerificationRule vr) {
        /**
         * 直接返回配置的单张补贴情况如下：
         * 1. 未开启"按商户独立配置商场补贴比例"
         * 2. 业务未传入具体商户
         * 3. 非商户核销券
         */
        boolean needCompenScaleCalculate = needCompenScaleCalculate(isCompensation, isCompenScale);
        if (shopID <= 0 || !needCompenScaleCalculate || vr == null || vr.getJoinShopList() == null || vr.getJoinShopList().isEmpty()) {
            return subsidy;
        }

        /**
         * 需要动态计算单张补贴情况如下：
         * 1. 业务传入了具体商户，且该商户有配置具体补差比例
         *
         * 计算规则：减免金额*商场补贴比例=商场补贴金额（小数点取到分）
         */
        JoinShop joinShop = vr.getJoinShopList().stream().filter(x -> x.getID() == shopID).findFirst().orElse(null);
        if (joinShop == null || joinShop.getCompenScale() <= 0) {
            return subsidy;
        }
        if (reduceMoney == null) {
            return 0;
        }

        BigDecimal reduceMoneyDecimal = BigDecimal.valueOf(reduceMoney);
        BigDecimal compenScaleDecimal = BigDecimal.valueOf(joinShop.getCompenScale());
        BigDecimal compen = reduceMoneyDecimal.multiply(compenScaleDecimal);
        compen = compen.setScale(2, RoundingMode.FLOOR).divide(BigDecimal.valueOf(100), 2, RoundingMode.HALF_UP);
        return compen.doubleValue();
    }

    /**
     * 判断是否需要适用券补差比例进行计算补差金额
     *
     * @param isCompensation 是否开启券补差
     * @param isCompenScale  是否开启券补差比例配置
     * @return
     */
    private static boolean needCompenScaleCalculate(boolean isCompensation, boolean isCompenScale) {
        return isCompensation && isCompenScale;
    }

    /**
     * 获取券过期状态
     *
     * @param useState    券当前状态
     * @param overdueTime 券过期时间
     * @return
     */
    public static int getExpireState(int useState, LocalDateTime overdueTime) {
        // 注：只有未使用且到了过期时间的券，状态才需要变更为已过期

        if (useState != UseCouponState.Normal.getCode()) {
            return useState;
        }

        if (overdueTime == null || overdueTime.equals(LocalDateTime.MIN)) {
            return useState;
        }

        if (overdueTime.isBefore(LocalDateTime.now()) || overdueTime.equals(LocalDateTime.now())) {
            useState = UseCouponState.Expire.getCode();
        }

        return useState;
    }


}







