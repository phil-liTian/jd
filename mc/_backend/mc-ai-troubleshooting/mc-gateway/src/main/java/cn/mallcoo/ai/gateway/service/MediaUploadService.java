package cn.mallcoo.ai.gateway.service;

import com.jd.mallcoo.multimedia.upload.client.UploadUtil;
import com.jd.mallcoo.multimedia.upload.client.enums.AuthTypeEnum;
import com.jd.mallcoo.multimedia.upload.client.model.FileRes;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;
import org.springframework.web.multipart.MultipartFile;

import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Path;

/**
 * 图片/文件上传到 OSS，返回可访问的 URL。
 * 流程：接收 MultipartFile → 写临时文件 → 上传 OSS → 删临时文件 → 返回 URL。
 */
@Slf4j
@Service
public class MediaUploadService {

    @Value("${mallcoo.upload.url}")
    private String uploadUrl;

    @Value("${mallcoo.upload.folder}")
    private String uploadFolder;

    private final UploadUtil uploadUtil = new UploadUtil();

    public String uploadToOss(MultipartFile file) throws IOException {
        String originalName = file.getOriginalFilename() != null
                ? file.getOriginalFilename() : "upload";
        Path tmp = Files.createTempFile("mc-upload-", "-" + originalName);
        try {
            file.transferTo(tmp);
            FileRes res = uploadUtil.uploadFile(uploadUrl, uploadFolder,
                    tmp.toString(), AuthTypeEnum.SECRET);
            return res.getFullPath() + "?alias=" + tmp.toFile().getName();
        } finally {
            try { Files.deleteIfExists(tmp); } catch (Exception e) {
                log.warn("Failed to delete tmp file: {}", tmp, e);
            }
        }
    }
}
