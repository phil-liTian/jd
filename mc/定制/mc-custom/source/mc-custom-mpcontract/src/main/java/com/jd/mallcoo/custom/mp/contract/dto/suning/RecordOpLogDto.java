package com.jd.mallcoo.custom.mp.contract.dto.suning;

import java.time.LocalDateTime;

/**
 * @author : penghaiqing3
 * @date : 2024/6/12 17:23
 * @desc : 文件描述
 */
public class RecordOpLogDto {

    public RecordOpLogDto(){}

    public RecordOpLogDto(String msg,LocalDateTime time){
        this.opMsg = msg;
        this.opTime = time;
    }

    /**
     * 操作时间
     */
    private LocalDateTime opTime;

    /**
     * 操作信息
     */
    private String opMsg;

    public LocalDateTime getOpTime() {
        return opTime;
    }

    public void setOpTime(LocalDateTime opTime) {
        this.opTime = opTime;
    }

    public String getOpMsg() {
        return opMsg;
    }

    public void setOpMsg(String opMsg) {
        this.opMsg = opMsg;
    }
}
