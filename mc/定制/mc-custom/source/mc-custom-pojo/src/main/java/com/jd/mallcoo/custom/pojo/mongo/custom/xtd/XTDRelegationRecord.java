package com.jd.mallcoo.custom.pojo.mongo.custom.xtd;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 新天地保级记录
 * (24日，和调整卡级通用)
 * @author liuxiaoqing45
 * @date 2022-01-11
 */
@Document(collection = "XTDRelegationRecord")
public class XTDRelegationRecord extends BaseMallIdEntity {

    /**
     * 1:延长保级
     * 2:调整卡级
     * 3.导入员工
     * 4.导入商户品牌Banner图片
     * 5.导入商户推荐菜
     * 6.导入商户餐饮标签
     * 7.导入商户额外字段
     */
    @Field(value = "Type")
    private Integer type;
    /**
     * 文件名
     */
    @Field(value = "FileName")
    private String fileName;
    /**
     * 文件地址
     */
    @Field(value = "FileUrl")
    private String fileUrl;
    /**
     * 审批文件地址
     */
    @Field(value = "ApprovalFileUrl")
    private String approvalFileUrl;
    /**
     * 审批文件名称
     */
    @Field(value = "ApprovalFileName")
    private String approvalFileName;
    /**
     * 处理状态
     */
    @Field(value = "ProcessingStatus")
    private Integer processingStatus;
    /**
     * 执行总数
     */
    @Field(value = "count")
    private  Long count;
    /**
     * 执行成功总数
     */
    @Field(value = "SuccessCount")
    private  Long successCount;
    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog>  logs;
    /**
     * 结果
     */
    @Field(value = "ResultUrl")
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

    public String getApprovalFileName() {
        return approvalFileName;
    }

    public void setApprovalFileName(String approvalFileName) {
        this.approvalFileName = approvalFileName;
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

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }
}
