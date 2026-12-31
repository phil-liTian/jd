package com.jd.mallcoo.mp.common.client.coupon.dto.request;

import java.util.List;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * OperatingCouponConfigRequest
 * 从 C# DTO 生成的 Java DTO
 */
@Data
@Accessors(chain = true)
public class OperatingCouponConfigRequest {

    /** MallID */
    private Long MallID;

    /** IsVerifyPhone */
    private Boolean IsVerifyPhone;

    /** IsWXAPN */
    private Boolean IsWXAPN;

    /** IsWXCoupon */
    private Boolean IsWXCoupon;

    /** IsAllowCancelRecord */
    private Boolean IsAllowCancelRecord;

    /** AllowRevokeHours */
    private Integer AllowRevokeHours;

    /** AllowRevokeCount */
    private Integer AllowRevokeCount;

    /** TypeList */
    private List<Integer> TypeList;

}