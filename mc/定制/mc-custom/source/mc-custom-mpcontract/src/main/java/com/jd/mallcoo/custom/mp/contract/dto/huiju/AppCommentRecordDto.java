package com.jd.mallcoo.custom.mp.contract.dto.huiju;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-07-27
 */
public class AppCommentRecordDto {
    /**
     * ID
     */
    @ApiModelProperty(value = "ID", name = "ID")
    @JsonProperty("ID")
    private Long id;
    /**
     * 创建时间
     */
    @ApiModelProperty(value = "创建时间", name = "CreateTime")
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelAttribute(order =5,headerName = "反馈时间",dateTimeFormatString="yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;

    /**
     * 更新时间
     */
    @ApiModelProperty(value = "更新时间", name ="UpdateTime" )
    @JsonProperty("UpdateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime updateTime;

    //region 用户信息
    /**
     * 用户ID
     */
    @JsonProperty("UserId")
    private long userId;
    /**
     * 会员卡号
     */
    @ExcelAttribute(order =0,headerName = "会员ID")
    @JsonProperty("CardNo")
    private String cardNo;
    /**
     * 手机号
     */
    @ExcelAttribute(order =1,headerName = "手机号")
    @JsonProperty("Mobile")
    private String mobile;
    //endregion
    //region 评论信息
    /**
     * 星极
     */
    @ExcelAttribute(order =2,headerName = "星级评价")
    @JsonProperty("StarLevel")
    private int starLevel;
    /**
     * 标签ID
     */
    @JsonProperty("LabelId")
    private String labelId;
    /**
     * 标签名称
     */
    @ExcelAttribute(order =3,headerName = "标签")
    @JsonProperty("LabelName")
    private String labelName;
    /**
     * 反馈详情
     */
    @ExcelAttribute(order =4,headerName = "反馈内容")
    @JsonProperty("Content")
    private String content;
    //endregion

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public int getStarLevel() {
        return starLevel;
    }

    public void setStarLevel(int starLevel) {
        this.starLevel = starLevel;
    }

    public String getLabelId() {
        return labelId;
    }

    public void setLabelId(String labelId) {
        this.labelId = labelId;
    }

    public String getLabelName() {
        return labelName;
    }

    public void setLabelName(String labelName) {
        this.labelName = labelName;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }
}
