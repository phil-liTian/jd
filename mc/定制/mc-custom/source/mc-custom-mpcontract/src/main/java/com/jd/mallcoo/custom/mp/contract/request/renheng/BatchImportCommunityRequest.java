package com.jd.mallcoo.custom.mp.contract.request.renheng;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * @author liuxiaoqing45
 * @date 2023-10-20
 */
public class BatchImportCommunityRequest extends BaseMallIDRequest {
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
