package com.jd.mallcoo.custom.mp.contract.request.gh.pet;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class GHQueryPetListRequest extends BaseMallIDRequest {

    @JsonProperty("Phone")
    @ApiModelProperty(value = "会员手机号")
    private String phone;

    @JsonProperty("CardNo")
    @ApiModelProperty(value = "会员卡号")
    private String cardNo;

    @JsonProperty("PetName")
    @ApiModelProperty(value = "宠物名称")
    private String petName;

    @JsonProperty("PageIndex")
    @ApiModelProperty(value = "页码，从1开始")
    private Integer pageIndex;

    @JsonProperty("PageSize")
    @ApiModelProperty(value = "每页条数")
    private Integer pageSize;

    public String getPhone() { return phone; }
    public void setPhone(String phone) { this.phone = phone; }
    public String getCardNo() { return cardNo; }
    public void setCardNo(String cardNo) { this.cardNo = cardNo; }
    public String getPetName() { return petName; }
    public void setPetName(String petName) { this.petName = petName; }
    public Integer getPageIndex() { return pageIndex; }
    public void setPageIndex(Integer pageIndex) { this.pageIndex = pageIndex; }
    public Integer getPageSize() { return pageSize; }
    public void setPageSize(Integer pageSize) { this.pageSize = pageSize; }
}
