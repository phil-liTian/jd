package com.jd.mallcoo.custom.mp.contract.dto.gh;

import com.alibaba.excel.annotation.ExcelProperty;

import java.io.Serializable;

/**
 * 光环集团宠物列表导出 DTO
 */
public class GHPetExportDto implements Serializable {

    @ExcelProperty(index = 0, value = "会员手机号")
    private String phone;

    @ExcelProperty(index = 1, value = "会员昵称")
    private String nickName;

    @ExcelProperty(index = 2, value = "会员卡号")
    private String cardNo;

    @ExcelProperty(index = 3, value = "宠物名称")
    private String name;

    @ExcelProperty(index = 4, value = "宠物类型")
    private String type;

    @ExcelProperty(index = 5, value = "品种")
    private String breedName;

    @ExcelProperty(index = 6, value = "性别")
    private String gender;

    @ExcelProperty(index = 7, value = "生日")
    private String birthday;

    @ExcelProperty(index = 8, value = "体重(kg)")
    private Double weight;

    @ExcelProperty(index = 9, value = "标签")
    private String tagsStr;

    @ExcelProperty(index = 10, value = "登记时间")
    private String createTime;

    public String getPhone() { return phone; }
    public void setPhone(String phone) { this.phone = phone; }

    public String getNickName() { return nickName; }
    public void setNickName(String nickName) { this.nickName = nickName; }

    public String getCardNo() { return cardNo; }
    public void setCardNo(String cardNo) { this.cardNo = cardNo; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getType() { return type; }
    public void setType(String type) { this.type = type; }

    public String getBreedName() { return breedName; }
    public void setBreedName(String breedName) { this.breedName = breedName; }

    public String getGender() { return gender; }
    public void setGender(String gender) { this.gender = gender; }

    public String getBirthday() { return birthday; }
    public void setBirthday(String birthday) { this.birthday = birthday; }

    public Double getWeight() { return weight; }
    public void setWeight(Double weight) { this.weight = weight; }

    public String getTagsStr() { return tagsStr; }
    public void setTagsStr(String tagsStr) { this.tagsStr = tagsStr; }

    public String getCreateTime() { return createTime; }
    public void setCreateTime(String createTime) { this.createTime = createTime; }
}

