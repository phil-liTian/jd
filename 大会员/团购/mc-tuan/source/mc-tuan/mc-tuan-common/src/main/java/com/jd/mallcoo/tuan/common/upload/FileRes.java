package com.jd.mallcoo.tuan.common.upload;

public class FileRes {
    private String err;
    private String filePath;
    private String fileGuid;
    private String fileType;
    private String fullPath;

    public FileRes() {
    }

    public String getErr() {
        return this.err;
    }

    public String getFilePath() {
        return this.filePath;
    }

    public String getFileGuid() {
        return this.fileGuid;
    }

    public String getFileType() {
        return this.fileType;
    }

    public String getFullPath() {
        return this.fullPath;
    }

    public void setErr(String err) {
        this.err = err;
    }

    public void setFilePath(String filePath) {
        this.filePath = filePath;
    }

    public void setFileGuid(String fileGuid) {
        this.fileGuid = fileGuid;
    }

    public void setFileType(String fileType) {
        this.fileType = fileType;
    }

    public void setFullPath(String fullPath) {
        this.fullPath = fullPath;
    }
}
