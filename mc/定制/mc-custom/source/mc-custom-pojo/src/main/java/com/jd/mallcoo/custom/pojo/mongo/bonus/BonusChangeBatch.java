package com.jd.mallcoo.custom.pojo.mongo.bonus;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;

/**
 * @author : penghaiqing3
 * @date : 2024/6/3 10:45
 * @desc : 积分调整批次
 */
@Document(collection = "BonusChangeBatch")
public class BonusChangeBatch extends BaseMallIdEntity {

    /**
     * 批次号
     */
    private String batchNo;

    /**
     * 批次状态
     * 0:等待导入 1:导入中 2::导入完成
     */
    private Integer batchStatus;

    /**
     * 批次总数量
     */
    private Integer total;

    /**
     * 成功数量
     */
    private Integer successCount;

    /**
     * 失败数量
     */
    private Integer failCount;

    /**
     * 未执行数量
     */
    private Integer unknowCount;

    /**
     * 导入文件地址
     */
    private String fileUrl;

    /**
     * 导入文件
     */
    private String fileName;


    public String getBatchNo() {
        return batchNo;
    }

    public void setBatchNo(String batchNo) {
        this.batchNo = batchNo;
    }

    public Integer getBatchStatus() {
        return batchStatus;
    }

    public void setBatchStatus(Integer batchStatus) {
        this.batchStatus = batchStatus;
    }

    public Integer getTotal() {
        return total;
    }

    public void setTotal(Integer total) {
        this.total = total;
    }

    public Integer getSuccessCount() {
        return successCount;
    }

    public void setSuccessCount(Integer successCount) {
        this.successCount = successCount;
    }

    public Integer getFailCount() {
        return failCount;
    }

    public void setFailCount(Integer failCount) {
        this.failCount = failCount;
    }

    public Integer getUnknowCount() {
        return unknowCount;
    }

    public void setUnknowCount(Integer unknowCount) {
        this.unknowCount = unknowCount;
    }

    public String getFileUrl() {
        return fileUrl;
    }

    public void setFileUrl(String fileUrl) {
        this.fileUrl = fileUrl;
    }

    public String getFileName() {
        return fileName;
    }

    public void setFileName(String fileName) {
        this.fileName = fileName;
    }
}
