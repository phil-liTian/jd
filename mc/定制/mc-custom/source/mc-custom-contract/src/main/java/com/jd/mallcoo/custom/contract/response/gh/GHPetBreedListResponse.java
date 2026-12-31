package com.jd.mallcoo.custom.contract.response.gh;

import java.util.List;

public class GHPetBreedListResponse {
    private List<BreedItem> list;

    public List<BreedItem> getList() { return list; }
    public void setList(List<BreedItem> list) { this.list = list; }

    public static class BreedItem {
        private Long id;
        private String name;
        private String type;
        private Integer sort;

        public Long getId() { return id; }
        public void setId(Long id) { this.id = id; }
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
        public String getType() { return type; }
        public void setType(String type) { this.type = type; }
        public Integer getSort() { return sort; }
        public void setSort(Integer sort) { this.sort = sort; }
    }
}
