package com.jd.paas.custom.mp.contract.base;

import io.swagger.annotations.ApiModel;
import lombok.Data;

/**
 * @author : penghaiqing3
 * @date : 2024/12/4 11:47
 * @desc : 文件描述
 */

@ApiModel
@Data
public class GetByIdAndMallIdRequest extends BaseMallIdRequest {

    /**
     * id
     */
    private Long id = 0L;
}
