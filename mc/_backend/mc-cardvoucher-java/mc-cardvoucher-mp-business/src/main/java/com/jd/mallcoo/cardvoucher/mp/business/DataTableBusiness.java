package com.jd.mallcoo.cardvoucher.mp.business;

import com.jd.mallcoo.cardvoucher.common.utils.TimeUtil;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CreateLevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.LevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.OrgNodeType;
import com.jd.mallcoo.cardvoucher.enums.Basic.PlatformType;
import com.jd.mallcoo.cardvoucher.enums.Basic.PutInLevelType;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.enums.Basic.VerificationType;
import com.jd.mallcoo.cardvoucher.entity.basic.PutInChannel;
import com.jd.mallcoo.cardvoucher.entity.basic.UseChannel;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliate;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliateV2;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.VerificationRule;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;

/**
 * 表格通用逻辑
 */
public final class DataTableBusiness {

    private DataTableBusiness() {
        // 工具类，禁止实例化
    }

    // region 生成奖券详细记录表DataTable

    /**
     * 生成奖券详细记录表DataTable
     *
     * @param isGroup                是否为集团层
     * @param haveSensitiveDataExport 是否拥有敏感数据导出权限
     * @param cmsUser                后台用户
     * @param infoList               券信息集合
     * @param putInList              券附属信息集合
     * @param ruleList               投放渠道集合
     * @param useChannelList         使用渠道集合
     * @param vrList                 券对应核销版本集合
     * @return 数据表格列表
     */
    public static List<Map<String, Object>> couponToDataTable(boolean isGroup, boolean haveSensitiveDataExport,
                                                              CMSUserDTO cmsUser, List<CardVoucherInfo> infoList,
                                                              List<CouponAffiliate> ruleList, List<PutInChannel> putInList,
                                                              List<UseChannel> useChannelList, List<VerificationRule> vrList) {
        // 按创建时间降序排序
        infoList.sort((a, b) -> {
            if (a.getCreateTime() == null || b.getCreateTime() == null) {
                return 0;
            }
            return b.getCreateTime().compareTo(a.getCreateTime());
        });

        List<Map<String, Object>> table = new ArrayList<>();

        // 将券附属规则信息转换为字典（注：因为目前CouponAffiliate没有唯一索引，所以可能会重复）
        Map<Long, List<CouponAffiliate>> affiliateDic = new HashMap<>();
        for (CouponAffiliate affiliate : ruleList) {
            affiliateDic.computeIfAbsent(affiliate.getCouponID(), k -> new ArrayList<>()).add(affiliate);
        }

        // 将券对应核销版本集合转换为字典
        Map<Long, VerificationRule> vrDic = new HashMap<>();
        for (VerificationRule vr : vrList) {
            vrDic.put(vr.getId(), vr);
        }

        for (CardVoucherInfo item : infoList) {
            PutInChannel putInItem = putInList.stream()
                    .filter(x -> x.getId() == item.getPutInChannelID())
                    .findFirst()
                    .orElse(null);
            UseChannel useChannelItem = useChannelList.stream()
                    .filter(x -> x.getChannelEnumValue() == item.getVerificationSource())
                    .findFirst()
                    .orElse(null);

            Map<String, Object> row = new LinkedHashMap<>();
            row.put("券渠道", getPlatformTypeDesc(item.getPlatformType()));
            if (!isGroup) {
                row.put("券属性", getLevelTypeDesc(item.getLevelType()));
            }
            row.put("券类型", getCardVoucherTypeDesc(item.getType()));
            row.put("券名称", item.getName());
            row.put("券码", item.getVCode());
            row.put("券有效期", String.format("%s至%s",
                    formatDateTime(item.getEnableTime()),
                    formatDateTime(item.getOverdueTime())));

            // 券附属模板表操作
            if (affiliateDic.containsKey(item.getId())) {
                CouponAffiliate ruleItem = affiliateDic.get(item.getId()).get(0);

                // 商场券模板编号在纯集团券中不展示
                if (item.getLevelType() == LevelType.Group.getCode()
                        && item.getCreateLevelType() == CreateLevelType.OneSelf.getCode()) {
                    ruleItem.setCouponCenterRuleNo("");
                }

                row.put("集团券模板编号", ruleItem.getGroupRuleNo());

                if (item.getLevelType() == LevelType.Shop.getCode()
                        && item.getCreateLevelType() == CreateLevelType.OneSelf.getCode()) {
                    row.put("商场券模板编号", "");
                    row.put("商户券模板编号", ruleItem.getCouponCenterRuleNo());
                } else {
                    row.put("商场券模板编号", ruleItem.getCouponCenterRuleNo());
                    row.put("商户券模板编号", "");
                }
                row.put("单券成本(元)", ruleItem.getSingleCosts());
                row.put("单张补贴(元)", ruleItem.getSubsidy());

                // 可用时段
                if (!CouponBusiness.isPartTimeUse(ruleItem.getPartTimeList(), ruleItem.getDptList())) {
                    row.put("可用时段", "任意时段可用");
                } else {
                    row.put("可用时段", CouponBusiness.getPartTime(ruleItem.getPartTimeList(), ruleItem.getDptList()));
                }

                // 券适用业务
                row.put("券适用业务", getApplyChannelDesc(ruleItem.getIsAllApplyBusiness(), ruleItem.getApplyChannelList()));
            } else {
                row.put("集团券模板编号", "");
                row.put("商场券模板编号", "");
                row.put("商户券模板编号", "");
                row.put("单券成本(元)", BigDecimal.ZERO);
                row.put("单张补贴(元)", BigDecimal.ZERO);
                row.put("可用时段", "");
                row.put("券适用业务", "");
            }

            row.put("手机号", PrivacyDataBusiness.replaceMobile(cmsUser, item.getMobile(), haveSensitiveDataExport, DataPermissionType.EXPORT));
            row.put("会员卡号", item.getCardNo());
            row.put("UID", item.getUserID());

            // 获取适用商场
            List<com.jd.mallcoo.cardvoucher.entity.rule.JoinMall> joinMallList = null;
            if (vrDic.containsKey(item.getVerifiRuleVersionID())) {
                joinMallList = vrDic.get(item.getVerifiRuleVersionID()).getJoinMallList();
            }

            row.put("适用商场", CouponBusiness.getJoinMallDesc(item.getMallName(), joinMallList));
            row.put("核销方", getVerificationTypeDesc(item.getVerification()));
            row.put("券状态", getStateDesc(item.getState()));

            row.put("券投放主体类型", getPutInLevelTypeDesc(item.getPutInLevelType()));
            if (isGroup) {
                row.put("发券商场", item.getMallName());
            }
            row.put("发券业务", putInItem != null ? putInItem.getName() : "");
            row.put("发券业务名称", item.getThirdPartyName());
            row.put("发券时间", formatDateTime(item.getCreateTime()));

            row.put("使用状态", getUseCouponStateDesc(item.getUseState()));
            row.put("核销业务", useChannelItem != null ? useChannelItem.getName() : "");
            row.put("核销订单金额(元)", item.getOrderAmount() != null ? item.getOrderAmount() : 0);
            row.put("核销订单号", item.getOrderNo());
            row.put("核销时间", item.getOperatorTime() != null && item.getOperatorTime().isAfter(TimeUtil.getLocalDateTimeMin())
                    ? formatDateTime(item.getOperatorTime()) : "");
            row.put("核销商场", item.getOperatorMallName());
            row.put("核销对象", item.getVerification() == VerificationType.ShopVerification.getCode()
                    ? item.getOperatorShopName() : item.getOperatorMallName());
            row.put("核销人账号", item.getOperatorName());

            row.put("一级渠道ID", item.getThirdPartyID());
            row.put("二级渠道ID", item.getThirdPartyItemID());
            row.put("三级渠道ID", item.getBussinessID());
            row.put("四级渠道ID", item.getTraceID());

            table.add(row);
        }

        return table;
    }

