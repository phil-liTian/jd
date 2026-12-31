package com.jd.mallcoo.custom.contract.response.gh;

import java.util.List;

public class GHPetListResponse {
    private List<PetItem> list;

    public List<PetItem> getList() { return list; }
    public void setList(List<PetItem> list) { this.list = list; }

    public static class PetItem {
        private Long id;
        private String name;
        private String breedName;
        private String type;
        private String gender;
        private String birthday;
        private String avatar;
        private Integer status;
        private String createTime;
        private List<String> tags;

        public Long getId() { return id; }
        public void setId(Long id) { this.id = id; }
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
        public String getBreedName() { return breedName; }
        public void setBreedName(String breedName) { this.breedName = breedName; }
        public String getType() { return type; }
        public void setType(String type) { this.type = type; }
        public String getGender() { return gender; }
        public void setGender(String gender) { this.gender = gender; }
        public String getBirthday() { return birthday; }
        public void setBirthday(String birthday) { this.birthday = birthday; }
        public String getAvatar() { return avatar; }
        public void setAvatar(String avatar) { this.avatar = avatar; }
        public Integer getStatus() { return status; }
        public void setStatus(Integer status) { this.status = status; }
        public String getCreateTime() { return createTime; }
        public void setCreateTime(String createTime) { this.createTime = createTime; }
        public List<String> getTags() { return tags; }
        public void setTags(List<String> tags) { this.tags = tags; }
    }
}
