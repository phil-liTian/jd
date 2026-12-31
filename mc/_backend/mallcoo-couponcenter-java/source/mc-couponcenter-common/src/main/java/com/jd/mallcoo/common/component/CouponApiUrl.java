package com.jd.mallcoo.common.component;

/**
 * 券接口调用的url配置
 *
 * @author gelian
 * @date 2025/2/27
 */
public class CouponApiUrl {
    // region 接口Url - V1
    /**
     * 发券接口URL | V1
     */
    public static final String SendCoupon_V1_Url = "Coupon/Operating/v1/Send/";

    /**
     * 券核销接口URL | V1
     */
    public static final String UseCoupon_V1_Url = "Coupon/Operating/v1/Use";

    /**
     * 猫管家校验VCodeUrl | V1
     */
    public static final String CheckVCode_V1_Url = "Coupon/Operating/v1/CheckVCode";

    /**
     * 券合并Url | V1
     */
    public static final String Merge_V1_Url = "Coupon/Operating/v1/Merge";

    /**
     * 口令核销Url | V1
     */
    public static final String PasswordUse_V1_Url = "Coupon/Operating/v1/PasswordUse";

    /**
     * 券 冻结/解冻Url | V1
     */
    public static final String FreezeAndThaw_V1_Url = "Coupon/Operating/v1/FreezeAndThaw";

    /**
     * 领取指定券Url | V1
     */
    public static final String ReceiveByVCode_V1_Url = "Coupon/Operating/v1/Receive/ByVCode";

    /**
     * 券撤销核销前检查Url | V1
     */
    public static final String CancelVerifiCheck_V1_Url = "Coupon/Operating/v1/CancelVerifiCheck";

    /**
     * 券撤销核销Url | V1
     */
    public static final String CancelVerifi_V1_Url = "Coupon/Operating/v1/CancelVerifi";

    /**
     * 券作废前检查Url | V1
     */
    public static final String CheckCancelByBusinessID_V1_Url = "Coupon/Operating/v1/CheckCancelByBusinessID";

    /**
     * 券作废前检查Url（支持多BusinessID） | V1
     */
    public static final String CheckCancelByBusinessIDs_V1_Url = "Coupon/Operating/v1/CheckCancel/ByBusinessIDs";

    /**
     * 券作废Url（根据三级渠道ID作废） | V1
     */
    public static final String CancelByBusinessID_V1_Url = "Coupon/Operating/v1/CancelByBusinessID";

    /**
     * 券作废Url（根据券码批量作废） | V1
     */
    public static final String CancelByVCodes_V1_Url = "Coupon/Operating/v1/Cancel/ByVCodes";

    /**
     * 批量投放Url | V1
     */
    public static final String PutInCouponBatch_V1_Url = "Coupon/Operating/v1/PutInCouponBatch/";

    /**
     * 批量投放回滚Url | V1
     */
    public static final String PutInCouponBatchRollBack_V1_Url = "Coupon/Operating/v1/PutInCouponBatch/RollBack/";

    /**
     * 批量导入第三方券码Url | V1
     */
    public static final String ThirdVCodeBatchAdd_V1_Url = "Coupon/Operating/v1/ThirdVCode/BatchAdd";

    /**
     * 获取券模板数据
     */
    public static final String GetRules_V1_Url = "Coupon/Query/v1/GetRules/";

    /**
     * 根据券模板ID集合，获取其对应的券模板信息集合
     */
    public static final String GetRuleListByIDs_V1_Url = "Coupon/Query/v1/GetRuleList/ByIDs";

    /**
     * 根据第三方券码，批量获取其对应的券ID信息
     */
    public static final String GetTPVCodeInfoList_V1_Url = "Coupon/Query/v1/GetTPVCodeInfoList/ByVCodes";

    /**
     * 根据券码或券ID，获取该券的详细信息（包括券本身和其对应券模板拼接起来的信息）
     */
    public static final String GetCouponDetail_V1_Url = "Coupon/Query/v1/GetCouponDetail/ByIDOrVCode";

    /**
     * 券生成转赠接口
     */
    public static final String CreateDonation_V1_Url = "Coupon/Operating/v1/Donation/Create";

    /**
     * 领取券转赠接口
     */
    public static final String ReceiveDonation_V1_Url = "Coupon/Operating/v1/Donation/Receive";

    /**
     * 获取指定转赠信息接口
     */
    public static final String GetDonationInfoByNo_V1_Url = "Coupon/Query/v1/Donation/GetInfo/ByNo";

    /**
     * 获取指定集团券模板下分配到商场的券模板基础信息
     */
    public static final String GetDistributionForGroupRule_V1_Url = "Coupon/Query/v1/Rule/GetDistributionForGroupRule";
    // endregion

    // region 接口Url - V2
    /**
     * 券 冻结/解冻Url | V2
     */
    public static final String FreezeAndThaw_V2_Url = "Coupon/Operating/v2/FreezeAndThaw";
    // endregion
}
