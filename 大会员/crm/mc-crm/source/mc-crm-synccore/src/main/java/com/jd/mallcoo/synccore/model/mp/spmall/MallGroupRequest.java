package com.jd.mallcoo.synccore.model.mp.spmall;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.synccore.model.base.BaseMongoDataNoticeRequest;
import com.jd.mallcoo.synccore.model.base.Mp_TelPhone;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 集团表变更通知入参
 *
 * @author wangchongfei
 * @date 2021/7/20 16:07
 */
@Document(collection = "MallGroup")
public class MallGroupRequest extends BaseMongoDataNoticeRequest {

    /**
     * 商户ID
     */
    private long id;

    /**
     *名称
     */
    private String Name;

    /**
     *描述
     */
    private String Desc;

    /**
     * 项目类型 1|单项目  2|集团项目
     */
    private Integer ProjectType;

    /**
     * 集团CRM类型
     */
    private Integer CRMType;

    /**
     * 集团会员积分模式
     */
    private Integer GroupBonusType;


    /**
     * 商户状态
     */
    private Integer Status;

    /**
     * 修改人
     */
    private String Updator;

    /**
     * 修改人ID
     */
    private Long UpdatorID;

    /**
     * 修改时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss.SSS")
    private LocalDateTime UpdateTime;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getDesc() {
        return Desc;
    }

    public void setDesc(String desc) {
        Desc = desc;
    }

    public Integer getProjectType() {
        return ProjectType;
    }

    public void setProjectType(Integer projectType) {
        ProjectType = projectType;
    }

    public Integer getStatus() {
        return Status;
    }

    public void setStatus(Integer status) {
        Status = status;
    }

    public Integer getCRMType() {
        return CRMType;
    }

    public void setCRMType(Integer CRMType) {
        this.CRMType = CRMType;
    }

    public String getUpdator() {
        return Updator;
    }

    public void setUpdator(String updator) {
        Updator = updator;
    }

    public Long getUpdatorID() {
        return UpdatorID;
    }

    public void setUpdatorID(Long updatorID) {
        UpdatorID = updatorID;
    }

    public LocalDateTime getUpdateTime() {
        return UpdateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        UpdateTime = updateTime;
    }

    public Integer getGroupBonusType() {
        return GroupBonusType;
    }

    public void setGroupBonusType(Integer groupBonusType) {
        GroupBonusType = groupBonusType;
    }
}
