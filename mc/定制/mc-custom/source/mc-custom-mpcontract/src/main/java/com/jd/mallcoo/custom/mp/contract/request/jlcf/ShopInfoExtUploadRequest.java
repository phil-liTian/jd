package com.jd.mallcoo.custom.mp.contract.request.jlcf;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import org.springframework.web.multipart.MultipartFile;

/**
 * @author liuxiaoqing45
 * @date 2025-05-07
 */
public class ShopInfoExtUploadRequest extends BaseMallIDRequest {
    private  MultipartFile file;

    public MultipartFile getFile() {
        return file;
    }

    public void setFile(MultipartFile file) {
        this.file = file;
    }
}
