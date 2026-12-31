package com.jd.mallcoo.custom.mp.contract.request.taikoo;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @Author penghaiqing3
 * @Date 2025/5/9 14:31
 * @Desc TODO
 */
public class SyncShopRequest extends BaseMallIDRequest {
    /**
     * 同步商户
     */
    private long syncMallId;

    public long getSyncMallId() {
        return syncMallId;
    }

    public void setSyncMallId(long syncMallId) {
        this.syncMallId = syncMallId;
    }
}
