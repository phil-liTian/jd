package com.jd.mallcoo.open.api.web.model.coupon.v2.model;

import com.jd.mallcoo.open.api.web.model.coupon.v2.entity.BatchUseByVCodesOut;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

/**
 * 批量核销接口 出参DTO
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class BatchUseByVCodesModel {

    /**
     * 猫酷核销商户ID
     */
    private Long mcShopID;

    /**
     * CRM商户编号
     */
    private String crmShopID;

    /**
     * 开发者商户编号
     */
    private String devShopID;

    /**
     * POS机ID【第三方核销的时候传入的】
     */
    private String posID;

    /**
     * 流水号【第三方核销的时候传入的】
     */
    private String tradeSerialNo;

    /**
     * 订单编号【第三方核销的时候传入的】
     */
    private String orderNo;

    /**
     * 第三方核销人名称【第三方核销的时候传入的】
     */
    private String thirdOperator;

    /**
     * 券核销明细
     */
    private List<BatchUseByVCodesOut> useInfoList;
}
