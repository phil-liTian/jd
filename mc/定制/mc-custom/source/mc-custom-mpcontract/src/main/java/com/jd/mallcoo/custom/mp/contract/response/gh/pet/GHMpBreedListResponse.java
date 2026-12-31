package com.jd.mallcoo.custom.mp.contract.response.gh.pet;

import java.util.List;

public class GHMpBreedListResponse {
    private List<BreedItem> dogList;
    private List<BreedItem> catList;
    private List<BreedItem> otherList;

    public List<BreedItem> getDogList() { return dogList; }
    public void setDogList(List<BreedItem> dogList) { this.dogList = dogList; }
    public List<BreedItem> getCatList() { return catList; }
    public void setCatList(List<BreedItem> catList) { this.catList = catList; }
    public List<BreedItem> getOtherList() { return otherList; }
    public void setOtherList(List<BreedItem> otherList) { this.otherList = otherList; }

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
