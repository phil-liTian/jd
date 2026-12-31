package com.jd.mallcoo.mp.mp.contract.response;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 图片上传配置
 *
 * @author mallcoo
 */
@Data
@Schema(description = "图片上传配置")
public class PicUploadConfig {

    @Schema(description = "上传基础路径")
    private String uploadBasePath;

    @Schema(description = "动态图片路径")
    private String dynamicImagePath;
}
