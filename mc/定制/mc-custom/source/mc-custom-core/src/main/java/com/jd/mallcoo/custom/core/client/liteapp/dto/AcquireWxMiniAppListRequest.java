package com.jd.mallcoo.custom.core.client.liteapp.dto;

/**
 * @author liuxiaoqing45
 * @date 2022-01-10
 */
public class AcquireWxMiniAppListRequest
{
    /**
     * 商场Id
     */
    private long mallId;

    /**
     * 是否发布
     */
    private Boolean isPublish;

    public AcquireWxMiniAppListRequest(long mallId, Boolean isPublish) {
        this.mallId = mallId;
        this.isPublish = isPublish;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public Boolean getPublish() {
        return isPublish;
    }

    public void setPublish(Boolean publish) {
        isPublish = publish;
    }
}
