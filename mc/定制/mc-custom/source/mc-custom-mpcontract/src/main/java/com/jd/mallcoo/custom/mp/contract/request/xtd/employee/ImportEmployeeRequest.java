package com.jd.mallcoo.custom.mp.contract.request.xtd.employee;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2025-04-10
 */
public class ImportEmployeeRequest extends BaseMallIDRequest {

    /**
     * 文件名称
     */
    @JsonProperty("FileName")
    private String fileName;
    /**
     * 文件路径
     */
    @JsonProperty("FileUrl")
    private String fileUrl;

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
