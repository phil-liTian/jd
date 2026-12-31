package com.jd.mallcoo.custom.mp.contract.request.common;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author : penghaiqing3
 * @date : 2024/6/3 11:41
 * @desc : 前端导入数据
 */
public class BatchImportRequest extends BaseMallIDRequest {
    @JsonProperty(value = "FileUrl")
    private String fileUrl;

    @JsonProperty(value = "FileName")
    private String fileName;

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
}
