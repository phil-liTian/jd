package com.jd.mallcoo.open.contract.mpapi;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;

/**
 * @author zhangzhiheng19
 */
public class GetApiNotifyListPageRequest extends BasePageRequest {

    /**
     * 首次上线时间
     */
    @JsonFormat(shape = JsonFormat.Shape.STRING, pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime firstOnlineDateTimeStart;

    /**
     * 首次上线时间
     */
    @JsonFormat(shape = JsonFormat.Shape.STRING, pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime firstOnlineDateTimeEnd;

    /**
     * 通知名称
     */
    private String name;

    /**
     * 业务类型
     */
    private Integer bizId;

    /**
     * 使用属性
     */
    private Integer useType;

    /**
     * 状态
     */
    private Integer status;

    /**
     * 操作人
     */
    private String updator;

    public LocalDateTime getFirstOnlineDateTimeStart() {
        return this.firstOnlineDateTimeStart;
    }

    public void setFirstOnlineDateTimeStart(LocalDateTime firstOnlineDateTimeStart) {
        this.firstOnlineDateTimeStart = firstOnlineDateTimeStart;
    }

    public LocalDateTime getFirstOnlineDateTimeEnd() {
        return this.firstOnlineDateTimeEnd;
    }

    public void setFirstOnlineDateTimeEnd(LocalDateTime firstOnlineDateTimeEnd) {
        this.firstOnlineDateTimeEnd = firstOnlineDateTimeEnd;
    }

    public String getName() {
        return this.name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getBizId() {
        return this.bizId;
    }

    public void setBizId(Integer bizId) {
        this.bizId = bizId;
    }

    public Integer getUseType() {
        return this.useType;
    }

    public void setUseType(Integer useType) {
        this.useType = useType;
    }

    public Integer getStatus() {
        return this.status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getUpdator() {
        return this.updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }
}
