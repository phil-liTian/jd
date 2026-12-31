package com.jd.mallcoo.cardvoucher.repository.util;

import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleOrg;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import com.jd.mallcoo.cardvoucher.entity.rule.DailyPartTime;
import com.jd.mallcoo.cardvoucher.entity.rule.JoinMall;
import com.jd.mallcoo.cardvoucher.entity.rule.JoinShop;
import com.jd.mallcoo.cardvoucher.enums.Basic.*;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.Info.OperationMethod;
import com.jd.mallcoo.cardvoucher.enums.SendCoupon.MpPutInCouponType;
import com.jd.mallcoo.cardvoucher.enums.State;

import java.math.BigDecimal;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.Random;
import java.util.regex.Pattern;

/**
 * 券业务逻辑
 */
public final class CouponBusiness {

    private CouponBusiness() {
        // 工具类，禁止实例化
    }

    /**
     * 猫酷券的券模块类别值
     */
    public static final int PLATFORMTYPE_VALUE = 1;

    // region 券模板编号

    /**
     * 集团券模板编号前缀
     */
    public static final String RULE_NO_PREFIX_GROUP = "KQJT";

    /**
     * 商场券模板编号前缀
     */
    public static final String RULE_NO_PREFIX_MALL = "KQ";

    /**
     * 商户券模板编号前缀
     */
    public static final String RULE_NO_PREFIX_SHOP = "KQSH";

    // endregion

    // region 部分时段可用

    /**
     * 是否为部分时段可用（true：部分时段可用，false：所有时段可用）
     *
     * @param partTimeList 星期配置
     * @param dpTList      时段配置
     * @return 是否为部分时段可用
     */
    public static boolean isPartTimeUse(List<Integer> partTimeList, List<DailyPartTime> dpTList) {
        // 配置了星期，且不是一周七天
        if (partTimeList != null && !partTimeList.isEmpty() && partTimeList.size() < 7) {
            return true;
        }
        // 配置了使用时段
        if (dpTList != null && !dpTList.isEmpty()) {
            return true;
        }

        return false;
    }

    // endregion

    // region 获取券Logo

    /**
     * 获取券Logo
     *
     * @param rule     券模板实体
     * @param maxCount 获取最大的logo数量（默认：3）
     * @return Logo列表
     */
    public static List<String> getLogos(CardVoucherRule rule, int maxCount) {
        if (rule == null) {
            return null;
        }
        return getLogos(CommonEnum.getEnum(rule.getVerification(), VerificationType.class), rule.getMallLogo(), rule.getJoinShopList(), maxCount);
    }

    /**
     * 获取券Logo
     *
     * @param verificationType 核销方
     * @param mallLogo         商场logo
     * @param joinShopList     核销商户集合
     * @param maxCount         获取最大的logo数量（默认：3）
     * @return Logo列表
     */
    public static List<String> getLogos(VerificationType verificationType, String mallLogo,
                                        List<JoinShop> joinShopList, int maxCount) {
        List<String> logoList = new ArrayList<>();
        if (verificationType == VerificationType.MallVerification) {
            if (mallLogo != null && !mallLogo.trim().isEmpty()) {
                logoList.add(mallLogo);
            }
        } else if (verificationType == VerificationType.ShopVerification) {
            if (joinShopList != null) {
                for (JoinShop joinShop : joinShopList) {
                    if (joinShop.getLogo() != null && !joinShop.getLogo().trim().isEmpty()
                            && logoList.size() < maxCount) {
                        logoList.add(joinShop.getLogo());
                    }
                    if (logoList.size() >= maxCount) {
                        break;
                    }
                }
            }
        }

        return logoList;
    }

    // endregion

    // region 从可核销方组织节点拆分 JoinMallList / JoinShopList

    /**
     * 从可核销方组织节点集合中提取 JoinMallList
     * <p>
     * 项目节点（OrgNodeType.Project=3）→ JoinMall（id=NodeID, name=NodeName）
     *
     * @param verifyOrgs 可核销方组织节点集合（已按 VrID 精确匹配当前版本）
     * @return JoinMall 集合
     */
    public static List<JoinMall> toJoinMallList(List<CardVoucherRuleOrg> verifyOrgs) {
        List<JoinMall> joinMallList = new ArrayList<>();
        if (verifyOrgs == null || verifyOrgs.isEmpty()) {
            return joinMallList;
        }
        for (CardVoucherRuleOrg org : verifyOrgs) {
            if (org.getNodeType() != null && org.getNodeType() == OrgNodeType.Project.getCode()) {
                JoinMall joinMall = new JoinMall();
                joinMall.setId(org.getNodeId());
                joinMall.setName(org.getNodeName());
                joinMallList.add(joinMall);
            }
        }
        return joinMallList;
    }

    /**
     * 从可核销方组织节点集合中提取 JoinShopList
     * <p>
     * 项目子节点（OrgNodeType.ProjectSubNode=4）→ JoinShop（mallID=ParentID, id=NodeID, name=NodeName）
     *
     * @param verifyOrgs 可核销方组织节点集合（已按 VrID 精确匹配当前版本）
     * @return JoinShop 集合
     */
    public static List<JoinShop> toJoinShopList(List<CardVoucherRuleOrg> verifyOrgs) {
        List<JoinShop> joinShopList = new ArrayList<>();
        if (verifyOrgs == null || verifyOrgs.isEmpty()) {
            return joinShopList;
        }
        for (CardVoucherRuleOrg org : verifyOrgs) {
            if (org.getNodeType() != null && org.getNodeType() == OrgNodeType.ProjectSubNode.getCode()) {
                JoinShop joinShop = new JoinShop();
                joinShop.setMallID(org.getParentId());
                joinShop.setId(org.getNodeId());
                joinShop.setName(org.getNodeName());
                joinShopList.add(joinShop);
            }
        }
        return joinShopList;
    }

    // endregion

    // region 获取卡券模板编号

