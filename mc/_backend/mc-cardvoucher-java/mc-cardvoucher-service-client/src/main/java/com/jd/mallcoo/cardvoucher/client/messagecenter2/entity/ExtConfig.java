package com.jd.mallcoo.cardvoucher.client.messagecenter2.entity;

import java.time.LocalDateTime;

/**
 * @author gelian
 * @date 2023/7/5
 */
public class ExtConfig {
    private LocalDateTime sendTime;

    public LocalDateTime getSendTime() {
        return this.sendTime;
    }

    public void setSendTime(LocalDateTime sendTime) {
        this.sendTime = sendTime;
    }
}
