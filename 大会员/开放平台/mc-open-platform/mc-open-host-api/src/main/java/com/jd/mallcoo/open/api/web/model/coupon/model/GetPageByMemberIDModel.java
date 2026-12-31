package com.jd.mallcoo.open.api.web.model.coupon.model;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

/**
 * 通过crm会员ID查询用户所有券列表
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetPageByMemberIDModel {
    private Long count;
    private List<CouponInfo> couponInfoList;
}
