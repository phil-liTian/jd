package com.jd.mallcoo.mp.service;

import java.io.InputStream;
import java.nio.file.Path;

/** 评测集原始 Excel 文件存储。 */
public interface EvaluationSetObjectStorage {

    /** 上传本地临时文件并返回对象地址；文件形式可支持 SDK 在失败重试时重新打开流。 */
    String upload(Path file, Long setId, String originalFileName);

    /** 打开 OSS 对象下载流，调用方负责关闭流。 */
    StoredObject download(String objectUrl);

    record StoredObject(InputStream inputStream, long contentLength, String contentType, String fileName) {
    }
}
