package com.jd.mallcoo.custom.contract.response.xtd3community;

import java.util.List;

/**
 * 新天地V3 C端 社区认证周边办公楼宇列表响应
 * 按拼音首字母分组返回
 */
public class Xtd3CommunityBuildingListResponse {

    private List<BuildingGroup> groups;

    public List<BuildingGroup> getGroups() {
        return groups;
    }

    public void setGroups(List<BuildingGroup> groups) {
        this.groups = groups;
    }

    /** 字母分组 */
    public static class BuildingGroup {
        private String letter;
        private List<BuildingItem> items;

        public String getLetter() { return letter; }
        public void setLetter(String letter) { this.letter = letter; }
        public List<BuildingItem> getItems() { return items; }
        public void setItems(List<BuildingItem> items) { this.items = items; }
    }

    /** 楼宇项 */
    public static class BuildingItem {
        private long id;
        private String name;
        private String letter;

        public long getId() { return id; }
        public void setId(long id) { this.id = id; }
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
        public String getLetter() { return letter; }
        public void setLetter(String letter) { this.letter = letter; }
    }
}
