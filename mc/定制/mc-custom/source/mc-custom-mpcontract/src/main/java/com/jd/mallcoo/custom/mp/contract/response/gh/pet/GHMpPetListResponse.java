package com.jd.mallcoo.custom.mp.contract.response.gh.pet;

import java.util.List;

public class GHMpPetListResponse {
    private List<MpPetItem> list;
    private Integer total;
    private Integer pageIndex;
    private Integer pageSize;

    public List<MpPetItem> getList() { return list; }
    public void setList(List<MpPetItem> list) { this.list = list; }
    public Integer getTotal() { return total; }
    public void setTotal(Integer total) { this.total = total; }
    public Integer getPageIndex() { return pageIndex; }
    public void setPageIndex(Integer pageIndex) { this.pageIndex = pageIndex; }
    public Integer getPageSize() { return pageSize; }
    public void setPageSize(Integer pageSize) { this.pageSize = pageSize; }

    public static class MpPetItem {
        private Long id;
        private Long userId;
        private String userName;
        private String phone;
        private String cardNo;
        private String petName;
        private String breedName;
        private String type;
        private String gender;
        private String birthday;
        private Double weight;
        private String avatar;
        private String createTime;
        private Integer status;
        private List<String> tags;

        public Long getId() { return id; }
        public void setId(Long id) { this.id = id; }
        public Long getUserId() { return userId; }
        public void setUserId(Long userId) { this.userId = userId; }
        public String getUserName() { return userName; }
        public void setUserName(String userName) { this.userName = userName; }
        public String getPhone() { return phone; }
        public void setPhone(String phone) { this.phone = phone; }
        public String getCardNo() { return cardNo; }
        public void setCardNo(String cardNo) { this.cardNo = cardNo; }
        public String getPetName() { return petName; }
        public void setPetName(String petName) { this.petName = petName; }
        public String getBreedName() { return breedName; }
        public void setBreedName(String breedName) { this.breedName = breedName; }
        public String getType() { return type; }
        public void setType(String type) { this.type = type; }
        public String getGender() { return gender; }
        public void setGender(String gender) { this.gender = gender; }
        public String getBirthday() { return birthday; }
        public void setBirthday(String birthday) { this.birthday = birthday; }
        public Double getWeight() { return weight; }
        public void setWeight(Double weight) { this.weight = weight; }
        public String getAvatar() { return avatar; }
        public void setAvatar(String avatar) { this.avatar = avatar; }
        public String getCreateTime() { return createTime; }
        public void setCreateTime(String createTime) { this.createTime = createTime; }
        public Integer getStatus() { return status; }
        public void setStatus(Integer status) { this.status = status; }
        public List<String> getTags() { return tags; }
        public void setTags(List<String> tags) { this.tags = tags; }
    }
}
