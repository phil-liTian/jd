package com.jd.mallcoo.custom.mp.contract.response.xtd3community;

import java.util.List;

/**
 * 新天地V3 MP 社区认证配置列表响应
 */
public class Xtd3CommunityConfigListResponse {

    private List<ConfigItem> list;

    public List<ConfigItem> getList() { return list; }
    public void setList(List<ConfigItem> list) { this.list = list; }

    public static class ConfigItem {
        private long id;
        private String type;
        private String image;
        private String sysfunctionID;
        private int cmsType;
        private String url;
        private long sortOrder;
        private int bizStatus;
        private String createTime;
        private String updateTime;

        public long getId() { return id; }
        public void setId(long id) { this.id = id; }
        public String getType() { return type; }
        public void setType(String type) { this.type = type; }
        public String getImage() { return image; }
        public void setImage(String image) { this.image = image; }
        public String getSysfunctionID() { return sysfunctionID; }
        public void setSysfunctionID(String sysfunctionID) { this.sysfunctionID = sysfunctionID; }
        public int getCmsType() { return cmsType; }
        public void setCmsType(int cmsType) { this.cmsType = cmsType; }
        public String getUrl() { return url; }
        public void setUrl(String url) { this.url = url; }
        public long getSortOrder() { return sortOrder; }
        public void setSortOrder(long sortOrder) { this.sortOrder = sortOrder; }
        public int getBizStatus() { return bizStatus; }
        public void setBizStatus(int bizStatus) { this.bizStatus = bizStatus; }
        public String getCreateTime() { return createTime; }
        public void setCreateTime(String createTime) { this.createTime = createTime; }
        public String getUpdateTime() { return updateTime; }
        public void setUpdateTime(String updateTime) { this.updateTime = updateTime; }
    }
}
