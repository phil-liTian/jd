package com.jd.mallcoo.custom.mp.contract.dto.xtd.employee;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import retrofit2.http.Field;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-04-11
 */
public class EmployeeDto {

    /**
     * id
     */
    @JsonProperty("Id")
    private long id;
    /**
     * 员工工号
     */
    @JsonProperty("WorkNumber")
    private  String workNumber;

    /**
     * 身份证后六位
     */
    @JsonProperty("IDCardLastSixDigits")
    private String  idCardLastSixDigits;

    /**
     * 记录创建者id
     */
    @JsonProperty("CreatorID")
    private long creatorId;

    /**
     * 记录创建者用户名
     */
    @JsonProperty("Creator")
    private String creator;

    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;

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

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getWorkNumber() {
        return workNumber;
    }

    public void setWorkNumber(String workNumber) {
        this.workNumber = workNumber;
    }

    public String getIdCardLastSixDigits() {
        return idCardLastSixDigits;
    }

    public void setIdCardLastSixDigits(String idCardLastSixDigits) {
        this.idCardLastSixDigits = idCardLastSixDigits;
    }
}
