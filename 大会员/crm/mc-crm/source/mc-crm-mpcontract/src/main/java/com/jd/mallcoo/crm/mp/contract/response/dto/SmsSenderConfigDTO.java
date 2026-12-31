package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 短信配置
 *
 * @author YUANCHENGMAN
 * @date 2020-09-01
 */
@ApiModel(value = "短信配置")
public class SmsSenderConfigDTO extends DTOBase {
    /**
     * 集团id
     */
    @ApiModelProperty(value = "集团id")
    private Long groupId;
    /**
     * 项目id
     */
    @ApiModelProperty(value = "项目id")
    private Long projectId;
    /**
     * 短信通道
     */
    @ApiModelProperty(value = "短信通道")
    private String smsChannel;
    /**
     * 短信发送类的类名
     */
    @ApiModelProperty(value = "短信发送类的类名")
    private String senderClass;
    /**
     * 组织名称
     */
    @ApiModelProperty(value = "组织名称")
    private SmsSenderConfigtItemDTO configItems;

    /**
     * 层级
     */
    @ApiModelProperty(value = "层级，1-系统层，2-集团层，3-项目层")
    private Integer level;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getSmsChannel() {
        return smsChannel;
    }

    public void setSmsChannel(String smsChannel) {
        this.smsChannel = smsChannel;
    }

    public String getSenderClass() {
        return senderClass;
    }

    public void setSenderClass(String senderClass) {
        this.senderClass = senderClass;
    }

    public SmsSenderConfigtItemDTO getConfigItems() {
        return configItems;
    }

    public void setConfigItems(SmsSenderConfigtItemDTO configItems) {
        this.configItems = configItems;
    }

    public Integer getLevel() {
        if(this.getProjectId() != null && this.getProjectId() > 0){
            return 3;
        }
        if(this.getGroupId() != null && this.getGroupId() > 0){
            return 2;
        }
        return 1;
    }
}
