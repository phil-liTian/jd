package com.jd.mallcoo.custom.mp.contract.request.sytgl;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.util.List;

/**
 * 三亚太古里 保存车场聚合页配置请求（全量覆盖提交）
 */
public class SaveSytglParkingAggConfigRequest extends BaseMallIDRequest {

    @JsonProperty(value = "ConfigList")
    private List<ConfigInfo> configList;

    public List<ConfigInfo> getConfigList() {
        return configList;
    }

    public void setConfigList(List<ConfigInfo> configList) {
        this.configList = configList;
    }

    public static class ConfigInfo {
        @JsonProperty(value = "ID")
        private long id;
        @JsonProperty(value = "ImageUrl")
        private String imageUrl;
        @JsonProperty(value = "Link")
        private String link;

        public long getId() {
            return id;
        }

        public void setId(long id) {
            this.id = id;
        }

        public String getImageUrl() {
            return imageUrl;
        }

        public void setImageUrl(String imageUrl) {
            this.imageUrl = imageUrl;
        }

        public String getLink() {
            return link;
        }

        public void setLink(String link) {
            this.link = link;
        }
    }
}
