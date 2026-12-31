package com.jd.mallcoo.custom.contract.dto.wuyue;

import io.swagger.annotations.ApiModelProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/4/25 15:15
 * @desc : 文件描述
 */
public class XCAttachFileModel {

    public XCAttachFileModel(String fileName,String fileUrl,String fileTP)
    {
        this.fileName = fileName;
        this.fileTP = fileTP;
        this.fileUrl = fileUrl;
    }


    /**
     * 文件名
     */
    @ApiModelProperty(value = "文件名")
    private String fileName;
    /**
     * 文件地址
     */
    @ApiModelProperty(value = "文件地址")
    private String fileUrl;
    /**
     * 文件类型 KHTS_JC
     */
    @ApiModelProperty(value = "文件类型")
    private String fileTP;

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

    public String getFileTP() {
        return fileTP;
    }

    public void setFileTP(String fileTP) {
        this.fileTP = fileTP;
    }
}
