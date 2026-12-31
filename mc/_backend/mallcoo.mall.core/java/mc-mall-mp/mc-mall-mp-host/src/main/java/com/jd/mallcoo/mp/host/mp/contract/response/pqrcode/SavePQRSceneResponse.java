package com.jd.mallcoo.mp.host.mp.contract.response.pqrcode;

import lombok.Data;

/**
 * 保存场景响应
 * 
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
public class SavePQRSceneResponse {

    /**
     * 是否成功
     */
    private Boolean success;

    /**
     * 消息
     */
    private String message;
}
