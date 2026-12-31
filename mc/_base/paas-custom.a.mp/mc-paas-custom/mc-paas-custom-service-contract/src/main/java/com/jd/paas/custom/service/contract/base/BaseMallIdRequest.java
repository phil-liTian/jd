package com.jd.paas.custom.service.contract.base;

import io.swagger.annotations.ApiModel;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/8 15:18
 * @Desc 根据mallid查询
 */
@ApiModel("根据mallid查询")
@Data
public class BaseMallIdRequest {
    /**
     * 商城id
     */
    private Long mallId;
}
