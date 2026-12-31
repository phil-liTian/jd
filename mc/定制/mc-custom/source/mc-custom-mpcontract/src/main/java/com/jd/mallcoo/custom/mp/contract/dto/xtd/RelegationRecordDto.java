package com.jd.mallcoo.custom.mp.contract.dto.xtd;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.base.OperateLogDto;
import io.swagger.annotations.ApiModelProperty;
import retrofit2.http.Field;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-01-13
 */
public class RelegationRecordDto extends BaseDto {
    /**
     * 文件名
     */
    private String fileName;
    /**
     * 文件地址
     */
    private String fileUrl;
    /**
     * 审批文件地址
     */
    private String approvalFileUrl;
    /**
     * 审批文件名称
     */
    private String approvalFileName;
    /**
     * 处理状态
     */
    private Integer processingStatus;
    /**
     * 执行总数
     */
    private  Long count;
    /**
     * 执行成功总数
     */
    private  Long successCount;
    /**
     * 类型
     * 1：保级
     * 2：调整卡级
     */
    @ApiModelProperty(value = "类型（1：保级；2:调整卡级）",name ="type" )
    private Integer type;
    /**
     * 日志
     */
    private List<OperateLogDto> logs;


    /**
     * 结果
     */
    @JsonProperty("ResultUrl")
    private String resultUrl;

    public String getResultUrl() {
        return resultUrl;
    }

    public void setResultUrl(String resultUrl) {
        this.resultUrl = resultUrl;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getFileName() {
        return fileName;
    }

    public void setFileName(String fileName) {
        this.fileName = fileName;
    }

    public String getFileUrl() {
        return fileUrl;
    }

    public void setFileUrl(String fileUrl) {
        this.fileUrl = fileUrl;
    }

    public String getApprovalFileUrl() {
        return approvalFileUrl;
    }

    public void setApprovalFileUrl(String approvalFileUrl) {
        this.approvalFileUrl = approvalFileUrl;
    }

    public String getApprovalFileName() {
        return approvalFileName;
    }

    public void setApprovalFileName(String approvalFileName) {
        this.approvalFileName = approvalFileName;
    }

    public Integer getProcessingStatus() {
        return processingStatus;
    }

    public void setProcessingStatus(Integer processingStatus) {
        this.processingStatus = processingStatus;
    }

    public Long getCount() {
        return count;
    }

    public void setCount(Long count) {
        this.count = count;
    }

    public Long getSuccessCount() {
        return successCount;
    }

    public void setSuccessCount(Long successCount) {
        this.successCount = successCount;
    }

    public List<OperateLogDto> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLogDto> logs) {
        this.logs = logs;
    }
}
