package com.jd.mallcoo.synccore.model.mp.usercenter;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.synccore.model.base.BaseMongoDataNoticeRequest;
import com.jd.mallcoo.synccore.model.base.Mp_TelPhone;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 用户业务池表变更通知入参
 *
 * @author wangchongfei
 * @date 2021/7/20 16:07
 */
@Document(collection = "UserBusinessPool")
public class UserBusinessPoolRequest extends BaseMongoDataNoticeRequest {

    /**
     * 商户ID
     */
    private long id;

    /**
     *集团ID
     */
    private Long GroupID;

    /**
     *业务池类型;0:未配置|1:会员池|2:积分池|3:会员积分池
     */
    private int BusinessType;

    /**
     *名称
     */
    private String Name;

    /**
     * 商户ID
     */
    public List<Long> IDList;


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

    public Long getGroupID() {
        return GroupID;
    }

    public void setGroupID(Long groupID) {
        GroupID = groupID;
    }

    public int getBusinessType() {
        return BusinessType;
    }

    public void setBusinessType(int businessType) {
        BusinessType = businessType;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public List<Long> getIDList() {
        return IDList;
    }

    public void setIDList(List<Long> IDList) {
        this.IDList = IDList;
    }

    public Integer getStatus() {
        return Status;
    }

    public void setStatus(Integer status) {
        Status = status;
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
}