    /**
     * 猫管家 导出
     *
     * @param infoList 券信息集合
     * @return 数据表格列表
     */
    public static List<Map<String, Object>> couponToDataTableForMc(List<CardVoucherInfo> infoList) {
        List<Map<String, Object>> table = new ArrayList<>();

        for (CardVoucherInfo item : infoList) {
            Map<String, Object> row = new LinkedHashMap<>();
            row.put("券渠道", getPlatformTypeDesc(item.getPlatformType()));
            row.put("券类型", getCardVoucherTypeDesc(item.getType()));
            row.put("券名称", item.getName());
            row.put("券码", item.getVCode());
            row.put("发券业务名称", item.getThirdPartyName());
            row.put("发券时间", formatDateTime(item.getCreateTime()));
            row.put("使用状态", getUseCouponStateDesc(item.getUseState()));
            row.put("核销时间", item.getOperatorTime() != null && !item.getOperatorTime().isAfter(TimeUtil.getLocalDateTimeMin())
                    ? formatDateTime(item.getOperatorTime()) : "");
            row.put("核销对象", item.getVerification() == VerificationType.ShopVerification.getCode()
                    ? item.getOperatorShopName() : item.getOperatorMallName());
            row.put("核销人账号", item.getOperatorName());
            table.add(row);
        }

        return table;
    }

