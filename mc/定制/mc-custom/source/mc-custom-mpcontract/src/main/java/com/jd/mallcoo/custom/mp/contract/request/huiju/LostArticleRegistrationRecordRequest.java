package com.jd.mallcoo.custom.mp.contract.request.huiju;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.format.annotation.DateTimeFormat;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-04-12
 */
public class LostArticleRegistrationRecordRequest extends BasePageRequest {
    /**
     * 起始操作时间
     */
    @ApiModelProperty(value = "起始操作时间",name ="CreateTimeStart" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty("CreateTimeStart")
    private LocalDateTime createTimeStart;

    /**
     * 截止操作时间
     */
    @ApiModelProperty(value = "截止操作时间",name ="CreateTimeEnd" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty("CreateTimeEnd")
    private LocalDateTime createTimeEnd;

    /**
     * 起始操作时间
     */
    @ApiModelProperty(value = "捡拾日期起始操作时间",name ="TimeStart" )
    @JsonFormat(pattern = "yyyy-MM-dd")
    @DateTimeFormat(pattern = "yyyy-MM-dd")
    @JsonProperty("TimeStart")
    private LocalDate timeStart;

    /**
     * 截止操作时间
     */
    @ApiModelProperty(value = "捡拾日期截止操作时间",name ="TimeEnd" )
    @JsonFormat(pattern = "yyyy-MM-dd")
    @DateTimeFormat(pattern = "yyyy-MM-dd")
    @JsonProperty("TimeEnd")
    private LocalDate timeEnd;
    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号",name="Mobile")
    @JsonProperty("Mobile")
    private String mobile;
    /**
     * 用户名
     */
    @ApiModelProperty(value = "用户名",name="UserName")
    @JsonProperty("UserName")
    private String  userName;
    /**
     * 物品种类
     */
    @ApiModelProperty(value = "物品种类",name="CategoryId")
    @JsonProperty("CategoryId")
    private String categoryId;
    /**
     * 捡拾时间
     * 失物时间
     */
    @ApiModelProperty(value = "时间",name="Time")
    @JsonProperty("Time")
    @JsonFormat(pattern = "yyyy-MM-dd")
    @DateTimeFormat(pattern = "yyyy-MM-dd")
    private LocalDate time;
    /**
     * 1：客服台失物招领
     * 2：失物登记
     *项目类型
     */
    @ApiModelProperty(value = "项目类型(1：客服台失物招领,2：失物登记)",name="ProjectType")
    @JsonProperty("ProjectType")
    private  int projectType;

    //region 招领信息
    /**
     * 招领状态
     * -2：已销毁
     * -1：已移交
     * 0：无意义
     * 1：未领取
     * 2:已领取
     */
    @ApiModelProperty(value = "招领状态( -2：已销毁,-1：已移交, 0：无意义,1：未领取, 2:已领取)",name="RecruitmentStatus")
    @JsonProperty("RecruitmentStatus")
    private  Integer recruitmentStatus;
    //endregion

    //region 失物信息
    /**
     * 失物状态
     * -1:未找到
     * 0：无意义
     * 1:已找到
     */
    @ApiModelProperty(value = "失物状态( -1:未找到,0：无意义,  1:已找到)",name="LostArticleStatus")
    @JsonProperty("LostArticleStatus")
    private  Integer lostArticleStatus;
    //endregion
    /**
     * 下单状态
     * -2：管理员取消
     * -1：已取消
     * 0：无意义
     * 1:正常
     * 2：已关闭
     */
    @ApiModelProperty(value = "下单状态( -2：管理员取消, -1：已取消,0：无意义,1:正常,2：已关闭)",name="OrderStatus")
    @JsonProperty("OrderStatus")
    private  Integer orderStatus;

    /**
     * 导出字段
     */
    @ApiModelProperty(value = "导出字段",name="ExportField")
    @JsonProperty("ExportField")
    private List<String> exportField;

    public List<String> getExportField() {
        return exportField;
    }

    public void setExportField(List<String> exportField) {
        this.exportField = exportField;
    }

    public Integer getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(Integer orderStatus) {
        this.orderStatus = orderStatus;
    }

    public LocalDateTime getCreateTimeStart() {
        return createTimeStart;
    }

    public void setCreateTimeStart(LocalDateTime createTimeStart) {
        this.createTimeStart = createTimeStart;
    }

    public LocalDateTime getCreateTimeEnd() {
        return createTimeEnd;
    }

    public void setCreateTimeEnd(LocalDateTime createTimeEnd) {
        this.createTimeEnd = createTimeEnd;
    }

    public LocalDate getTimeStart() {
        return timeStart;
    }

    public void setTimeStart(LocalDate timeStart) {
        this.timeStart = timeStart;
    }

    public LocalDate getTimeEnd() {
        return timeEnd;
    }

    public void setTimeEnd(LocalDate timeEnd) {
        this.timeEnd = timeEnd;
    }

    public LocalDate getTime() {
        return time;
    }

    public void setTime(LocalDate time) {
        this.time = time;
    }

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public int getProjectType() {
        return projectType;
    }

    public void setProjectType(int projectType) {
        this.projectType = projectType;
    }

    public Integer getRecruitmentStatus() {
        return recruitmentStatus;
    }

    public void setRecruitmentStatus(Integer recruitmentStatus) {
        this.recruitmentStatus = recruitmentStatus;
    }

    public Integer getLostArticleStatus() {
        return lostArticleStatus;
    }

    public void setLostArticleStatus(Integer lostArticleStatus) {
        this.lostArticleStatus = lostArticleStatus;
    }
}
