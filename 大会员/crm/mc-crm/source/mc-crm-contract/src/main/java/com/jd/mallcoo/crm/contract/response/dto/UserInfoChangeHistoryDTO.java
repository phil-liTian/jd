package com.jd.mallcoo.crm.contract.response.dto;

import com.jd.mallcoo.crm.enums.ModifySourceEnum;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

@ApiModel(value = "用户资料修改记录")
public class UserInfoChangeHistoryDTO {

    public UserInfoChangeHistoryDTO autoFillEnumText(){
        if(modifySource!=null) {
            setModifySourceDesc(ModifySourceEnum.getEnum(this.modifySource).getDesc());
        }

        return this;
    }

    /**
     * 主键
     */
    @ApiModelProperty("主键")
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

    public String getModifySourceDesc() {
        return modifySourceDesc;
    }

    public void setModifySourceDesc(String modifySourceDesc) {
        this.modifySourceDesc = modifySourceDesc;
    }
}
