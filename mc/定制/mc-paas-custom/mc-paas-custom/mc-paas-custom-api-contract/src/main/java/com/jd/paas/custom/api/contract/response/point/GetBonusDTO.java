package com.jd.paas.custom.api.contract.response.point;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * @Author penghaiqing3
 * @Date 2025/3/13 20:28
 * @Desc TODO
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetBonusDTO {
    /**
     * 添加的积分
     */
    private double bonus;

    /**
     * 当前的积分
     */
    private double currentBonus;

    /**
     * 回调地址
     */
    private String callBack = "";
}
