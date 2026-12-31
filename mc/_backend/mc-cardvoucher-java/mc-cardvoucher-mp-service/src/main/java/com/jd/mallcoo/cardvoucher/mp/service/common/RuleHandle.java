package com.jd.mallcoo.cardvoucher.mp.service.common;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.RuleEditVerifyModel;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.cardvoucher.enums.Basic.*;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.mp.service.objmapping.CardVoucherRuleMapping;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import org.springframework.stereotype.Component;

import java.lang.reflect.Field;
import java.util.HashSet;

/**
 * 券模板数据处理
 * 对应 C#: Mc.CardVoucher.MP.Service.Common.RuleHandle
 */
@Component
public class RuleHandle {

    /**
     * 将券模板数据转换为友好可展示的数据
     *
     * @param cvr 券模板
     * @return 规则编辑验证模型
     */
    public static RuleEditVerifyModel ruleInfoToShow(CardVoucherRule cvr) {
        cvr = FieldHandle.entranceVoucherConvert(cvr);

        RuleEditVerifyModel reVerifyModel = CardVoucherRuleMapping.INSTANCE.toRuleEditVerifyModel(cvr);
        CardVoucherType cvt = CommonEnum.getEnum(cvr.getType(), CardVoucherType.class);
        reVerifyModel.setTypeDesc(cvt.getDesc());

        // 有效期描述
        IndateType anEnum = CommonEnum.getEnum(cvr.getIndateType(), IndateType.class);
        switch (anEnum) {
            case Fixed:
                reVerifyModel.setIndateDesc(String.format("固定时间%s的%s生效，%s的%s失效",
                        cvr.getFixedDateBegin().toLocalDate(),
                        cvr.getFixedDateBegin().toLocalTime(),
                        cvr.getFixedDateEnd().toLocalDate(),
                        cvr.getFixedDateEnd().toLocalTime()));
                break;
            case RelativeDays:
                reVerifyModel.setIndateDesc(String.format("发放后%s的%s生效，生效后%s的%s失效",
                        CouponBusiness.getDayDesc(cvr.getDelayEffectiveDays(), 1),
                        cvr.getDelayEffectiveTime(),
                        CouponBusiness.getDayDesc(cvr.getEffectiveDays(), cvr.getDelayEffectiveDays()),
                        cvr.getEffectiveTime()));
                break;
            case RelativeCycle:
                DateCycleType dateCycleType = CommonEnum.getEnum(cvr.getDateCycleType(), DateCycleType.class);
                reVerifyModel.setIndateDesc(String.format("发放后立即生效，生效后%s有效",
                        dateCycleType.getDesc()));
                break;
            default:
                break;
        }

        // 库存总数描述
        reVerifyModel.setStoreCountDesc(String.format("%d份", cvr.getStoreCount()));
        if (cvr.getIsThirdVCode()) {
            reVerifyModel.setStoreCountDesc("使用自定义券码（库存初始为0，建券后，请通过增加库存导入券码）");
            reVerifyModel.setIsThirdVCodeDesc("使用自定义券码");
        }

        // 核销方描述
        VerificationType verificationType = CommonEnum.getEnum(cvr.getVerification(), VerificationType.class);
        reVerifyModel.setVerificationDesc(verificationType.getDesc());
        if (cvr.getVerification() == VerificationType.ShopVerification.getCode() && cvr.getJoinShopList() != null) {
            reVerifyModel.setVerificationDesc(reVerifyModel.getVerificationDesc()
                    + String.format("    %d家商户", cvr.getJoinShopList().size()));
        }

        reVerifyModel.setIsPwdForVerifyDesc(cvr.isPwdForVerify() ? "是" : "否");

        // 停车券优惠描述
        if (cvr.getInsteadMoney() > 0) {
            reVerifyModel.setInsteadDesc(String.format("抵消停车费%s元", cvr.getInsteadMoney()));
        } else if (cvr.getInsteadTime() > 0) {
            reVerifyModel.setInsteadDesc(String.format("抵消停车时长%d分钟", cvr.getInsteadTime()));
        }

        CouponShowType couponShowType = CommonEnum.getEnum(cvr.getShowType(), CouponShowType.class);
        reVerifyModel.setShowTypeDesc(couponShowType.getDesc());

        // 星期、可用时段描述
        // 星期描述
        if (cvr.getPartTimeList() != null && !cvr.getPartTimeList().isEmpty()) {
            StringBuilder weekDesc = new StringBuilder();
            for (var week : cvr.getPartTimeList()) {
                weekDesc.append(CouponBusiness.getWeekDesc(week)).append("、");
            }
            if (weekDesc.length() > 0) {
                reVerifyModel.setWeekDesc(weekDesc.toString().replaceAll("、$", ""));
            }
        }

        // 可用时段描述
        if (cvr.getDptList() != null && !cvr.getDptList().isEmpty()) {
            reVerifyModel.setDptDescList(new HashSet<>());
            for (var dpt : cvr.getDptList()) {
                reVerifyModel.getDptDescList().add(String.format("%s-%s", dpt.getTimeBegin(), dpt.getTimeEnd()));
            }
        }

        // 券适用业务描述
        reVerifyModel.setApplyChannelDesc(CouponBusiness.getApplyChannelDesc(cvr.isAllApplyBusiness(), cvr.getApplyChannelList()));

        // 适用商场描述
        if (cvr.getJoinMallList() != null && !cvr.getJoinMallList().isEmpty()) {
            reVerifyModel.setJoinMallDesc(String.join("、",
                    cvr.getJoinMallList().stream().map(jm -> jm.getName()).toList()));
        }

        // 券优惠金额补差
        reVerifyModel.setIsCompensationDesc(cvr.isCompensation() ? "开启" : "关闭");

        // 券转赠配置
        reVerifyModel.setIsDonationDesc(cvr.getIsDonation() ? "开启" : "关闭");
        if (cvr.getIsDonation()) {
            reVerifyModel.setDonationCountDesc(String.format("可转赠%d次", cvr.getDonationCount()));
        }

        // 补贴比例配置
        if (cvr.isCompensation() && cvr.isCompenScale()) {
            reVerifyModel.setCompenScaleDesc("按商户独立配置商场补贴比例");
        }

        // 券使用范围设置说明
        if (cvr.getIsUseDist()) {
            reVerifyModel.setUseDistDesc(String.format("开启，当用户距离商场%s公里内时，才可在券详情中展示券码", cvr.getDistKM()));
        }

        // 券消息提醒设置说明
        reVerifyModel.setMsgDesc("关闭");
        if (cvr.isExpireMsg()) {
            reVerifyModel.setMsgDesc("开启，券过期提醒");
        }

        // 跳转按钮
        reVerifyModel.setJumpButtonDesc("不展示");
        if (cvr.getJumpButton() != null && cvr.getJumpButton().isShow()) {
            reVerifyModel.setJumpButtonDesc(cvr.getJumpButton().getName());
        }

        if (reVerifyModel.getSingleCosts() == null) {
            reVerifyModel.setSingleCosts(0d);
        }
        return reVerifyModel;
    }

