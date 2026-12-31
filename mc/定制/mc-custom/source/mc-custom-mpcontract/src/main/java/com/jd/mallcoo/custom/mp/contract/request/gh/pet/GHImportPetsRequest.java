package com.jd.mallcoo.custom.mp.contract.request.gh.pet;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class GHImportPetsRequest extends BaseMallIDRequest {

    @JsonProperty("List")
    @ApiModelProperty(value = "导入数据列表")
    private List<PetImportItem> list;

    public List<PetImportItem> getList() { return list; }
    public void setList(List<PetImportItem> list) { this.list = list; }

    public static class PetImportItem {
        @JsonProperty("UserName")
        private String userName;
        @JsonProperty("Phone")
        private String phone;
        @JsonProperty("PetName")
        private String petName;
        @JsonProperty("BreedName")
        private String breedName;
        @JsonProperty("Type")
        private String type;
        @JsonProperty("Gender")
        private String gender;

        public String getUserName() { return userName; }
        public void setUserName(String userName) { this.userName = userName; }
        public String getPhone() { return phone; }
        public void setPhone(String phone) { this.phone = phone; }
        public String getPetName() { return petName; }
        public void setPetName(String petName) { this.petName = petName; }
        public String getBreedName() { return breedName; }
        public void setBreedName(String breedName) { this.breedName = breedName; }
        public String getType() { return type; }
        public void setType(String type) { this.type = type; }
        public String getGender() { return gender; }
        public void setGender(String gender) { this.gender = gender; }
    }
}
