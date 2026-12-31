package com.jd.mallcoo.crm.contract.response.dto;

import com.baomidou.mybatisplus.annotation.TableField;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

@ApiModel(value = "用户资料修改记录")
public class UserInfoChangeItemDTO {
    /**
     * 主键
     */
    @ApiModelProperty("id")
    private Long id;

    /**
     * 变更来源 0|未设置 1| 后台 2| 移动端 3| 接口
     */
    @ApiModelProperty(value = "变更来源 0|未设置 1| 后台 2| 移动端 3| 接口")
    private Integer modifySource;

    /**
     * 变更来源 0|未设置 1| 后台 2| 移动端 3| 接口
     */
    @ApiModelProperty(value = "变更来源 0|未设置 1| 后台 2| 移动端 3| 接口")
    private String modifySourceDesc;


    /**
     * 变更历史id
     */
    @ApiModelProperty(value = "变更历史id")
    private Long historyId;

    /**
     * 发生变更的字段名
     */
    @ApiModelProperty(value = "发生变更的字段名")
    private String fieldName;

    /**
     * 发生变更的字段名描述
     */
    @ApiModelProperty(value = "发生变更的字段名描述")
    private String fieldDesc;

    /**
     * 变更后的字段值
     */
    @ApiModelProperty(value = "变更后的字段值")
    private String newValue;

    /**
     * 变更后的字段值描述
     */
    @ApiModelProperty(value = "变更后的字段值描述")
    private String newValueDesc;

    /**
     * 变更前的字段值
     */
    @ApiModelProperty(value = "变更前的字段值")
    private String oldValue;

    /**
     * 变更前的字段值描述
     */
    @ApiModelProperty(value = "变更前的字段值描述")
    private String oldValueDesc;

    /**
     * 创建人ID
     */
    @ApiModelProperty("创建人ID")
    private Long createrId;

    /**
     * 创建人
     */
    @ApiModelProperty("创建人")
    private String creater;

    /**
     * 创建时间
     */
    @ApiModelProperty("创建时间")
    private LocalDateTime createTime;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }


    public Integer getModifySource() {
        return modifySource;
    }

    public void setModifySource(Integer modifySource) {
        this.modifySource = modifySource;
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

    public Long getHistoryId() {
        return historyId;
    }

    public void setHistoryId(Long historyId) {
        this.historyId = historyId;
    }

    public String getFieldName() {
        return fieldName;
    }

    public void setFieldName(String fieldName) {
        this.fieldName = fieldName;
    }

    public String getFieldDesc() {
        return fieldDesc;
    }

    public void setFieldDesc(String fieldDesc) {
        this.fieldDesc = fieldDesc;
    }

    public String getNewValue() {
        return newValue;
    }

    public void setNewValue(String newValue) {
        this.newValue = newValue;
    }

    public String getOldValue() {
        return oldValue;
    }

    public void setOldValue(String oldValue) {
        this.oldValue = oldValue;
    }

    public String getNewValueDesc() {
        return newValueDesc;
    }

    public void setNewValueDesc(String newValueDesc) {
        this.newValueDesc = newValueDesc;
    }

    public String getOldValueDesc() {
        return oldValueDesc;
    }

    public void setOldValueDesc(String oldValueDesc) {
        this.oldValueDesc = oldValueDesc;
    }

    public String getModifySourceDesc() {
        return modifySourceDesc;
    }

    public void setModifySourceDesc(String modifySourceDesc) {
        this.modifySourceDesc = modifySourceDesc;
    }
}
