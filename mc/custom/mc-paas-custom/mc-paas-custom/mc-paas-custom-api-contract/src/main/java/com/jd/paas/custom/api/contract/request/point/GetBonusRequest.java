package com.jd.paas.custom.api.contract.request.point;

import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/3/13 20:25
 * @Desc 消费积分
 */
@Data
public class GetBonusRequest extends BaseMallIdRequest {
    /**
     * 积分特征码
     */
    private String FN;

    /**
     * 定制类型
     */
    private String customType = "";

    /**
     * 扩展字段
     */
    private String other;
}
