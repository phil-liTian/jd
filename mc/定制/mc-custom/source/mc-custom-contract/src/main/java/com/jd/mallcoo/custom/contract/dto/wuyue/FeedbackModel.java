package com.jd.mallcoo.custom.contract.dto.wuyue;

import io.swagger.annotations.ApiModelProperty;
import org.apache.commons.lang3.StringUtils;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/4/25 15:47
 * @desc : 文件描述
 */
public class FeedbackModel {
    /**
     * 客诉单号
     */
    @ApiModelProperty(value = "客诉单号")
    private Long zsqno;
    /**
     * 审批状态
     */
    @ApiModelProperty(value = "审批状态")
    private String zestatus;
    /**
     * 商管项目
     */
    @ApiModelProperty(value = "商管项目")
    private String zprojid;
    /**
     * 姓名
     */
    @ApiModelProperty(value = "姓名")
    private String zksnm;
    /**
     * 电话
     */
    @ApiModelProperty(value = "电话")
    private String zkstel;
    /**
     * 投诉内容
     */
    @ApiModelProperty(value = "投诉内容")
    private String zksnr;

    /**
     * 投诉时间
     */
    @ApiModelProperty(value = "投诉时间")
    private String ztjtm;

    /**
     * 附件
     */
    @ApiModelProperty(value = "附件")
    private List<XCAttachFileModel> zfj;

    /**
     * 客服回复
     */
    @ApiModelProperty(value = "客服回复")
    private String zkshf;

    /**
     * 评价评分
     */
    @ApiModelProperty(value = "评价评分")
    private String zpjpf;

    /**
     * 评价时间
     */
    @ApiModelProperty(value = "评价时间")
    private String zpjsj;

    /**
     * 评价内容
     */
    @ApiModelProperty(value = "评价内容")
    private String zpjnr;

    /**
     * 意见分类
     */
    @ApiModelProperty(value = "意见分类")
    private String zyjfl;

    public Long getZsqno() {
        return zsqno;
    }

    public void setZsqno(Long zsqno) {
        this.zsqno = zsqno;
    }

    public String getZestatus() {
        return zestatus;
    }

    public void setZestatus(String zestatus) {
        this.zestatus = zestatus;
    }

    public String getZprojid() {
        return zprojid;
    }

    public void setZprojid(String zprojid) {
        this.zprojid = zprojid;
    }

    public String getZksnm() {
        return zksnm;
    }

    public void setZksnm(String zksnm) {
        this.zksnm = zksnm;
    }

    public String getZkstel() {
        return zkstel;
    }

    public void setZkstel(String zkstel) {
        this.zkstel = zkstel;
    }

    public String getZksnr() {
        return zksnr;
    }

    public void setZksnr(String zksnr) {
        this.zksnr = zksnr;
    }

    public String getZtjtm() {
        return ztjtm;
    }

    public void setZtjtm(String ztjtm) {
        this.ztjtm = ztjtm;
    }

    public List<XCAttachFileModel> getZfj() {
        return zfj;
    }

    public void setZfj(List<XCAttachFileModel> zfj) {
        this.zfj = zfj;
    }

    public String getZkshf() {
        return zkshf;
    }

    public void setZkshf(String zkshf) {
        this.zkshf = zkshf;
    }

    public String getZpjpf() {
        return zpjpf;
    }

    public void setZpjpf(String zpjpf) {
        this.zpjpf = zpjpf;
    }

    public String getZpjsj() {
        return zpjsj;
    }

    public void setZpjsj(String zpjsj) {
        this.zpjsj = zpjsj;
    }

    public String getZpjnr() {
        return zpjnr;
    }

    public void setZpjnr(String zpjnr) {
        this.zpjnr = zpjnr;
    }

    public String getZyjfl() {
        if(StringUtils.isNotBlank(zyjfl) && zyjfl.equals("20"))
            return "优化建议";
        return "问题投诉";
    }

    public void setZyjfl(String zyjfl) {
        this.zyjfl = zyjfl;
    }
}
