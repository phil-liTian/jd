package com.jd.mallcoo.mp.host.mp.advice.service.impl;

import com.jd.mallcoo.multimedia.upload.client.UploadUtil;
import com.jd.mallcoo.multimedia.upload.client.enums.AuthTypeEnum;
import com.jd.mallcoo.multimedia.upload.client.model.FileRes;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

/**
 * OSS文件上传服务实现
 * 基于RestTemplate实现文件上传到OSS服务器
 * 参考: com.jd.hbci.custom.common.utils.upload.UploadUtil
 *
 * @author mallcoo
 */
@Service
public class OssService {

    private static final Logger logger = LoggerFactory.getLogger(OssService.class);

    /**
     * OSS上传服务地址
     */
    @Value("${oss.upload.url:https://upload3-t.mallcoo.cn}")
    private String uploadUrl;

    @Autowired
    private UploadUtil uploadUtil;

    public String getUploadUrl(String uploadFoler,String localFilePath) {
        FileRes fileRes = uploadUtil.uploadFile(uploadUrl, uploadFoler, localFilePath,
                AuthTypeEnum.SECRET);
        if (fileRes != null) {
            return fileRes.getFullPath();
        }
        return null;
    }

}
