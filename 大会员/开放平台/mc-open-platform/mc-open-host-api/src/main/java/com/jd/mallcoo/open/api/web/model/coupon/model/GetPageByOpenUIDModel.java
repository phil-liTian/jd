package com.jd.mallcoo.open.api.web.model.coupon.model;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

/**
 * 通过OpenUserID查询用户所有券列表
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetPageByOpenUIDModel {
    private Long count;
    private List<CouponInfo> couponInfoList;
}
