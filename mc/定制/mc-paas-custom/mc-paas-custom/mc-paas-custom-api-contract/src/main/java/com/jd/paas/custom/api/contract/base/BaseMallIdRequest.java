package com.jd.paas.custom.api.contract.base;


import io.swagger.annotations.ApiModelProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * @Author penghaiqing3
 * @Date 2025/2/13 13:45
 * @Desc TODO
 */
@Data
@AllArgsConstructor
@NoArgsConstructor
public class BaseMallIdRequest {
    /**
     * 项目ID
     */
    @ApiModelProperty(value = "项目ID")
    private long mallId;
}
