package com.jd.mallcoo.custom.contract.dto.wuyue;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/6/1 10:46
 * @desc : 文件描述
 */
public class FeedbackCommentRequest extends BaseUserIdRequest {
    /**
     * 客诉单号
     */
    @ApiModelProperty(value = "客诉单号")
    private Long zsqno;

    /**
     * 评价评分
     */
    @ApiModelProperty(value = "评价评分")
    private Integer zpjpf;

    /**
     * 评价内容
     */
    @ApiModelProperty(value = "评价内容")
    private String zpjnr;

    public Long getZsqno() {
        return zsqno;
    }

    public void setZsqno(Long zsqno) {
        this.zsqno = zsqno;
    }

    public Integer getZpjpf() {
        return zpjpf;
    }

    public void setZpjpf(Integer zpjpf) {
        this.zpjpf = zpjpf;
    }

    public String getZpjnr() {
        return zpjnr;
    }

    public void setZpjnr(String zpjnr) {
        this.zpjnr = zpjnr;
    }
}
