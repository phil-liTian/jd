package com.jd.mallcoo.open.api.web.model.coupon.model;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

/**
 * 通过猫酷会员卡号查询可以使用的券接口[返回结果]
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetCanUseByMallCardNoModel {

    /**
     * 券详情集合
     */
    private List<?> couponInfoList;

    /**
     * 当前查询条件下的数据总数量
     */
    private Long count;
}