    /**
     * 生成券明细V2导出DataTable
     * V2 简化：单一券模板编号，无 isGroup/mallID 逻辑，无核销订单金额/订单号/适用商场/核销商场/核销对象
     *
     * @param haveSensitiveDataExport 是否拥有敏感数据导出权限
     * @param cmsUser                后台用户
     * @param infoList               券信息V2集合
     * @param affiliateList          券附属V2集合
     * @param useChannelList         使用渠道集合
     * @return 数据表格列表
     */
    public static List<Map<String, Object>> couponToDataTableV2(boolean haveSensitiveDataExport,
                                                                 CMSUserDTO cmsUser,
                                                                 List<CardVoucherInfoV2> infoList,
                                                                 List<CouponAffiliateV2> affiliateList,
                                                                 List<UseChannel> useChannelList) {
        // 按创建时间降序排序
        infoList.sort((a, b) -> {
            if (a.getCreateTime() == null || b.getCreateTime() == null) {
                return 0;
            }
            return b.getCreateTime().compareTo(a.getCreateTime());
        });

        List<Map<String, Object>> table = new ArrayList<>();

        // 券附属V2 按 couponID 建字典
        Map<Long, CouponAffiliateV2> affiliateDic = new HashMap<>();
        for (CouponAffiliateV2 affiliate : affiliateList) {
            affiliateDic.putIfAbsent(affiliate.getCouponID(), affiliate);
        }

        for (CardVoucherInfoV2 item : infoList) {
            UseChannel useChannelItem = useChannelList.stream()
                    .filter(x -> x.getChannelEnumValue() == item.getVerificationSource())
                    .findFirst()
                    .orElse(null);

            Map<String, Object> row = new LinkedHashMap<>();
            row.put("券渠道", getPlatformTypeDesc(item.getPlatformType()));
            row.put("券类型", getCardVoucherTypeDesc(item.getType()));
            row.put("券名称", item.getName());
            row.put("券码", item.getVCode());
            row.put("券有效期", String.format("%s至%s",
                    formatDateTime(item.getEnableTime()),
                    formatDateTime(item.getOverdueTime())));

            // 券附属V2
            CouponAffiliateV2 affiliate = affiliateDic.get(item.getId());
            if (affiliate != null) {
                row.put("券模板编号", affiliate.getPlatformRuleNo());
                row.put("单券成本(元)", affiliate.getSingleCosts());
                row.put("单张补贴(元)", affiliate.getSubsidy());

                // 可用时段
                if (!CouponBusiness.isPartTimeUse(affiliate.getPartTimeList(), affiliate.getDptList())) {
                    row.put("可用时段", "任意时段可用");
                } else {
                    row.put("可用时段", CouponBusiness.getPartTime(affiliate.getPartTimeList(), affiliate.getDptList()));
                }

                // 券可核销业务（V2 用 useChannelList）
                row.put("券可核销业务", getUseChannelDesc(affiliate.getUseChannelList()));
                // 券可发放业务
                row.put("券可发放业务", getSendChannelDesc(affiliate.isAllSendChannel(), affiliate.getSendChannelList()));
                // 转赠上限
                row.put("转赠上限", affiliate.getDonationCount());
            } else {
                row.put("券模板编号", "");
                row.put("单券成本(元)", BigDecimal.ZERO);
                row.put("单张补贴(元)", BigDecimal.ZERO);
                row.put("可用时段", "");
                row.put("券可核销业务", "");
                row.put("券可发放业务", "");
                row.put("转赠上限", 0);
            }

            row.put("三方名", item.getThirdPartyName());
            row.put("转赠功能状态", item.getIsDonation() ? "是" : "否");
            row.put("手机号", PrivacyDataBusiness.replaceMobile(cmsUser, item.getMobile(), haveSensitiveDataExport, DataPermissionType.EXPORT));
            row.put("会员卡号", item.getCardNo());
            row.put("UID", item.getUserID());
            row.put("券核销方类型", getOrgNodeTypeDesc(item.getUseNodeType()));
            row.put("券核销主体", item.getUseNodeName());
            row.put("核销方", getVerificationTypeDesc(item.getVerificationSource()));
            row.put("券状态", getStateDesc(item.getState()));
            row.put("发券业务", "");
            row.put("发券业务名称", item.getThirdPartyName());
            row.put("发券时间", formatDateTime(item.getCreateTime()));
            row.put("使用状态", getUseCouponStateDesc(item.getUseState()));
            row.put("核销业务", useChannelItem != null ? useChannelItem.getName() : "");
            row.put("核销时间", item.getOperatorTime() != null && item.getOperatorTime().isAfter(TimeUtil.getLocalDateTimeMin())
                    ? formatDateTime(item.getOperatorTime()) : "");
            row.put("核销人账号", item.getOperatorName());

            row.put("一级渠道ID", item.getThirdPartyID());
            row.put("二级渠道ID", item.getThirdPartyItemID());
            row.put("三级渠道ID", item.getBussinessID());
            row.put("四级渠道ID", item.getTraceID());

            row.put("核销业务一级渠道ID", item.getUseChannelID1());
            row.put("核销业务二级渠道ID", item.getUseChannelID2());
            row.put("核销业务三级渠道ID", item.getUseChannelID3());
            row.put("核销业务四级渠道ID", item.getUseChannelID4());

            table.add(row);
        }

        return table;
    }

