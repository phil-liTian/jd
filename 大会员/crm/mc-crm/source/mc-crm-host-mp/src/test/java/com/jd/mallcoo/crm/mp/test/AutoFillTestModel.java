package com.jd.mallcoo.crm.mp.test;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-13
 */
public class AutoFillTestModel implements Serializable {
    private Long createrId;
    private String creater;
    private LocalDateTime createTime;
    private Long updaterId;
    private String updater;
    private LocalDateTime updateTime;

    public Long getCreaterId() {
        return createrId;
    }

    public void setCreaterId(Long createrId) {
        this.createrId = createrId;
    }

    public String getCreater() {
        return creater;
    }

    public void setCreater(String creater) {
        this.creater = creater;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Long getUpdaterId() {
        return updaterId;
    }

    public void setUpdaterId(Long updaterId) {
        this.updaterId = updaterId;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}
