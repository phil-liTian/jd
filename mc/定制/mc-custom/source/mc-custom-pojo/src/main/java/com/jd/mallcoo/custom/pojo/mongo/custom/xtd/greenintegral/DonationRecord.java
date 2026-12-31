package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 捐赠明细
 * @author liuxiaoqing45
 * @date 2022-08-12
 */
@Document(collection = "DonationRecord")
public class DonationRecord extends BaseIDEntity {
    /**
     * 用户id
     */
    @Field(value = "UserId")
    private long userId;
    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;
    /**
     * 会员卡号
     */
    @Field(value = "CardNo")
    private String cardNo;
    /**
     * 项目id
     */
    @Field(value = "projectId")
    private long projectId;

    /**
     * 项目名称
     */
    @Field(value = "projectName")
    private String projectName;

    /**
     * 积分
     */
    @Field(value = "Integral")
    private long integral;
    /**
     * 状态
     */
    @Field(value = "Status")
    private Integer status;
    /**
     * 备注
     */
    @Field(value = "Remarks")
    private String remarks;

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public long getProjectId() {
        return projectId;
    }

    public void setProjectId(long projectId) {
        this.projectId = projectId;
    }

    public long getIntegral() {
        return integral;
    }

    public void setIntegral(long integral) {
        this.integral = integral;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }
}
