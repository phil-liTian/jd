package com.jd.mallcoo.datarepair.domain;

/**
 * @author yuanchengman
 * @date 2022-12-15
 */
public class LogicSimple {
    private Long id;

    private Long logicId;

    private Integer bizStatus;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getLogicId() {
        return logicId;
    }

    public void setLogicId(Long logicId) {
        this.logicId = logicId;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }
}