    /**
     * 获取卡券模板编号
     *
     * @param maxRuleNo 数据库中最大卡券模板编号
     * @param mallID    商场ID
     * @param groupID   集团ID
     * @param shopID    商户ID
     * @param addType   新增类别，具体描述见后台的"CardVoucherRuleService.Add"方法
     * @return 卡券模板编号
     */
    public static String getCouponRuleNo(String maxRuleNo, long mallID, long groupID, long shopID, int addType) {
        // 商户券（addType != 5 是因为商家赠与商场的券应该走商场券模板编号规则）
        if (mallID > 0 && shopID > 0 && addType != 5) {
            return getCouponRuleNoShop(maxRuleNo, mallID, shopID);
        }
        // 商场券 或 集团分配至商场券
        else if (mallID > 0) {
            return getCouponRuleNoMall(maxRuleNo, mallID);
        }
        // 集团券
        else if (groupID > 0) {
            return getCouponRuleNoGroup(maxRuleNo, groupID);
        }

        return "";
    }

    // region 获取卡券模板编号【商场】

    /**
     * 获取卡券模板编号【商场】
     *
     * @param maxRuleNo 数据库中最大卡券模板编号
     * @param mallID    商场ID
     * @return 卡券模板编号
     */
    private static String getCouponRuleNoMall(String maxRuleNo, long mallID) {
        String dqTime = LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMdd"));
        String mallIdStr = String.valueOf(mallID);

        // 判断当前编号是否为空或者是否为同一天的
        if (maxRuleNo == null || maxRuleNo.isEmpty()
                || !dqTime.equals(maxRuleNo.substring(mallIdStr.length() + 2, mallIdStr.length() + 10))) {
            return RULE_NO_PREFIX_MALL + mallID + dqTime + "0001";
        }

        String number = String.format("%04d",
                Integer.parseInt(maxRuleNo.substring(mallIdStr.length() + 10)) + 1);
        return RULE_NO_PREFIX_MALL + mallID + dqTime + number;
    }

    // endregion

    // region 获取卡券模板编号【集团】

    /**
     * 获取卡券模板编号【集团】
     *
     * @param maxRuleNo 数据库中最大卡券模板编号
     * @param groupID   集团ID
     * @return 卡券模板编号
     */
    private static String getCouponRuleNoGroup(String maxRuleNo, long groupID) {
        // 固定集团ID长度
        String groupIdStr = String.format("%04d", groupID);

        String dqTime = LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMdd"));

        // 判断当前编号是否为空或者是否为同一天的
        if (maxRuleNo == null || maxRuleNo.isEmpty()
                || !dqTime.equals(maxRuleNo.substring(groupIdStr.length() + 4, groupIdStr.length() + 12))) {
            return RULE_NO_PREFIX_GROUP + groupIdStr + dqTime + "0001";
        }

        String number = String.format("%04d",
                Integer.parseInt(maxRuleNo.substring(groupIdStr.length() + 12)) + 1);
        return RULE_NO_PREFIX_GROUP + groupIdStr + dqTime + number;
    }

    // endregion

    // region 获取卡券模板编号【商户】

    /**
     * 获取卡券模板编号【商户】
     *
     * @param maxRuleNo 数据库中最大卡券模板编号
     * @param mallID    商场ID
     * @param shopID    商户ID
     * @return 卡券模板编号
     */
    private static String getCouponRuleNoShop(String maxRuleNo, long mallID, long shopID) {
        // 固定商户ID长度
        String shopIdStr = String.format("%07d", shopID);

        String dqTime = LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMdd"));

        // 判断当前编号是否为空或者是否为同一天的
        if (maxRuleNo == null || maxRuleNo.isEmpty()
                || !dqTime.equals(maxRuleNo.substring(shopIdStr.length() + 4, shopIdStr.length() + 12))) {
            return RULE_NO_PREFIX_SHOP + shopIdStr + dqTime + "0001";
        }

        String number = String.format("%04d",
                Integer.parseInt(maxRuleNo.substring(shopIdStr.length() + 12)) + 1);
        return RULE_NO_PREFIX_SHOP + shopIdStr + dqTime + number;
    }

    // endregion

    // endregion

    // region 获取投放渠道编号

    /**
     * 获取投放渠道编号
     *
     * @param maxRuleNo 数据库中最大编号
     * @return 投放渠道编号
     */
    public static String getPutInChannelRuleNo(String maxRuleNo) {
        String dqTime = LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMdd"));

        // 编号格式：QD + yyyyMMdd + 4位序号，共14位；长度不足或日期不符时重置为初始值
        if (maxRuleNo == null || maxRuleNo.length() < 14 || !dqTime.equals(maxRuleNo.substring(2, 10))) {
            return "QD" + dqTime + "0001";
        }

        String number = String.format("%04d", Integer.parseInt(maxRuleNo.substring(10)) + 1);
        return "QD" + dqTime + number;
    }

    // endregion

    // region 生成券简介

    /**
     * 生成券简介
     *
     * @param type           券类型
     * @param discountAmount 折扣金额
     * @param insteadMoney   抵用金额
     * @param insteadTime    抵用时间
     * @param deductible     抵扣金额
     * @param reduceMoney    减免金额
     * @param exchangeInfo   兑换信息
     * @param youHuiInfo     优惠信息
     * @param desc           描述
     * @return 券简介
     */
    public static String generateCouponDesc(CardVoucherType type, Double discountAmount, double insteadMoney,
                                            long insteadTime, Double deductible, Double reduceMoney,
                                            String exchangeInfo, String youHuiInfo, String desc) {
        CardVoucherRule cvr = new CardVoucherRule();
        cvr.setType(type.getCode());
        cvr.setDiscountAmount(discountAmount);
        cvr.setInsteadMoney(insteadMoney);
        cvr.setInsteadTime(insteadTime);
        cvr.setDeductible(deductible);
        cvr.setReduceMoney(reduceMoney);
        cvr.setExchangeInfo(exchangeInfo);
        cvr.setYouHuiInfo(youHuiInfo);
        cvr.setDesc(desc);
        return generateCouponDesc(cvr);
    }

