package com.jd.mallcoo.custom.contract.response.advertise;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @Description 广告投放项目管理修改记录
 * @Author qianbingshun.1
 * @Date 2026/1/6 11:14
 **/
public class AdvertisePMModifyLogResponse {

    @ApiModelProperty("广告投放项目记录ID")
    private long advertiseProjectManagementId;

    @ApiModelProperty("修改前内容")
    private ModifyDTO before;

    @ApiModelProperty("修改后内容")
    private ModifyDTO after;

    @ApiModelProperty("修改人ID")
    private long creatorId;

    @ApiModelProperty("修改人名称")
    private String creator;

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @ApiModelProperty("修改时间")
    private LocalDateTime createTime;


    /**
     * 修改字段实体
     */
    public static class ModifyDTO {

        @ApiModelProperty("项目分成比例")
        private Integer projectSharingRatio;

        @ApiModelProperty("开屏广告")
        private String openScreenAdvertiseCode;

        @ApiModelProperty("启用状态，0：禁用，1：启用")
        private Integer enableStatus;

        public Integer getProjectSharingRatio() {
            return projectSharingRatio;
        }

        public void setProjectSharingRatio(Integer projectSharingRatio) {
            this.projectSharingRatio = projectSharingRatio;
        }

        public String getOpenScreenAdvertiseCode() {
            return openScreenAdvertiseCode;
        }

        public void setOpenScreenAdvertiseCode(String openScreenAdvertiseCode) {
            this.openScreenAdvertiseCode = openScreenAdvertiseCode;
        }

        public Integer getEnableStatus() {
            return enableStatus;
        }

        public void setEnableStatus(Integer enableStatus) {
            this.enableStatus = enableStatus;
        }
    }

    public long getAdvertiseProjectManagementId() {
        return advertiseProjectManagementId;
    }

    public void setAdvertiseProjectManagementId(long advertiseProjectManagementId) {
        this.advertiseProjectManagementId = advertiseProjectManagementId;
    }

    public ModifyDTO getBefore() {
        return before;
    }

    public void setBefore(ModifyDTO before) {
        this.before = before;
    }

    public ModifyDTO getAfter() {
        return after;
    }

    public void setAfter(ModifyDTO after) {
        this.after = after;
    }

    public long getCreatorId() {
        return creatorId;
    }

    public void setCreatorId(long creatorId) {
        this.creatorId = creatorId;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

}
