package com.jd.mallcoo.mp.host.mp.advice.service.dto;

import lombok.Data;

/**
 * 文件上传响应DTO
 * 参考: com.jd.hbci.custom.common.utils.upload.FileRes
 *
 * @author mallcoo
 */
@Data
public class FileRes {
    
    /**
     * 错误信息
     */
    private String err;
    
    /**
     * 文件路径（相对路径）
     */
    private String filePath;
    
    /**
     * 文件GUID
     */
    private String fileGuid;
    
    /**
     * 文件类型
     */
    private String fileType;
    
    /**
     * 完整路径
     */
    private String fullPath;
    
    /**
     * 是否成功
     */
    public boolean isSuccess() {
        return err == null || err.isEmpty();
    }
}
