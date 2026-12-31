package com.jd.paas.custom.service.core.client.yueyun.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * @Author penghaiqing3
 * @Date 2025/4/2 10:35
 * @Desc TODO
 */
@Data
@AllArgsConstructor
@NoArgsConstructor
public class CheckrefundDto {
    /**
     * 当前消费是否风控审核中
     */
    @JsonProperty("unAudit")
    private Boolean unAudit;
}