    /**
     * 生成券简介
     *
     * @param cvr 券模板规则
     * @return 券简介
     */
    public static String generateCouponDesc(CardVoucherRule cvr) {
        String desc = "";

        CardVoucherType anEnum = CommonEnum.getEnum(cvr.getType(), CardVoucherType.class);
        switch (anEnum) {
            case DiscountCoupon:
                desc = String.format("凭此券消费打%s折", BigDecimal.valueOf(cvr.getDiscountAmount()).stripTrailingZeros().toPlainString());
                break;
            case ParkingTicket:
                if (cvr.getInsteadTime() == 0) {
                    desc = String.format("凭此券可以抵用停车费%s元", BigDecimal.valueOf(cvr.getInsteadMoney()).stripTrailingZeros().toPlainString());
                } else {
                    desc = String.format("凭此券可以免费停车%s分钟;", cvr.getInsteadTime());
                }
                break;
            case Vouchers:
                if (cvr.getDeductible() == null || cvr.getDeductible() == 0) {
                    desc = String.format("价值%s元代金券一张", BigDecimal.valueOf(cvr.getReduceMoney()).stripTrailingZeros().toPlainString());
                } else {
                    desc = String.format("价值%s元代金券一张，满%s元可以使用",
                            BigDecimal.valueOf( cvr.getReduceMoney()).stripTrailingZeros().toPlainString(), BigDecimal.valueOf(cvr.getDeductible()).stripTrailingZeros().toPlainString());
                }
                break;
            case ExchangeVoucher:
            case EntranceVoucher:
                // 入场券的入场说明也放在"ExchangeInfo"中
                desc = cvr.getExchangeInfo();
                break;
            case Coupon:
                desc = cvr.getYouHuiInfo();
                break;
            default:
                desc = cvr.getDesc() == null ? "" : cvr.getDesc();
                break;
        }

        return desc;
    }

    /**
     * 生成券简介
     *
     * @param cvr 券模板规则V2
     * @return 券简介
     */
    public static String generateCouponDesc(CardVoucherRuleV2 cvr) {
        String desc = "";

        CardVoucherType anEnum = CommonEnum.getEnum(cvr.getType(), CardVoucherType.class);
        switch (anEnum) {
            case DiscountCoupon:
                desc = String.format("凭此券消费打%s折", BigDecimal.valueOf(cvr.getDiscountAmount()).stripTrailingZeros().toPlainString());
                break;
            case ParkingTicket:
                if (cvr.getInsteadTime() == 0) {
                    desc = String.format("凭此券可以抵用停车费%s元", BigDecimal.valueOf(cvr.getInsteadMoney()).stripTrailingZeros().toPlainString());
                } else {
                    desc = String.format("凭此券可以免费停车%s分钟;", cvr.getInsteadTime());
                }
                break;
            case Vouchers:
                if (cvr.getDeductible() == null || cvr.getDeductible() == 0) {
                    desc = String.format("价值%s元代金券一张", BigDecimal.valueOf(cvr.getReduceMoney()).stripTrailingZeros().toPlainString());
                } else {
                    desc = String.format("价值%s元代金券一张，满%s元可以使用",
                            BigDecimal.valueOf(cvr.getReduceMoney()).stripTrailingZeros().toPlainString(), BigDecimal.valueOf(cvr.getDeductible()).stripTrailingZeros().toPlainString());
                }
                break;
            case ExchangeVoucher:
            case EntranceVoucher:
                desc = cvr.getExchangeInfo();
                break;
            case Coupon:
                desc = cvr.getYouHuiInfo();
                break;
            default:
//                desc = cvr.getDesc() == null ? "" : cvr.getDesc();
                desc = "";
                break;
        }

        return desc;
    }

    // endregion

    // region 获取指定日期是星期几的数字

    /**
     * 获取指定日期是星期几的数字
     *
     * @param dt 指定日期，不传就是今天
     * @return 星期数字（1-7）
     */
    public static int getDayOfWeek(LocalDateTime dt) {
        if (dt == null) {
            dt = LocalDateTime.now();
        }

        switch (dt.getDayOfWeek()) {
            case MONDAY:
                return 1;
            case TUESDAY:
                return 2;
            case WEDNESDAY:
                return 3;
            case THURSDAY:
                return 4;
            case FRIDAY:
                return 5;
            case SATURDAY:
                return 6;
            case SUNDAY:
                return 7;
            default:
                return 1;
        }
    }

    /**
     * 获取今天是星期几的数字
     *
     * @return 星期数字（1-7）
     */
    public static int getDayOfWeek() {
        return getDayOfWeek(null);
    }

    // endregion

    // region 根据券类型获取其要展示的类型描述

