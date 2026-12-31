package com.jd.mallcoo.custom.contract.dto.jibao;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

import java.util.List;

public class SubmitQuestionRequest extends BaseUserIdRequest {
    /**
     * 用户名
     */
    private String userName;
    /**
     * 手机号
     */
    private String mobile;
    /**
     * 咨询类型
     */
    private Integer consultationType;
    /**
     * 咨询类型
     */
    private Integer txtConsultationType;
    /**
     * 反馈项目名称
     */
    private String projectName;
    /**
     * 反馈项目编号
     */
    private String projectNo;
    /**
     * 内容
     */
    private String content;
    /**
     * 提交图片
     */
    private List<String> imgs;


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

    public Integer getTxtConsultationType() {
        return txtConsultationType;
    }

    public void setTxtConsultationType(Integer txtConsultationType) {
        this.txtConsultationType = txtConsultationType;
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
