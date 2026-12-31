package com.jd.mallcoo.mp.host.mp.contract.response.pqrcode;

import lombok.Data;

/**
 * 下载场景二维码响应
 * 
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
public class DownloadPQRCodeResponse {

    /**
     * 是否成功
     */
    private Boolean success;

    /**
     * 消息
     */
    private String message;

    /**
     * 下载URL
     */
    private String downloadUrl;

    private Long exportId;
}
