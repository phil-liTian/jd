package com.jd.mallcoo.custom.mp.contract.request.xgll;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.mp.contract.base.PageModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author : penghaiqing3
 * @date : 2023/6/27 10:56
 * @desc : 文件描述
 */
public class SLCBindCardListRequest  extends BasePageRequest {

    private String mobile;

    private String cardNo;

    private Integer status;

    private String slcCardNo;

    private Integer activiteStatus;

    /**
     * 绑定操作时间
     */
    @ApiModelProperty(value = "绑定操作时间",name ="bindTimeStart" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime bindTimeStart;

    /**
     * 绑定操作时间
     */
    @ApiModelProperty(value = "绑定操作时间",name ="bindTimeEnd" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime bindTimeEnd;

    public PageModel getPageModel(){
        PageModel pageModel = new PageModel();
        pageModel.setPageIndex(this.getPageIndex());
        pageModel.setPageSize(this.getPageSize());
        return pageModel;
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

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getSlcCardNo() {
        return slcCardNo;
    }

    public void setSlcCardNo(String slcCardNo) {
        this.slcCardNo = slcCardNo;
    }

    public Integer getActiviteStatus() {
        return activiteStatus;
    }

    public void setActiviteStatus(Integer activiteStatus) {
        this.activiteStatus = activiteStatus;
    }

    public LocalDateTime getBindTimeStart() {
        return bindTimeStart;
    }

    public void setBindTimeStart(LocalDateTime bindTimeStart) {
        this.bindTimeStart = bindTimeStart;
    }

    public LocalDateTime getBindTimeEnd() {
        return bindTimeEnd;
    }

    public void setBindTimeEnd(LocalDateTime bindTimeEnd) {
        this.bindTimeEnd = bindTimeEnd;
    }
}