    /**
     * 第三方券导出 DataTable（列与第三方券列表页表格保持一致，共 9 列）
     * <p>
     * 列顺序：券类型 / 券模板编号 / 券名称 / 券码（验证码） / 使用状态 / 状态 / 三方名 / 三方券模板编号 / 三方券业务参数。
     * 行用 {@link LinkedHashMap} 保持插入顺序，{@link ExcelHelper#exportExcel} 以首行 keySet 作为表头与列顺序。
     *
     * @param infoList      卡券信息 V2 列表
     * @param affiliateList 券附属 V2 列表（提供券模板编号 / 三方券模板编号 / 三方券业务参数）
     */
    public static List<Map<String, Object>> thirdPartyVCodeToDataTable(List<CardVoucherInfoV2> infoList,
                                                                       List<CouponAffiliateV2> affiliateList) {
        List<Map<String, Object>> table = new ArrayList<>();

        if (infoList == null || infoList.isEmpty()) {
            return table;
        }

        // 券附属V2 按 couponID 建字典
        Map<Long, CouponAffiliateV2> affiliateDic = new HashMap<>();
        if (affiliateList != null) {
            for (CouponAffiliateV2 affiliate : affiliateList) {
                affiliateDic.putIfAbsent(affiliate.getCouponID(), affiliate);
            }
        }

        for (CardVoucherInfoV2 item : infoList) {
            CouponAffiliateV2 affiliate = affiliateDic.get(item.getId());

            Map<String, Object> row = new LinkedHashMap<>();
            row.put("券类型", getCardVoucherTypeDesc(item.getType()));
            row.put("券模板编号", affiliate != null ? affiliate.getPlatformRuleNo() : "");
            row.put("券名称", item.getName());
            row.put("券码（验证码）", item.getVCode());
            row.put("使用状态", getUseCouponStateDesc(item.getUseState()));
            row.put("状态", getStateDesc(item.getState()));
            row.put("三方名", item.getThirdPartyName());
            row.put("三方券模板编号", affiliate != null ? affiliate.getTprNo() : "");
            row.put("三方券业务参数", affiliate != null ? affiliate.getTprCustomParam() : "");
            table.add(row);
        }

        return table;
    }

