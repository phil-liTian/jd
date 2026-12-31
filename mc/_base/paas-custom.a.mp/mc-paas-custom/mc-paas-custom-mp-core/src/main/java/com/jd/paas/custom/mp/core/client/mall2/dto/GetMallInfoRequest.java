package com.jd.paas.custom.mp.core.client.mall2.dto;


/**
 * 获取项目信息请求参数
 *
 * @author xingyuyang
 * @date 20210524
 */
public class GetMallInfoRequest {

    /**
     * 项目Id
     */
    private long mallId;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }
}
