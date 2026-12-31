package com.jd.mallcoo.data.exportservice.config;

import org.springframework.beans.factory.annotation.Value;
import org.springframework.context.annotation.Configuration;

@Configuration
public class UploadConfig {
    @Value("${upload3.url:https://upload3-t.mallcoo.cn/}")
    private String url;

    @Value("${upload3.folder:crm3_export}")
    private String folder;

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getFolder() {
        return folder;
    }

    public void setFolder(String folder) {
        this.folder = folder;
    }
}
