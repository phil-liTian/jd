package com.jd.mallcoo.mp.common.client.coupon.dto.response;

import java.util.List;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * CouponConfigModel
 * 从 C# DTO 生成的 Java DTO
 * 注意：字段名使用大驼峰，与 .NET 原版和前端模板保持一致。
 * 必须加 @JsonProperty 注解，否则 Jackson 默认输出小驼峰，
 * 导致前端读取 couponConfig.TypeList / couponConfig.IsAllowCancelRecord 等字段时拿不到值。
 */
@Data
@Accessors(chain = true)
public class CouponConfigModel {

    /** MallID */
    @JsonProperty("MallID")
    private Long MallID;

    /** IsWXCoupon */
    @JsonProperty("IsWXCoupon")
    private Boolean IsWXCoupon;

    /** IsWXAPN */
    @JsonProperty("IsWXAPN")
    private Boolean IsWXAPN;

    /** IsVerifyPhone */
    @JsonProperty("IsVerifyPhone")
    private Boolean IsVerifyPhone;

    /** IsPwdForVerify */
    @JsonProperty("IsPwdForVerify")
    private Boolean IsPwdForVerify;

    /** Password */
    @JsonProperty("Password")
    private String Password;

    /** IsAllowCancelRecord */
    @JsonProperty("IsAllowCancelRecord")
    private Boolean IsAllowCancelRecord;

    /** AllowRevokeHours */
    @JsonProperty("AllowRevokeHours")
    private Integer AllowRevokeHours;

    /** AllowRevokeCount */
    @JsonProperty("AllowRevokeCount")
    private Integer AllowRevokeCount;

    /** TypeList */
    @JsonProperty("TypeList")
    private List<Integer> TypeList;

    /** CouponSysType */
    @JsonProperty("CouponSysType")
    private Integer CouponSysType;

}
