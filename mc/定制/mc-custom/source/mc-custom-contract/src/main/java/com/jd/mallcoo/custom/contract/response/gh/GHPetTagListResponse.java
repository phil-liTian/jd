package com.jd.mallcoo.custom.contract.response.gh;

import java.util.List;

public class GHPetTagListResponse {
    private List<TagItem> list;

    public List<TagItem> getList() { return list; }
    public void setList(List<TagItem> list) { this.list = list; }

    public static class TagItem {
        private Long id;
        private String name;

        public Long getId() { return id; }
        public void setId(Long id) { this.id = id; }
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
    }
}
