package com.jd.mallcoo.custom.mp.contract.dto.huexi;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2024-05-28
 */
public class OwnerDto extends BaseDto {


    /**
     * 手机号
     */
    @JsonProperty("UserId")
    @ExcelIgnore
    private Long userId;
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    @ExcelProperty(index = 0, value = "手机号")
    private String mobile;
    /**
     * 姓名
     */
    @JsonProperty("UserName")
    @ExcelProperty(index = 1, value = "姓名")
    private String userName;
    /**
     * 地址
     */
    @JsonProperty("Address")
    @ExcelProperty(index = 2, value = "地址")
    private String address;
    /**
     * 备注
     */
    @JsonProperty("Remarks")
    @ExcelProperty(index = 5, value = "备注")
    private String remarks;

    /**
     * 状态
     * 1.启用
     * 2.禁用
     */
    @JsonProperty("Status")
    @ExcelIgnore
    private int status;


    /**
     * 状态
     * 1.启用
     * 2.禁用
     */
    @JsonProperty("StatusName")
    @ExcelProperty(index = 4, value = "状态")
    private String statusName;

    /**
     * 卡号
     */
    @JsonProperty("CardNo")
    @ExcelProperty(index = 3, value = "会员卡号")
    private String cardNo;

    //region 兼容关环
    @JsonProperty("CardMobile")
    @ExcelIgnore
    private String cardMobile;

    /**
     * 数据来源
     * null和0：表示后台导入
     * 1：表示前端认证
     */
    @JsonProperty("Source")
    @ExcelIgnore
    private int source;

    /**
     * 数据来源
     * null和0：表示后台导入
     * 1：表示前端认证
     */
    @JsonProperty("SourceName")
    @ExcelIgnore
    private String sourceName;

    /**
     * 认证时间
     */
    @JsonProperty("AuthTime")
    @ExcelIgnore
    private LocalDateTime authTime;

    public String getCardMobile() {
        return cardMobile;
    }

    public void setCardMobile(String cardMobile) {
        this.cardMobile = cardMobile;
    }

    public int getSource() {
        return source;
    }

    public void setSource(int source) {
        this.source = source;
    }

    public LocalDateTime getAuthTime() {
        return authTime;
    }

    public void setAuthTime(LocalDateTime authTime) {
        this.authTime = authTime;
    }

    public String getSourceName() {
        return source==0?"后台导入":"前端认证";
    }

    public void setSourceName(String sourceName) {
        this.sourceName = sourceName;
    }
    //endregion

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getStatusName() {
        switch (this.status) {
            case 1:
                return "启用";
            case 2:
                return "禁用";
            default:
                return "";
        }
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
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

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }
}
