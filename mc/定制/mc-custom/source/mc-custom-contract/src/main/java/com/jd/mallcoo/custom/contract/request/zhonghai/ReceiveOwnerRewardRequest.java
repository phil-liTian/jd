package com.jd.mallcoo.custom.contract.request.zhonghai;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-04-30
 */
public class ReceiveOwnerRewardRequest extends BaseMallIDRequest {
    /**
     * 房间号
     */
    @JsonProperty("RoomId")
    private String roomId;

    public String getRoomId() {
        return roomId;
    }

    public void setRoomId(String roomId) {
        this.roomId = roomId;
    }
}
