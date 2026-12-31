package com.jd.mallcoo.custom.core.client.medal.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2023-07-08
 */
public class UserMedalSimpleDto {

    private long id;
    /**
     * 商场ID
     */
    private  long mallID;
    /**
     * 用户ID
     */
    private  long userID;

    /**
     * 勋章ID
     */
    @ApiModelProperty("勋章ID")
    private  long medalID;

    /**
     * 勋章名称
     */
    @ApiModelProperty("勋章名称")
    private  String medalName;

    /**
     * 1|任务获得 2|补发 3|其他 4|IMS 5|IMS主动，6|IMS自动定时，7|IMS自动实时
     */
    @ApiModelProperty("勋章获取来源1|任务获得 2|补发 3|其他 4|IMS 5|IMS主动，6|IMS自动定时，7|IMS自动实时")
    private  Integer source;

    /**
     * 是否删除
     */
    @ApiModelProperty("勋章是否删除")
    private boolean del;
    /**
     * 获取时间
     */
    @ApiModelProperty("勋章获得时间")
    @JsonFormat(shape = JsonFormat.Shape.STRING, pattern="yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;

    /**
     *过期时间
     */
    @ApiModelProperty("勋章过期时间")
    @JsonFormat(shape = JsonFormat.Shape.STRING, pattern="yyyy-MM-dd HH:mm:ss")
    private LocalDateTime expireDateTime;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public long getMedalID() {
        return medalID;
    }

    public void setMedalID(long medalID) {
        this.medalID = medalID;
    }

    public String getMedalName() {
        return medalName;
    }

    public void setMedalName(String medalName) {
        this.medalName = medalName;
    }

    public Integer getSource() {
        return source;
    }

    public void setSource(Integer source) {
        this.source = source;
    }

    public boolean isDel() {
        return del;
    }

    public void setDel(boolean del) {
        this.del = del;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getExpireDateTime() {
        return expireDateTime;
    }

    public void setExpireDateTime(LocalDateTime expireDateTime) {
        this.expireDateTime = expireDateTime;
    }
}
