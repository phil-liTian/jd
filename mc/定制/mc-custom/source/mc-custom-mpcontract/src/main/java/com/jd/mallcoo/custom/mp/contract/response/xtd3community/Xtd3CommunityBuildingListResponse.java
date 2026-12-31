package com.jd.mallcoo.custom.mp.contract.response.xtd3community;

import java.util.List;

/**
 * 新天地V3 MP 社区认证楼宇列表响应
 */
public class Xtd3CommunityBuildingListResponse {

    private List<BuildingItem> list;

    public List<BuildingItem> getList() { return list; }
    public void setList(List<BuildingItem> list) { this.list = list; }

    public static class BuildingItem {
        private long id;
        private String name;
        private String letter;
        private long sortOrder;
        private String createTime;

        public long getId() { return id; }
        public void setId(long id) { this.id = id; }
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
        public String getLetter() { return letter; }
        public void setLetter(String letter) { this.letter = letter; }
        public long getSortOrder() { return sortOrder; }
        public void setSortOrder(long sortOrder) { this.sortOrder = sortOrder; }
        public String getCreateTime() { return createTime; }
        public void setCreateTime(String createTime) { this.createTime = createTime; }
    }
}
