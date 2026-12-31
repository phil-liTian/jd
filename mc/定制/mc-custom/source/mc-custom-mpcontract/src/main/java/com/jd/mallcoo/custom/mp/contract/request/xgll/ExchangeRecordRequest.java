package com.jd.mallcoo.custom.mp.contract.request.xgll;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.mp.contract.base.PageModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author : penghaiqing3
 * @date : 2023/6/12 16:37
 * @desc : 文件描述
 */
public class ExchangeRecordRequest extends BasePageRequest {
    /**
     * 会员卡号
     */
    private String cardNo;
    /**
     * 手机号
     */
    private String mobile;

    /**
     * slc会员卡号
     */
    private String slcCardNo;

    /**
     * 捐赠时间
     */
    @ApiModelProperty(value = "起始操作时间",name ="createTimeEnd" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTimeStart;

    /**
     * 捐赠时间
     */
    @ApiModelProperty(value = "截止操作时间",name ="createTimeEnd" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTimeEnd;

    public PageModel getPageModel(){
        PageModel pageModel = new PageModel();
        pageModel.setPageIndex(this.getPageIndex());
        pageModel.setPageSize(this.getPageSize());
        return pageModel;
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

    public String getSlcCardNo() {
        return slcCardNo;
    }

    public void setSlcCardNo(String slcCardNo) {
        this.slcCardNo = slcCardNo;
    }
}
