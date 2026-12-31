package com.jd.mallcoo.custom.contract.request.gh;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class GHSavePetRequest extends BaseUserIdRequest {

    @JsonProperty("Id")
    @ApiModelProperty(value = "宠物ID，编辑时传")
    private Long id;

    @JsonProperty("Name")
    @ApiModelProperty(value = "宠物昵称")
    private String name;

    @JsonProperty("BreedId")
    @ApiModelProperty(value = "品种ID")
    private Long breedId;

    @JsonProperty("BreedName")
    @ApiModelProperty(value = "品种名称")
    private String breedName;

    @JsonProperty("Type")
    @ApiModelProperty(value = "类型：dog/cat/other")
    private String type;

    @JsonProperty("Gender")
    @ApiModelProperty(value = "性别：boy/girl")
    private String gender;

    @JsonProperty("Birthday")
    @ApiModelProperty(value = "生日 yyyy-MM-dd")
    private String birthday;

    @JsonProperty("Weight")
    @ApiModelProperty(value = "体重（kg）")
    private Double weight;

    @JsonProperty("Tags")
    @ApiModelProperty(value = "标签名称列表")
    private List<String> tags;

    @JsonProperty("Avatar")
    @ApiModelProperty(value = "头像URL")
    private String avatar;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Long getBreedId() { return breedId; }
    public void setBreedId(Long breedId) { this.breedId = breedId; }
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
    public List<String> getTags() { return tags; }
    public void setTags(List<String> tags) { this.tags = tags; }
    public String getAvatar() { return avatar; }
    public void setAvatar(String avatar) { this.avatar = avatar; }
}
