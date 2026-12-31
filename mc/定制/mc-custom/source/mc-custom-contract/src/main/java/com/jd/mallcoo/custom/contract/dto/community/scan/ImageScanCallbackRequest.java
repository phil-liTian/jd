package com.jd.mallcoo.custom.contract.dto.community.scan;

/**
 * @author liuxiaoqing45
 * @date 2022-10-25
 */
public class ImageScanCallbackRequest {

    /**
     * 由用户uid + seed + content拼成字符串，通过SHA256算法生产。为防篡改，您可以在获取到推送结果时，按此算法生成字符串，与checksum做一次校验。
     */
    private String checksum;
    /**
     * JSON字符串格式，content结果格式参见下文
     */
     private String content;

    public String getChecksum() {
        return checksum;
    }

    public void setChecksum(String checksum) {
        this.checksum = checksum;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }
}