    /**
     * 根据券类型获取其要展示的类型描述
     *
     * @param type 券类型枚举
     * @return 券类型枚举对应的描述
     */
    public static String getTypeDesc(CardVoucherType type) {
        if (type == null) {
            return "";
        }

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
     * @param typeInt 券类型枚举
     * @return 券类型枚举对应的描述
     */
    public static String getTypeDesc2(int typeInt) {
        CardVoucherType type = CommonEnum.getEnum(typeInt, CardVoucherType.class);
        if (type == null) {
            return "";
        }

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

    // endregion

    // region 格式化TimeSpan

    /**
     * 格式化TimeSpan
     *
     * @param time 时间段
     * @return 格式化后的字符串
     */
    private static String timeSpanFormat(LocalTime time) {
        if (time == null || time.equals(LocalTime.MIDNIGHT)) {
            return "00:00";
        }

        return String.format("%02d:%02d", time.getHour(), time.getMinute());
    }

    // endregion

    // region 获取时段

    /**
     * 获取时段
     *
     * @param partTimeList 每周可用时段
     * @param dptList      每日可用时段
     * @return 时段描述
     */
    public static String getPartTime(List<Integer> partTimeList, List<DailyPartTime> dptList) {
        String msg = "";

        if (partTimeList == null) {
            partTimeList = new ArrayList<>();
        }
        if (dptList == null) {
            dptList = new ArrayList<>();
        }

        if (partTimeList.size() == 7 && partTimeList.contains(1) && partTimeList.contains(2)
                && partTimeList.contains(3) && partTimeList.contains(4) && partTimeList.contains(5)
                && partTimeList.contains(6) && partTimeList.contains(7)) {
            msg = "周一至周日";
        }

        if (partTimeList.size() == 6 && partTimeList.contains(1) && partTimeList.contains(2)
                && partTimeList.contains(3) && partTimeList.contains(4) && partTimeList.contains(5)
                && partTimeList.contains(6)) {
            msg = "周一至周六";
        }

        if (partTimeList.size() == 5 && partTimeList.contains(1) && partTimeList.contains(2)
                && partTimeList.contains(3) && partTimeList.contains(4) && partTimeList.contains(5)) {
            msg = "周一至周五";
        }

        if (partTimeList.size() == 4 && partTimeList.contains(1) && partTimeList.contains(2)
                && partTimeList.contains(3) && partTimeList.contains(4)) {
            msg = "周一至周四";
        }

        if (partTimeList.size() == 3 && partTimeList.contains(1) && partTimeList.contains(2)
                && partTimeList.contains(3)) {
            msg = "周一至周三";
        }

        if (dptList.isEmpty() && !msg.isEmpty()) {
            return msg;
        }

        if (!dptList.isEmpty() && !msg.isEmpty()) {
            StringBuilder sb = new StringBuilder(msg);
            for (DailyPartTime item : dptList) {
                if (item.getWeek() == 1) {
                    sb.append(String.format("  %s:%s - %s:%s、",
                            timeConvertToZero(item.getTimeBegin().getHour()),
                            timeConvertToZero(item.getTimeBegin().getMinute()),
                            timeConvertToZero(item.getTimeEnd().getHour()),
                            timeConvertToZero(item.getTimeEnd().getMinute())));
                }
            }
            return sb.substring(0, sb.length() - 1);
        }

        String partTime = "";
        int week = 0;

        if (partTimeList.contains(1)) {
            partTime += "周一";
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
            StringBuilder sb = new StringBuilder(partTime);
            for (DailyPartTime item : dptList) {
                if (item.getWeek() == week) {
                    sb.append(String.format("  %s:%s - %s:%s、",
                            timeConvertToZero(item.getTimeBegin().getHour()),
                            timeConvertToZero(item.getTimeBegin().getMinute()),
                            timeConvertToZero(item.getTimeEnd().getHour()),
                            timeConvertToZero(item.getTimeEnd().getMinute())));
                }
            }
            if (sb.length() > 0 && sb.charAt(sb.length() - 1) == '、') {
                partTime = sb.substring(0, sb.length() - 1);
            } else {
                partTime = sb.toString();
            }
        }

        return partTime;
    }

    /**
     * 转换
     *
     * @param time 时间
     * @return 格式化后的字符串
     */
    private static String timeConvertToZero(int time) {
        return time == 0 ? "00" : String.format("%02d", time);
    }

    // endregion

    // region 投放ID加密解密处理

    /**
     * 投放ID加密
     *
     * @param picmIdList 投放ID列表
     * @return 加密后的投放ID列表
     */
    public static List<String> picmIdEncrypt(List<Long> picmIdList) {
        List<String> result = new ArrayList<>();
        if (picmIdList != null) {
            for (Long item : picmIdList) {
                result.add(encryptDes3(String.valueOf(item)));
            }
        }
        return result;
    }

    /**
     * 投放ID加密
     *
     * @param picmId 投放ID
     * @return 加密后的投放ID
     */
    public static String picmIdEncrypt(Long picmId) {
        return encryptDes3(String.valueOf(picmId));
    }

    /**
     * 投放ID解密
     *
     * @param picmIdList 投放ID列表
     * @return 解密后的投放ID列表
     */
    public static List<Long> picmIdDecrypt(List<String> picmIdList) {
        List<Long> result = new ArrayList<>();
        if (picmIdList != null) {
            for (String item : picmIdList) {
                result.add(Long.parseLong(decryptDes3(item)));
            }
        }
        return result;
    }

    /**
     * 投放ID解密
     *
     * @param picmId 投放ID
     * @return 解密后的投放ID
     */
    public static String picmIdDecrypt(long picmId) {
        return decryptDes3(String.valueOf(picmId));
    }

    /**
     * DES3加密（模拟C#的Mc.Web.Util.EncryptHelper.DES3Encrypt）
     *
     * @param input 输入字符串
     * @return 加密后的字符串
     */
    private static String encryptDes3(String input) {
        //需要实现DES3加密，或者引入Mc.Web.Util.EncryptHelper的Java版本 （过期方法 不调整）
        // 临时返回原值，实际使用时需要实现
        return input;
    }

    /**
     * DES3解密（模拟C#的Mc.Web.Util.EncryptHelper.DES3Decrypt）
     *
     * @param input 输入字符串
     * @return 解密后的字符串
     */
    private static String decryptDes3(String input) {
        // 需要实现DES3解密，或者引入Mc.Web.Util.EncryptHelper的Java版本 （过期方法 不调整）
        // 临时返回原值，实际使用时需要实现
        return input;
    }

    // endregion

    // region 合成新的VCode

    /**
     * 合成新的VCode
     *
     * @param type     卡券类型
     * @param oldVCode 旧VCode
     * @param showType 展示类型 CouponShowType
     * @return 新的VCode
     */
    public static String synthetizeVCode(int type, String oldVCode, int showType) {
        CardVoucherType cardType = CommonEnum.getEnum(type, CardVoucherType.class);
        switch (cardType) {
            case Vouchers:
                return "957" + "01" + oldVCode;
            case DiscountCoupon:
                return "957" + "02" + oldVCode;
            case ExchangeVoucher:
                return "957" + "03" + oldVCode;
            case Coupon:
                return "957" + "04" + oldVCode;
            case ParkingTicket:
                return "957" + "05" + oldVCode;
            case BuyCoupons:
                return "957" + "06" + oldVCode;
            case EntranceVoucher:
                return "957" + "07" + oldVCode;
            default:
                return oldVCode;
        }
    }

    // endregion

    // region 券中心的券码

    /**
     * 券中心的券码
     *
     * @param vcode 券码
     * @return 券中心的券码
     */
    public static String getCenterVCode(String vcode) {
        if (vcode == null || vcode.trim().isEmpty()) {
            return vcode;
        }
        String platformTypeStr = String.format("%02d", CouponBusiness.PLATFORMTYPE_VALUE);
        return String.format("91%s%s", platformTypeStr, vcode);
    }

    // endregion

    // region 对查询的字段进行控制

    private static final int MAX_SELECT_SIZE = 100; // 系统控制最大显示长度为100

    /**
     * 对查询的字段进行控制
     *
     * @param fieldName     字段名
     * @param fieldValue    字段值
     * @param maxSelectSize 最大选择数量
     * @return 是否通过校验
     */
    public static boolean checkAutoCompleteField(String fieldName, String fieldValue, int maxSelectSize) {
        // 此处做如下两个校验规则
        // 校验1：目前支持fieldName为"RuleNo"和"Name"的字段，以后此处扩展
        List<String> fields = new ArrayList<>();
        fields.add("RuleNo");
        fields.add("Name");
        if (!fields.contains(fieldName)) {
            return false;
        }

        // 校验2：对最大长度maxSelectSize进行校验，防止恶意改参数攻击
        return maxSelectSize < MAX_SELECT_SIZE && maxSelectSize > 0;
    }

    // endregion

    // region 有效期描述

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
     * @return 有效期描述
     */
    public static String getUseSpanDsc(Integer indateType, LocalDateTime fixedDateBegin, LocalDateTime fixedDateEnd,
                                       int delayEffectiveDays, LocalTime delayEffectiveTime, Integer effectiveDays,
                                       LocalTime effectiveTime, Integer dateCycleType) {
        IndateType anEnum = CommonEnum.getEnum(indateType, IndateType.class);
        DateCycleType cycleType = CommonEnum.getEnum(dateCycleType, DateCycleType.class);
        switch (anEnum) {
            case None:
                return "";
            case Empty:
                return "该券有效期在发券后生成";
            case Fixed:
                return getUseSpanDscFixed(fixedDateBegin, fixedDateEnd);
            case RelativeDays:
                return getUseSpanDscRelativeDays(delayEffectiveDays, delayEffectiveTime, effectiveDays, effectiveTime);
            case RelativeCycle:
                return getUseSpanDscRelativeCycle(cycleType);
            default:
                return "";
        }
    }

    // region 2. 固定日期

    /**
     * 2. 固定日期
     *
     * @param fixedDateBegin 固定日期-开始时间
     * @param fixedDateEnd   固定日期-结束时间
     * @return 有效期描述
     */
    private static String getUseSpanDscFixed(LocalDateTime fixedDateBegin, LocalDateTime fixedDateEnd) {
        LocalTime startTime = fixedDateBegin.toLocalTime();
        LocalTime endTime = fixedDateEnd.toLocalTime();
        return String.format("%s %s 至 %s %s",
                fixedDateBegin.format(DateTimeFormatter.ofPattern("yyyy-MM-dd")),
                getUseSpanTimeDsc(startTime, 1),
                fixedDateEnd.format(DateTimeFormatter.ofPattern("yyyy-MM-dd")),
                getUseSpanTimeDsc(endTime, 2));
    }

    // endregion

    // region 3. 相对有效期（天数）

    /**
     * 3. 相对有效期（天数）
     *
     * @param delayEffectiveDays 领取多少天后生效
     * @param delayEffectiveTime 领取后多少天的几点几分几秒生效
     * @param effectiveDays      领取后多少天有效
     * @param effectiveTime      领取后多少天的几点几分几秒失效
     * @return 有效期描述
     */
    private static String getUseSpanDscRelativeDays(int delayEffectiveDays, LocalTime delayEffectiveTime,
                                                    int effectiveDays, LocalTime effectiveTime) {
        // 生效天数描述
        String delayDesc = "当天";
        // 失效天数描述
        String effectiveDesc = "当天";
        // 天数描述模板
        String daysDescFormat = "第%s天";
        if (delayEffectiveDays > 0) {
            delayDesc = String.format(daysDescFormat, (delayEffectiveDays + 1));
        }
        if (effectiveDays > 1) {
            effectiveDesc = String.format(daysDescFormat, effectiveDays);
        }
        return String.format("领券后%s%s生效，生效%s%s失效",
                delayDesc, getUseSpanTimeDsc(delayEffectiveTime, 1),
                effectiveDesc, getUseSpanTimeDsc(effectiveTime, 2));
    }

    // endregion

    // region 4. 相对有效期（周期）

    /**
     * 4. 相对有效期（周期）
     *
     * @param dateCycleType 领取后生效的相对周期类别
     * @return 有效期描述
     */
    private static String getUseSpanDscRelativeCycle(DateCycleType dateCycleType) {
        if (dateCycleType == null || dateCycleType == DateCycleType.None) {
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
            default:
                break;
        }

        return String.format("领券后立即生效，%s有效", dateCycleTypeDesc);
    }

    // endregion

    /**
     * 有效期 获取其对应的时分秒描述
     *
     * @param time 时分秒
     * @param type 类别（1：起始时间，2：结束时间）
     * @return 时分秒的描述
     */
    private static String getUseSpanTimeDsc(LocalTime time, int type) {
        if (time == null) {
            return "";
        }

        // 起始时间是00:00:00 或 结束时间是23:59:59
        if ((type == 1 && time.compareTo(LocalTime.of(0, 0, 59)) <= 0)
                || (type == 2 && time.compareTo(LocalTime.of(23, 59, 0)) >= 0)) {
            return "";
        }

        return timeSpanFormat(time);
    }

    // region 生成券列表的有效期描述（用户已领券之后的描述）

    /**
     * 生成券列表的有效期描述（用户已领券之后的描述）
     * 效果：1. 明天 时:分 即将过期、2. 后天 时:分 即将过期、3. 7天内过期、……
     *
     * @param enableTime  券启用时间
     * @param overdueTime 券过期时间
     * @param state       券状态
     * @param useState    券使用状态
     * @return 有效期描述
     */
    public static String getUseSpanDescList(LocalDateTime enableTime, LocalDateTime overdueTime,
                                            int state, int useState) {
        LocalDateTime nowTime = LocalDateTime.now();

        // 1. 处于"冻结"状态的券的有效期说明
        // 只有处于 未使用 的券才可能会显示 不可用 的描述
        if (useState == UseCouponState.Normal.getCode()) {
            if (state == State.Freezed.getCode()) {
                return "处于冻结状态暂不可用";
            } else if (state == State.Deleted.getCode()) {
                return "处于删除状态不可用";
            }
        }

        // 2. 还未到生效时间的，直接展示具体的生效时间
        if (enableTime != null && enableTime.isAfter(nowTime)) {
            // 2.1. 非今年生效的有 年
            String enableTimeFormat = "yyyy.MM.dd HH:mm";
            // 2.2. 今年生效的没有 年
            if (enableTime.getYear() == nowTime.getYear()) {
                enableTimeFormat = "MM.dd HH:mm";
            }
            return String.format("将于 %s 生效", enableTime.format(DateTimeFormatter.ofPattern(enableTimeFormat)));
        }

        // 当前距离该券过期的天数
        int dimDays = (int) (overdueTime.toLocalDate().toEpochDay() - nowTime.toLocalDate().toEpochDay());

        // 3. 3天以外过期的 或 已经过期的，在列表中不展示过期时间
        if (dimDays >= 3 || dimDays < 0) {
            return "";
        }

        // 4. 今天、明天、后天
        switch (dimDays) {
            case 0:
                return String.format("今天 %s 即将过期",
                        overdueTime.format(DateTimeFormatter.ofPattern("HH:mm")));
            case 1:
                return String.format("明天 %s 即将过期",
                        overdueTime.format(DateTimeFormatter.ofPattern("HH:mm")));
            case 2:
                return String.format("后天 %s 即将过期",
                        overdueTime.format(DateTimeFormatter.ofPattern("HH:mm")));
            default:
                return "";
        }
    }

    /**
     * 生成券列表的有效期描述（用户已领券之后的描述）【老_兼容小程序】
     *
     * @param enableTime  券启用时间
     * @param overdueTime 券过期时间
     * @return 有效期描述
     */
    public static String getUseSpanDescListOld(LocalDateTime enableTime, LocalDateTime overdueTime) {
        LocalDateTime nowTime = LocalDateTime.now();

        // 有效期展示格式
        String useSpanDescFormat = "%s至%s";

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
        return String.format(useSpanDescFormat,
                enableTime.format(DateTimeFormatter.ofPattern(enableTimeFormat)),
                overdueTime.format(DateTimeFormatter.ofPattern(overdueTimeFormat)));
    }

    // endregion

    // endregion

    // region 得到最后修改的时间和修改人的描述

    /**
     * 得到最后修改的时间和修改人的描述
     *
     * @param createName 创建人名称
     * @param updateName 更新人名称
     * @param updateTime 更新时间
     * @return 最后修改描述
     */
    public static String getUserModifiedDsc(String createName, String updateName, LocalDateTime updateTime) {
        String lastUsername = "";
        if (updateName != null && !updateName.isEmpty()) {
            lastUsername = updateName;
        } else {
            lastUsername = createName;
        }
        return updateTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + "," + lastUsername;
    }

    // endregion

    // region 验证每日可用时段

    /**
     * 验证每日可用时段
     *
     * @param dptList  每日可用时段集合
     * @param errorMsg 返回错误信息
     * @return 是否验证通过
     */
    public static boolean verifyPartTime(List<DailyPartTime> dptList, StringBuilder errorMsg) {
        errorMsg.setLength(0);
        if (dptList == null || dptList.isEmpty()) {
            return true;
        }

        boolean isError = true;
        LocalTime time = LocalTime.now();
        int week = CouponBusiness.getDayOfWeek();

        for (DailyPartTime item : dptList) {
            if (item.getWeek() == week) {
                LocalTime beginTime = item.getTimeBegin();
                LocalTime endTime = item.getTimeEnd();
                if (time.isAfter(beginTime) && time.isBefore(endTime)) {
                    isError = false;
                }
                errorMsg.append(String.format(" %s:%s:%s - %s:%s:%s ",
                        item.getTimeBegin().getHour() == 0 ? "00" : item.getTimeBegin().getHour(),
                        item.getTimeBegin().getMinute() == 0 ? "00" : item.getTimeBegin().getMinute(),
                        item.getTimeBegin().getSecond() == 0 ? "00" : item.getTimeBegin().getSecond(),
                        item.getTimeEnd().getHour() == 0 ? "00" : item.getTimeEnd().getHour(),
                        item.getTimeEnd().getMinute() == 0 ? "00" : item.getTimeEnd().getMinute(),
                        item.getTimeEnd().getSecond() == 0 ? "00" : item.getTimeEnd().getSecond()));
            }
        }

        return isError;
    }

    // endregion

    // region 将券核销方转换成券模板中对应的操作方

    /**
     * 将券核销方转换成券模板中对应的操作方
     *
     * @param verifi 核销方
     * @return 操作方
     */
    public static OperationMethod getOperaType(VerificationType verifi) {
        OperationMethod operaType = OperationMethod.None;
        if (verifi == VerificationType.MallVerification) {
            operaType = OperationMethod.Mall;
        } else if (verifi == VerificationType.ShopVerification) {
            operaType = OperationMethod.Shop;
        }
        return operaType;
    }

    // endregion

    // region 消息中心券种类转换成卡券实际的券种类枚举

    /**
     * 获取选中的推送类型（int集合）
     *
     * @param ctypelst 券类型列表值
     * @return 推送类型列表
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

    /**
     * 获取选中的推送类型（枚举集合）
     *
     * @param ctypelst 券类型列表值
     * @return 券类型枚举列表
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

    // endregion

    // region 根据券发送渠道，来限制发券方相关信息的值

    /**
     * 根据券发送渠道，来限制发券方相关信息的值
     *
     * @param sendType      发券方
     * @param sendShopID    发券商户ID
     * @param changeChannel 券发放渠道
     * @return 操作方和发券商户ID的元组
     */
    public static SendInfoResult getSendInfo(OperationMethod sendType, long sendShopID,
                                             CouponChangeChannelV2 changeChannel) {
        // 非"后台发券"、"猫管家发券"、"盒子发券"时，不能传入"发券方"和"发券商户ID"
        if (changeChannel != CouponChangeChannelV2.MPSendCoupon
                && changeChannel != CouponChangeChannelV2.MallManager
                && changeChannel != CouponChangeChannelV2.MallcooShopBox) {
            sendType = OperationMethod.None;
            sendShopID = 0;
        }
        return new SendInfoResult(sendType, sendShopID);
    }

    /**
     * 发送信息结果类
     */
    public static class SendInfoResult {
        private final OperationMethod operationMethod;
        private final long shopId;

        public SendInfoResult(OperationMethod operationMethod, long shopId) {
            this.operationMethod = operationMethod;
            this.shopId = shopId;
        }

        public OperationMethod getOperationMethod() {
            return operationMethod;
        }

        public long getShopId() {
            return shopId;
        }
    }

    // endregion

    // region 如果是第三方条形码或二维码，则去掉以"957"开头的五位前缀

    /**
     * 如果是第三方条形码或二维码，则去掉以"957"开头的五位前缀
     *
     * @param vCode    原始完整券码
     * @param showType 券码展示类型
     * @return 处理后的券码
     */
    public static String getVCodeByShowType(String vCode, CouponShowType showType) {
        if (vCode == null || vCode.trim().isEmpty()) {
            return vCode;
        }
        if (showType == CouponShowType.ThirdPartyBarCode || showType == CouponShowType.ThirdPartyQRCode) {
            if (vCode.startsWith("957")) {
                vCode = vCode.substring(5);
            } else {
                vCode = vCode.substring(2);
            }
        }
        return vCode;
    }

    // endregion

    // region 券码生成对应的 条码 或 二维码 展示

    /**
     * 券码生成对应的 条码 或 二维码 展示
     *
     * @param vCode          券码
     * @param urlEncodeVCode 用HttpUtility.UrlEncode(vCode)编码过的券码
     * @param showType       券码展示类型
     * @return 码的URL
     */
    public static String getCodeUrl(String vCode, String urlEncodeVCode, CouponShowType showType) {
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
        codeUrl = (showType == CouponShowType.QRCode || showType == CouponShowType.ThirdPartyQRCode)
                ? qrCodeUrl : barCodeUrl;

        return codeUrl;
    }

    // endregion

    // region BI发券类型枚举转换

    /**
     * 获取传输给BI接口的Source
     *
     * @param type 发券类型枚举
     * @return BI接口Source值
     */
    public static int getBiSource(MpPutInCouponType type) {
        int source = 1;
        switch (type) {
            case BI:
                source = 1;
                break;
            case Marketing:
                source = 2;
                break;
            default:
                break;
        }
        return source;
    }

    // endregion

    // region 券码格式校验

    /**
     * 券码格式校验
     *
     * @param vcode 券码
     * @return 是否格式正确
     */
    public static boolean vCodeFormatCheck(String vcode) {
        // 支持特殊字符：`~!@#$%^&*()_+-={}[]?|,.:;
        Pattern pattern = Pattern.compile("^[0-9a-zA-Z`~!@#$%^&*()_+\\-={}\\[\\]?|,.:;]{1,32}$");
        return pattern.matcher(vcode).matches();
    }

    // endregion

    // region 券码的展示

    /**
     * 对券码进行样式转换
     *
     * @param oldVCode 原始券码
     * @return 格式化后的券码
     */
    public static String getPresentationVCode(String oldVCode) {
        if (oldVCode == null || oldVCode.isEmpty()) {
            return oldVCode;
        }
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < oldVCode.length(); i++) {
            if (i % 4 == 0 && i > 0) {
                sb.append(" ");
            }
            sb.append(oldVCode.charAt(i));
        }
        return sb.toString();
    }

    // endregion

    // region 券有效期 天数描述

    /**
     * 券有效期 天数描述
     *
     * @param day     天数
     * @param addDays 需要往上增加的天数
     * @return 天数描述
     */
    public static String getDayDesc(int day, int addDays) {
        String dayDesc = "";
        if (day == 0) {
            dayDesc = "当天";
        } else {
            dayDesc = String.format("第%s天", (day + addDays));
        }
        return dayDesc;
    }

    // endregion

    // region 获取星期描述

    /**
     * 获取星期描述
     *
     * @param week 星期数字
     * @return 星期描述
     */
    public static String getWeekDesc(int week) {
        String weekDesc = "";
        switch (week) {
            case 1:
                weekDesc = "周一";
                break;
            case 2:
                weekDesc = "周二";
                break;
            case 3:
                weekDesc = "周三";
                break;
            case 4:
                weekDesc = "周四";
                break;
            case 5:
                weekDesc = "周五";
                break;
            case 6:
                weekDesc = "周六";
                break;
            case 7:
                weekDesc = "周日";
                break;
            default:
                break;
        }

        return weekDesc;
    }

    // endregion

    // region 获取券模板可用业务描述

    /**
     * 获取券模板可用业务描述
     *
     * @param isAllApplyBusiness 是否所有业务可用
     * @param applyChannelList   可用的业务集合
     * @return 业务描述
     */
    public static String getApplyChannelDesc(boolean isAllApplyBusiness, List<Integer> applyChannelList) {
        if (isAllApplyBusiness) {
            return "全部业务";
        } else {
            if (applyChannelList == null) {
                applyChannelList = new ArrayList<>();
            }
            StringBuilder applyChannelDescBuilder = new StringBuilder();
            for (int applyChannel : applyChannelList) {
                CouponChangeChannelV2 channelV2 = CommonEnum.getEnum(applyChannel, CouponChangeChannelV2.class);
                applyChannelDescBuilder.append(channelV2.getDesc()).append("、");
            }
            String result = applyChannelDescBuilder.toString();
            return result.endsWith("、") ? result.substring(0, result.length() - 1) : result;
        }
    }

    // endregion

    // region 获取券模板适用商场描述

    /**
     * 获取券模板适用商场描述
     *
     * @param mallName     券对应的当前商场名称
     * @param joinMallList 券适用商场集合
     * @return 商场描述
     */
    public static String getJoinMallDesc(String mallName, List<JoinMall> joinMallList) {
        if (joinMallList == null || joinMallList.isEmpty()) {
            return mallName;
        }

        StringBuilder joinMallDescBuilder = new StringBuilder();
        for (JoinMall joinMall : joinMallList) {
            joinMallDescBuilder.append(joinMall.getName()).append("、");
        }
        String result = joinMallDescBuilder.toString();
        return result.endsWith("、") ? result.substring(0, result.length() - 1) : result;
    }

    // endregion

    // region 获取券过期状态

    /**
     * 获取券过期状态
     *
     * @param useState    券当前状态
     * @param overdueTime 券过期时间
     * @return 更新后的状态
     */
    public static Integer getExpireState(int useState, LocalDateTime overdueTime) {
        // 注：只有未使用且到了过期时间的券，状态才需要变更为已过期

        if (useState != UseCouponState.Normal.getCode()) {
            return useState;
        }

        if (overdueTime == null) {
            return useState;
        }

        if (!overdueTime.isAfter(LocalDateTime.now())) {
            return UseCouponState.Expire.getCode();
        }

        return useState;
    }

    // endregion

    // region 根据相关ID获取当前进入层级

    /**
     * 根据相关ID获取当前进入层级
     *
     * @param groupID 集团ID
     * @param mallID  商场ID
     * @param shopID  商户ID
     * @return 层级类型
     */
    public static LevelType getLevelByID(Long groupID, Long mallID, Long shopID) {
        if (shopID != null && shopID > 0) {
            return LevelType.Shop;
        } else if (groupID != null && groupID > 0) {
            return LevelType.Group;
        }

        return LevelType.Mall;
    }

    // endregion

    // region 构建节点ID集合

    /**
     * 构建节点ID集合
     * <p>
     * NodeIDList 有值时直接使用；否则按 shopID → mallID → groupID 顺序取第一个非零值作为单元素集合返回。
     *
     * @param nodeIDList 调用方传入的节点ID集合
     * @param shopID     商户ID（已废弃，兼容旧入参）
     * @param mallID     商场ID（已废弃，兼容旧入参）
     * @param groupID    集团ID（已废弃，兼容旧入参）
     * @return 节点ID集合
     */
    public static List<Long> buildNodeIDList(List<Long> nodeIDList, long shopID, long mallID, long groupID) {
        if (nodeIDList != null && !nodeIDList.isEmpty()) {
            return nodeIDList;
        }
        if (shopID > 0) {
            List<Long> list = new ArrayList<>();
            list.add(shopID);
            return list;
        }
        if (mallID > 0) {
            List<Long> list = new ArrayList<>();
            list.add(mallID);
            return list;
        }
        if (groupID > 0) {
            List<Long> list = new ArrayList<>();
            list.add(groupID);
            return list;
        }
        return new ArrayList<>();
    }

    // endregion

    // region 生成导出定时时间

    /**
     * 生成导出定时时间
     *
     * @return 导出定时时间
     */
    public static LocalDateTime getExportTiming() {
        // 可导出的时间范围
        LocalTime startTime = LocalTime.of(1, 0, 0);
        LocalTime endTime = LocalTime.of(6, 0, 0);

        // 当前时间
        LocalTime nowTime = LocalTime.now();

        // 1. 如果当前已经在可导出时间范围内，则可以即时导出
        if (!nowTime.isBefore(startTime) && !nowTime.isAfter(endTime)) {
            return LocalDateTime.now();
        }

        // 2. 否则就需要到第二天的可导出时间范围内随机一个时间来定时导出
        Random random = new Random();
        LocalTime exportTimingTime = LocalTime.of(random.nextInt(5) + 1, random.nextInt(60), 0);

        return LocalDate.now().plusDays(1).atTime(exportTimingTime);
    }

    // endregion

    // region 生成定时导出描述

    /**
     * 生成定时导出描述
     *
     * @param exportTiming 导出定时时间
     * @return 导出描述
     */
    public static String getExportTimingDesc(LocalDateTime exportTiming) {
        if (exportTiming == null || !exportTiming.isAfter(LocalDateTime.now())) {
            return "";
        }

        return String.format("因您导出的数据量过大，券系统预计在%s7点完成导出，请耐心等待",
                exportTiming.format(DateTimeFormatter.ofPattern("yyyy年MM月dd日")));
    }

    // endregion

    // region 后台展示券码格式化

    /**
     * 格式化后台展示的券码（券明细列表）
     *
     * @param vcode     券码
     * @param useState  使用状态
     * @param vcodeShow 是否显示券码
     * @return 格式化后的券码
     */
    public static String formatMpVCode(String vcode, UseCouponState useState, boolean vcodeShow) {
        if (vcode == null || vcode.isEmpty()) {
            return "";
        }

        if (useState == UseCouponState.Used || !vcodeShow) {
            return formatVCode(vcode, ' ');
        }

        return vcode.substring(0, 1) + "*******" + vcode.substring(vcode.length() - 1);
    }

    private static String formatVCode(String oldVCode, char o) {
        if (oldVCode == null || oldVCode.isEmpty()) {
            return oldVCode;
        }
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < oldVCode.length(); i++) {
            if (i % 4 == 0 && i > 0) {
                sb.append(o);
            }
            sb.append(oldVCode.charAt(i));
        }
        return sb.toString();
    }

