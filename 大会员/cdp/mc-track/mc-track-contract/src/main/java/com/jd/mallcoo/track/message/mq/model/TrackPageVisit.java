package com.jd.mallcoo.track.message.mq.model;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.Date;

/**
 * 页面访问埋点模型类，记录页面访问的详细信息。
 * <p>包含访问时间、离开时间、页面地址等信息。</p>
 */
@Data
public class TrackPageVisit {

    /**
     * 登录用户 ID
     */
    @JsonProperty("UserID")
    public String userID;

    /**
     * 页面地址
     */
    @JsonProperty("Url")
    public String url;

    /**
     * 页面访问开始时间
     */
    @JsonProperty("VisitTime")
    public String visitTime;

    /**
     * 页面访问离开时间
     */
    @JsonProperty("LeaveTime")
    public String leaveTime;

    /**
     * MP 商城 ID
     */
    @JsonProperty("MallID")
    public String mallID;

    /**
     * BI 项目 ID
     */
    @JsonProperty("ProjectID")
    public String projectID;

    /**
     * 项目类型：0-无效值，1-MP 商场，2-BI 项目
     */
    @JsonProperty("ProjectType")
    public int projectType;

    /**
     * 页面埋点标识
     */
    @JsonProperty("Mark")
    public String mark;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private Date createTime;
}
