package com.jd.mallcoo.custom.mp.contract.request.zhaoshang;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-04-17
 */
public class AgreementAutoRecordPageRequest extends BasePageRequest {

    /**
     * 配置ID
     */
    private Long configId;
    /**
     * 会员信息关键字
     */
    private String keyWord;
    /**
     * 活动开始时间
     * //搜索活动区间
     */
    @ApiModelProperty(value = "活动开始时间",name ="createTimeStart" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime timeStart;

    /**
     * 活动结束时间
     * //搜索活动区间
     */
    @ApiModelProperty(value = "活动结束时间",name ="createTimeEnd" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime timeEnd;

    public LocalDateTime getTimeStart() {
        return timeStart;
    }

    public void setTimeStart(LocalDateTime timeStart) {
        this.timeStart = timeStart;
    }

    public LocalDateTime getTimeEnd() {
        return timeEnd;
    }

    public void setTimeEnd(LocalDateTime timeEnd) {
        this.timeEnd = timeEnd;
    }

    public Long getConfigId() {
        return configId;
    }

    public void setConfigId(Long configId) {
        this.configId = configId;
    }

    public String getKeyWord() {
        return keyWord;
    }

    public void setKeyWord(String keyWord) {
        this.keyWord = keyWord;
    }
}
