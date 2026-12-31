package com.jd.paas.custom.api.core.client.medal.dto;

import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/28 16:06
 * @Desc TODO
 */
@Data
public class DelMedalByMobileForOpenRequest {
    private Long mallID;
    private Long medalID;
    private String mobile;
    private long userId;
}
