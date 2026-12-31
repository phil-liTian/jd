package com.jd.mallcoo.custom.mp.contract.request.bahq;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.web.multipart.MultipartFile;

/**
 * @Description TODO
 * @Author qianbingshun.1
 * @Date 2025/10/16 16:59
 **/
public class ImportCommunityBuildingRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "数据文件json格式")
    private MultipartFile file;

    public MultipartFile getFile() {
        return file;
    }

    public void setFile(MultipartFile file) {
        this.file = file;
    }

}
