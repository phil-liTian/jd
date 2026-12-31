package com.jd.mallcoo.mp.common.client.discountcore.dto.request;

import lombok.Data;
import java.util.List;

/**
 * 设置优惠设置信息请求
 * 对应 C#: Mc.Park.DiscountCore.ContractModel.SetDSInfoRequest
 */
@Data
public class SetDSInfoRequest {

    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * 业务类型
     * 1: 停车优惠
     * 2: 积分抵扣
     * 3: 券优惠规则
     */
    private Integer busiType;

    /**
     * 优惠设置项列表
     */
    private List<DMRItem> dmrItemList;
}