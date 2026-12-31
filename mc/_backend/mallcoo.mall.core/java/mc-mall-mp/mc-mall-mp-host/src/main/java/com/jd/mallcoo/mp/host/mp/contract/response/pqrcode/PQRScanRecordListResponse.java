package com.jd.mallcoo.mp.host.mp.contract.response.pqrcode;

import lombok.Data;

/**
 * 扫码记录列表页面响应
 * 
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
public class PQRScanRecordListResponse {

    /**
     * 页面标识
     */
    private String pageType = "scanRecord";
}
