package com.jd.mallcoo.custom.pojo.mongo.custom.advertise;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @Description 广告投放项目管理修改记录表
 * @Author qianbingshun.1
 * @Date 2026/1/4 14:53
 **/
@Document(value = "AdvertiseProjectManagementLog")
public class AdvertiseProjectManagementLog extends BaseEntity {

    /**
     * AdvertiseProjectManagement表主键
     */
    @Field("AdvertiseProjectManagementId")
    private long advertiseProjectManagementId;

    /**
     * 修改前
     */
    @Field("Before")
    private ModifyDTO before;

    /**
     * 修改后
     */
    @Field("After")
    private ModifyDTO after;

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


    /**
     * 修改字段实体
     */
    public static class ModifyDTO {

        @Field("ProjectSharingRatio")
        private Integer projectSharingRatio;

        @Field("OpenScreenAdvertiseCode")
        private String openScreenAdvertiseCode;

        /**
         * 启用状态，0：禁用，1：启用
         */
        @Field("EnableStatus")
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


}
