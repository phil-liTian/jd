package com.jd.mallcoo.custom.mp.contract.request.taikoo;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.response.taikoo.GetVIPDoorConfigRes;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class UpdateDoorConfigReq extends BaseMallIDRequest {

    @ApiModelProperty(value = "ID")
    private Long id;

    @ApiModelProperty(value = "门名称")
    private String doorName;

    @ApiModelProperty(value = "门ID")
    private String doorID;

    @ApiModelProperty(value = "等级规则")
    private List<GetVIPDoorConfigRes.VIPDoorCardRuleDTO> cardRules;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getDoorName() {
        return doorName;
    }

    public void setDoorName(String doorName) {
        this.doorName = doorName;
    }

    public String getDoorID() {
        return doorID;
    }

    public void setDoorID(String doorID) {
        this.doorID = doorID;
    }

    public List<GetVIPDoorConfigRes.VIPDoorCardRuleDTO> getCardRules() {
        return cardRules;
    }

    public void setCardRules(List<GetVIPDoorConfigRes.VIPDoorCardRuleDTO> cardRules) {
        this.cardRules = cardRules;
    }
}
