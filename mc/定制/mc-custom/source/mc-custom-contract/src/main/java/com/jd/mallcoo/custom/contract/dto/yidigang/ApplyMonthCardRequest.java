package com.jd.mallcoo.custom.contract.dto.yidigang;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class ApplyMonthCardRequest extends BaseUserIdRequest {

//    /**
//     * 手机号
//     */
//    @ApiModelProperty(value = "手机号")
//    @JsonProperty("Phone")
//    private String phone;
//
//    /**
//     * 姓名
//     */
//    @ApiModelProperty(value = "姓名")
//    @JsonProperty("Name")
//    private String name;
//
//    /**
//     * 公司
//     */
//    @ApiModelProperty(value = "公司")
//    @JsonProperty("Company")
//    private String company;

    /**
     * 月租车类型 枚举：CarUserEnum
     */
    @ApiModelProperty(value = "月租车类型")
    @JsonProperty("UserType")
    private Long userType;
//    /**
//     * 车牌号1
//     */
//    @JsonProperty("CarNumOne")
//    private String carNumOne;
//
//    /**
//     * 车牌号2
//     */
//    @JsonProperty("CarNumTwo")
//    private String carNumTwo;

//    public String getPhone() {
//        return phone;
//    }
//
//    public void setPhone(String phone) {
//        this.phone = phone;
//    }
//
//    public String getName() {
//        return name;
//    }
//
//    public void setName(String name) {
//        this.name = name;
//    }
//
//    public String getCompany() {
//        return company;
//    }
//
//    public void setCompany(String company) {
//        this.company = company;
//    }

    public Long getUserType() {
        return userType;
    }

    public void setUserType(Long userType) {
        this.userType = userType;
    }

//    public String getCarNumOne() {
//        return carNumOne;
//    }
//
//    public void setCarNumOne(String carNumOne) {
//        this.carNumOne = carNumOne;
//    }
//
//    public String getCarNumTwo() {
//        return carNumTwo;
//    }
//
//    public void setCarNumTwo(String carNumTwo) {
//        this.carNumTwo = carNumTwo;
//    }

    @Override
    public String validate() {
        if(getMallID()<=0){
            return "商场id不能为空";
        }
        if(getUserId()<=0){
            return "用户id错误";
        }
        if(userType<=0){
            return "月租车类型错误";
        }
        return super.validate();
    }

    
    
}
