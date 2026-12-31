package com.jd.mallcoo.open.api.web.model.coupon.model;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 根据券码批量查询券状态接口返回结果
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetBatchUseStateByVCodeModel {

    /**
     * 券码
     */
    private String vCode;

    /**
     * 使用状态（单券状态）
     */
    private Integer useState;
}
