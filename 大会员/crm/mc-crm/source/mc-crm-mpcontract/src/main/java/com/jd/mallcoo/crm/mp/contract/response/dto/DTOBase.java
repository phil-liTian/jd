package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-08-25
 */
@ApiModel(value = "基础信息")
public class DTOBase {

    /**
     * 主键
     */
    @ApiModelProperty(value = "主键")
    private Long id;
    /**
     * 创建者id
     */
    @ApiModelProperty(value = "创建者id")
    private Long createrId;
    /**
     * 创建者用户名
     */
    @ApiModelProperty(value = "创建者用户名")
    private String creater;
    /**
     * 创建时间
     */
    //@JsonFormat(pattern="yyyy-MM-dd HH:mm:ss",timezone="GMT+8")
    @ApiModelProperty(value = "创建时间")
    private LocalDateTime createTime;
    /**
     * 更新者id
     */
    @ApiModelProperty(value = "更新者id")
    private Long updaterId;
    /**
     * 更新者用户名
     */
    @ApiModelProperty(value = "更新者用户名")
    private String updater;
    /**
     * 更新时间
     */
    @ApiModelProperty(value = "更新时间")
    private LocalDateTime updateTime;
    /**
     * 逻辑状态，0：未设置，1：正常，2：冻结，3：删除。
     */
    @ApiModelProperty(value = "逻辑状态，0：未设置，1：正常，2：冻结，3：删除")
    private Integer bizStatus;
    /**
     * 是否删除，0：否，1：是。
     */
    @ApiModelProperty(value = "是否删除，取值：0,1")
    private Integer isDelete;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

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

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public Integer getIsDelete() {
        return isDelete;
    }

    public void setIsDelete(Integer isDelete) {
        this.isDelete = isDelete;
    }
}
