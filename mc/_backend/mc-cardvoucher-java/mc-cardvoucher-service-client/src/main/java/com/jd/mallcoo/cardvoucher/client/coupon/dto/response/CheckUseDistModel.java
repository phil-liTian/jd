package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

import java.math.BigDecimal;
import java.util.List;

/**
 * 检查使用距离模型
 */
@Data
@Accessors(chain = true)
public class CheckUseDistModel {

    /**
     * 券使用距离检查结果集合
     */
    private List<CheckUseDist_Out> CheckUseDistList;

    /**
     * 用户位置距离商场位置的真实距离（单位：千米）
     */
    private BigDecimal RealDist;
}