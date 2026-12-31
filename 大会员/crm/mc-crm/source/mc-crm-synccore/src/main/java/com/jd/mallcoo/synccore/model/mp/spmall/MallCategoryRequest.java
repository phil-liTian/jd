package com.jd.mallcoo.synccore.model.mp.spmall;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.synccore.model.base.BaseMongoDataNoticeRequest;
import com.jd.mallcoo.synccore.model.base.Mp_TelPhone;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 业态表变更通知入参
 *
 * @author wangchongfei
 * @date 2021/7/20 16:07
 */
@Document(collection = "MallCategory")
public class MallCategoryRequest extends BaseMongoDataNoticeRequest {

    /**
     * 商户ID
     */
    private long id;

    /**
     *项目ID
     */
    private Long MallID;

    /**
     *父业态Code (-1是all|全部的值)
     */
    private int ParentID;

    /**
     *编号
     */
    private int Code;

    /**
     *名称
     */
    private String Name;

    /**
     *层级
     */
    private int Level;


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

    public Long getMallID() {
        return MallID;
    }

    public void setMallID(Long mallID) {
        MallID = mallID;
    }

    public int getParentID() {
        return ParentID;
    }

    public void setParentID(int parentID) {
        ParentID = parentID;
    }

    public int getCode() {
        return Code;
    }

    public void setCode(int code) {
        Code = code;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public int getLevel() {
        return Level;
    }

    public void setLevel(int level) {
        Level = level;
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
