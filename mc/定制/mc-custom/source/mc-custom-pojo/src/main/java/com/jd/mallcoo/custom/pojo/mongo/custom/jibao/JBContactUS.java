package com.jd.mallcoo.custom.pojo.mongo.custom.jibao;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

@Document(collection = "JBContactUS")
public class JBContactUS extends BaseMallIdEntity {
    /**
     * 用户名
     */
    @Field("UserName")
    private String userName;
    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;
    /**
     * 性别
     */
    @Field("Sex")
    private Integer sex;
    /**
     * 会员卡号
     */
    @Field("CardNo")
    private String cardNo;


    /**
     * 反馈类型
     */
    @Field("ConsultationType")
    private Integer consultationType;
    /**
     * 反馈类型
     */
    @Field("TxtConsultationType")
    private String txtConsultationType;
    /**
     * 反馈项目名称
     */
    @Field("ProjectName")
    private String projectName;
    /**
     * 反馈项目编号
     */
    @Field("ProjectNo")
    private String projectNo;
    /**
     * 内容
     */
    @Field("Content")
    private String content;
    /**
     * 提交图片
     */
    @Field("Imgs")
    private List<String> imgs;
    /**
     * 客诉日期
     */
    @Field("Complaindate")
    private LocalDateTime complaindate;


    /**
     * 回复内容
     */
    @Field("Replycontent")
    private String replycontent;
    /**
     * 回复人
     */
    @Field("Replyby")
    private String replyby;
    /**
     * 回复日期
     */
    @Field("Replydate")
    private LocalDateTime replydate;
    /**
     * 回访电话
     */
    @Field("Returntelephone")
    private String returntelephone;

    /**
     * 状态
     * 1:待处理
     * 2：处理中
     * 3：处理完成
     */
    @Field("Status")
    private Integer status;

    public Integer getSex() {
        return sex;
    }

    public void setSex(Integer sex) {
        this.sex = sex;
    }

    public LocalDateTime getComplaindate() {
        return complaindate;
    }

    public void setComplaindate(LocalDateTime complaindate) {
        this.complaindate = complaindate;
    }

    public String getReplycontent() {
        return replycontent;
    }

    public void setReplycontent(String replycontent) {
        this.replycontent = replycontent;
    }

    public String getReplyby() {
        return replyby;
    }

    public void setReplyby(String replyby) {
        this.replyby = replyby;
    }

    public LocalDateTime getReplydate() {
        return replydate;
    }

    public void setReplydate(LocalDateTime replydate) {
        this.replydate = replydate;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getReturntelephone() {
        return returntelephone;
    }

    public void setReturntelephone(String returntelephone) {
        this.returntelephone = returntelephone;
    }

    public String getTxtConsultationType() {
        return txtConsultationType;
    }

    public void setTxtConsultationType(String txtConsultationType) {
        this.txtConsultationType = txtConsultationType;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public String getProjectNo() {
        return projectNo;
    }

    public void setProjectNo(String projectNo) {
        this.projectNo = projectNo;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getConsultationType() {
        return consultationType;
    }

    public void setConsultationType(Integer consultationType) {
        this.consultationType = consultationType;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public List<String> getImgs() {
        return imgs;
    }

    public void setImgs(List<String> imgs) {
        this.imgs = imgs;
    }
}
