package com.jd.mallcoo.task.service;

import com.jd.mallcoo.common.utils.ImageUtil;
import org.springframework.stereotype.Component;

/** 读取推理图片并返回模型网关需要的原始字节。 */
@Component
public class InferenceImageLoader {

    public byte[] loadBytes(String imageUrl) {
        return ImageUtil.ConvertToByteByUrl(imageUrl);
    }
}
