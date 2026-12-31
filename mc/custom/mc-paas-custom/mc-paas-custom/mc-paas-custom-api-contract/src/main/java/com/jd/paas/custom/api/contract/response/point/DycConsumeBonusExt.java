package com.jd.paas.custom.api.contract.response.point;

import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/3/13 20:38
 * @Desc TODO
 */
@Data
public class DycConsumeBonusExt {
    /**
     * 是否加密结果
     */
    private boolean isEncrypt;

    /**
     * 秘钥
     */
    private String encryptSecret;
}
