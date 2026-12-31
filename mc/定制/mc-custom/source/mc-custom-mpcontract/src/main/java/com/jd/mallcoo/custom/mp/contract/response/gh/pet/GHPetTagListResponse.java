package com.jd.mallcoo.custom.mp.contract.response.gh.pet;

import java.util.List;

public class GHPetTagListResponse {

    private List<TagItem> list;

    public List<TagItem> getList() { return list; }
    public void setList(List<TagItem> list) { this.list = list; }

    public static class TagItem {
        private Long id;
        private String name;
        private Integer useCount;
        private Integer isEnable;

        public Long getId() { return id; }
        public void setId(Long id) { this.id = id; }
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
        public Integer getUseCount() { return useCount; }
        public void setUseCount(Integer useCount) { this.useCount = useCount; }
        public Integer getIsEnable() { return isEnable; }
        public void setIsEnable(Integer isEnable) { this.isEnable = isEnable; }
    }
}
