package com.jd.mallcoo.custom.mp.contract.response.taikoo.vic;

import io.swagger.annotations.ApiModelProperty;

/**
 * @Author penghaiqing3
 * @Date 2025/10/24 14:49
 * @Desc TODO
 */
public class UnReadNotificationCountResponse {

    /**
     * 进场未读数量
     */
    @ApiModelProperty("进场未读数量")
    private long entranceUnReadCount;

    /**
     * 扫码通知未读数量
     */
    @ApiModelProperty("扫码通知未读数量")
    private long scanUnReadCount;


    public long getEntranceUnReadCount() {
        return entranceUnReadCount;
    }

    public void setEntranceUnReadCount(long entranceUnReadCount) {
        this.entranceUnReadCount = entranceUnReadCount;
    }

    public long getScanUnReadCount() {
        return scanUnReadCount;
    }

    public void setScanUnReadCount(long scanUnReadCount) {
        this.scanUnReadCount = scanUnReadCount;
    }
}