    // endregion

    // region 辅助方法 - 枚举描述转换

    private static String getPlatformTypeDesc(Integer platformType) {
        // PlatformType 枚举转换
        if (platformType == null) return "";
        //  需要根据实际 PlatformType 枚举实现
        return CommonEnum.getEnum(platformType, PlatformType.class).getDesc();
    }

    private static String getLevelTypeDesc(Integer levelType) {
        if (levelType == null) return "";
        for (LevelType type : LevelType.values()) {
            if (type.getCode() == levelType) {
                return type.getDesc();
            }
        }
        return "";
    }

    private static String getCardVoucherTypeDesc(Integer type) {
        if (type == null) return "";
        //  需要根据实际 CardVoucherType 枚举实现
        CardVoucherType voucherType = CommonEnum.getEnum(type, CardVoucherType.class);
        return voucherType.getDesc();
    }

    private static String getVerificationTypeDesc(Integer verification) {
        if (verification == null) return "";
        for (VerificationType type : VerificationType.values()) {
            if (type.getCode() == verification) {
                return type.getDesc();
            }
        }
        return "";
    }

    private static String getStateDesc(Integer state) {
        if (state == null) return "";
        for (State s : State.values()) {
            if (s.getCode() == state) {
                return s.getDesc();
            }
        }
        return "";
    }

    private static String getUseCouponStateDesc(Integer useState) {
        if (useState == null) return "";
        for (UseCouponState state : UseCouponState.values()) {
            if (state.getCode() == useState) {
                return state.getDesc();
            }
        }
        return "";
    }

    private static String getPutInLevelTypeDesc(Integer putInLevelType) {
        if (putInLevelType == null) return "";
        // 需要根据实际 PutInLevelType 枚举实现
        PutInLevelType levelType = CommonEnum.getEnum(putInLevelType, PutInLevelType.class);
        return levelType.getDesc();
    }

    private static String formatDateTime(LocalDateTime dateTime) {
        if (dateTime == null) return "";
        return dateTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
    }

    /**
     * 获取券可发放业务描述
     */
    private static String getSendChannelDesc(boolean isAllSendChannel, List<Integer> sendChannelList) {
        if (isAllSendChannel) {
            return "全部业务";
        }
        return getUseChannelDesc(sendChannelList);
    }

    /**
     * 获取组织节点类型描述
     */
    private static String getOrgNodeTypeDesc(Integer nodeType) {
        if (nodeType == null) return "";
        OrgNodeType type = CommonEnum.getEnum(nodeType, OrgNodeType.class);
        return type != null ? type.getDesc() : "";
    }

    /**
     * 获取券适用业务描述（V2：useChannelList 整数列表）
     */
    private static String getUseChannelDesc(List<Integer> useChannelList) {
        if (useChannelList == null || useChannelList.isEmpty()) {
            return "";
        }
        StringBuilder sb = new StringBuilder();
        for (Integer channelValue : useChannelList) {
            CouponChangeChannelV2 channel = CommonEnum.getEnum(channelValue, CouponChangeChannelV2.class);
            if (channel != null) {
                sb.append(channel.getDesc()).append("、");
            }
        }
        String result = sb.toString();
        return result.endsWith("、") ? result.substring(0, result.length() - 1) : result;
    }

    /**
     * 获取券适用业务描述（处理Integer列表转换为枚举列表）
     */
    private static String getApplyChannelDesc(boolean isAllApplyBusiness, List<Integer> applyChannelList) {
        if (isAllApplyBusiness) {
            return "全部业务";
        }
        if (applyChannelList == null || applyChannelList.isEmpty()) {
            return "";
        }
        StringBuilder applyChannelDescBuilder = new StringBuilder();
        for (Integer channelValue : applyChannelList) {
            CouponChangeChannelV2 channel = CommonEnum.getEnum(channelValue, CouponChangeChannelV2.class);
            if (channel != null) {
                applyChannelDescBuilder.append(channel.getDesc()).append("、");
            }
        }
        String result = applyChannelDescBuilder.toString();
        return result.endsWith("、") ? result.substring(0, result.length() - 1) : result;
    }

    // endregion
}