    // endregion

    // region 根据券模板编号获取其对应的层级类型（集团券还是商场券还是商户券的编号）

    /**
     * 根据券模板编号获取其对应的层级类型（集团券还是商场券还是商户券的编号）
     *
     * @param ruleNo 券模板编号
     * @return 层级类型
     */
    public static LevelType getLevelTypeForRuleNo(String ruleNo) {
        if (ruleNo == null || ruleNo.trim().isEmpty()) {
            return LevelType.None;
        }

        if (ruleNo.startsWith(RULE_NO_PREFIX_GROUP)) {
            return LevelType.Group;
        } else if (ruleNo.startsWith(RULE_NO_PREFIX_SHOP)) {
            return LevelType.Shop;
        } else if (ruleNo.startsWith(RULE_NO_PREFIX_MALL)) {
            return LevelType.Mall;
        }

        return LevelType.None;
    }

    // endregion

    // region 获取当前时间的天数

    /**
     * 获取当前时间的天数（用于每日领取记录的天数标识）
     *
     * @return 天数
     */
    public static long getDaysNumber() {
        return LocalDateTime.now().toEpochSecond(java.time.ZoneOffset.UTC) / (24 * 60 * 60);
    }

    // endregion

    /**
     * 新券码生成规则
     * @param prefix
     * @return
     */
    public static String getCouponRuleNoV2(String prefix) {
        // 1. 获取当前时间，格式化为 "yyyyMMddHHmmss"（年月日时分秒）
        DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyyMMddHHmmss");
        LocalDateTime now=LocalDateTime.now();
        String dateStr = now.format(formatter);

        // 2. 将纯数字日期字符串转为 long，再转为十六进制（全大写）
        String hexDate = Long.toHexString(Long.parseLong(dateStr)).toUpperCase();

        // 3. 生成 0~99999 的随机整数，并格式化为 5 位数字（不足补零）
        DateTimeFormatter formatter1 = DateTimeFormatter.ofPattern("SSSSS");
        String sssss = now.format(formatter1);
        String randomStr = String.format("%05d", Long.parseLong(sssss));

        // 4. 拼接结果
        return prefix + hexDate + randomStr;
    }
}
