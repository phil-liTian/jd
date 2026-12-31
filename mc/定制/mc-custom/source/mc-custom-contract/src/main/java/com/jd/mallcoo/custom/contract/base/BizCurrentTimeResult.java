package com.jd.mallcoo.custom.contract.base;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.rpc.rest.entity.BizResult;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2023-10-25
 */
public class BizCurrentTimeResult<T> extends BizResult<T> {
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime currentTime;

    public LocalDateTime getCurrentTime() {
        if(currentTime==null){
            return  LocalDateTime.now();
        }
        return currentTime;
    }

    public void setCurrentTime(LocalDateTime currentTime) {
        this.currentTime = currentTime;
    }
    public BizCurrentTimeResult() {
        super();
    }

    public BizCurrentTimeResult(T data) {
        super(data);
    }

    public BizCurrentTimeResult(int bizCode, String msg) {
        super(bizCode,msg);
    }

    public BizCurrentTimeResult(int bizCode, String msg, T data) {
        super(bizCode,msg,data);
    }
}
