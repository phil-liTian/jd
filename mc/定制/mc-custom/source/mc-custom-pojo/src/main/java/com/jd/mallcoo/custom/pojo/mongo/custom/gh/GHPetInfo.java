package com.jd.mallcoo.custom.pojo.mongo.custom.gh;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 天环 宠物信息
 */
@Document(collection = "GHPetInfo")
public class GHPetInfo extends BaseMallIdEntity {

    /**
     * 用户ID
     */
    @Field(value = "UserId")
    private Long userId;

    /**
     * 会员姓名
     */
    @Field(value = "UserName")
    private String userName;

    /**
     * 会员昵称
     */
    @Field(value = "NickName")
    private String nickName;

    /**
     * 会员手机
     */
    @Field(value = "Phone")
    private String phone;

    /**
     * 会员卡号
     */
    @Field(value = "CardNo")
    private String cardNo;

    /**
     * 宠物名称
     */
    @Field(value = "Name")
    private String name;

    /**
     * 品种ID
     */
    @Field(value = "BreedId")
    private Long breedId;

    /**
     * 品种名称
     */
    @Field(value = "BreedName")
    private String breedName;

    /**
     * 类型：dog/cat/other
     */
    @Field(value = "Type")
    private String type;

    /**
     * 性别
     */
    @Field(value = "Gender")
    private String gender;

    /**
     * 生日
     */
    @Field(value = "Birthday")
    private String birthday;

    /**
     * 体重（kg）
     */
    @Field(value = "Weight")
    private Double weight;

    /**
     * 标签名称列表
     */
    @Field(value = "Tags")
    private List<String> tags;

    /**
     * 头像
     */
    @Field(value = "Avatar")
    private String avatar;

    /**
     * 状态：1启用 0禁用
     */
    @Field(value = "Status")
    private Integer status = 1;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Long getBreedId() {
        return breedId;
    }

    public void setBreedId(Long breedId) {
        this.breedId = breedId;
    }

    public String getBreedName() {
        return breedName;
    }

    public void setBreedName(String breedName) {
        this.breedName = breedName;
    }

    public String getType() {
        return type;
    }

    public void setType(String type) {
        this.type = type;
    }

    public String getGender() {
        return gender;
    }

    public void setGender(String gender) {
        this.gender = gender;
    }

    public String getBirthday() {
        return birthday;
    }

    public void setBirthday(String birthday) {
        this.birthday = birthday;
    }

    public Double getWeight() {
        return weight;
    }

    public void setWeight(Double weight) {
        this.weight = weight;
    }

    public List<String> getTags() {
        return tags;
    }

    public void setTags(List<String> tags) {
        this.tags = tags;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