    /**
     * 券模板 新增/编辑 XSS验证
     *
     * @param cvr 券模板实体
     * @return 是否验证通过
     */
    public static boolean xssValidate(CardVoucherRule cvr) {
        if (cvr == null) {
            return true;
        }

        Field[] fields = cvr.getClass().getDeclaredFields();
        for (Field item : fields) {
            item.setAccessible(true);
            try {
                if (item.getName().equals("useDesc")) {
                    cvr.setUseDesc(FieldHandle.xssReplace(cvr.getUseDesc()));
                    continue;
                }
                if (item.getName().equals("youHuiInfo")) {
                    cvr.setYouHuiInfo(FieldHandle.xssReplace(cvr.getYouHuiInfo()));
                    continue;
                }
                if (item.getName().equals("exchangeInfo")) {
                    cvr.setExchangeInfo(FieldHandle.xssReplace(cvr.getExchangeInfo()));
                    continue;
                }

                Object value = item.get(cvr);
                if (value instanceof String) {
                    // XSS验证逻辑简化处理
                    String strValue = (String) value;
                    if (strValue.contains("<script>") || strValue.contains("</script>")) {
                        item.set(cvr, FieldHandle.xssReplace(strValue));
                    }
                }
            } catch (IllegalAccessException e) {
                // 忽略访问异常
            }
        }

        return true;
    }

    /**
     * 获取券规则是否投放
     *
     * @param rule 券规则实体
     * @return 是否已投放
     */
    public static boolean isPutIn(CardVoucherRule rule) {
        return rule.getStoreCount() != rule.getStoreOverCount();
    }

    /**
     * 获取投放控件查询条件的券类别
     *
     * @param cvrType 券类型
     * @param type    类型字符串
     * @return 类型字符串
     */
    public static String selViewGetType(CardVoucherType cvrType, String type) {
        if (cvrType != null && cvrType.getCode() > 0) {
            return String.valueOf(cvrType.getCode());
        } else {
            java.util.List<Integer> typeList = new java.util.ArrayList<>();
            if (type != null && !type.isBlank()) {
                String[] strs = type.split(",");
                for (String item : strs) {
                    int val = Integer.parseInt(item.trim());
                    if (val > 0) {
                        typeList.add(val);
                    }
                }
            } else {
                typeList.add(CardVoucherType.Vouchers.getCode());
                typeList.add(CardVoucherType.DiscountCoupon.getCode());
                typeList.add(CardVoucherType.ExchangeVoucher.getCode());
                typeList.add(CardVoucherType.Coupon.getCode());
                typeList.add(CardVoucherType.ParkingTicket.getCode());
            }
            return String.join(",", typeList.stream().map(String::valueOf).toList());
        }
    }
}
