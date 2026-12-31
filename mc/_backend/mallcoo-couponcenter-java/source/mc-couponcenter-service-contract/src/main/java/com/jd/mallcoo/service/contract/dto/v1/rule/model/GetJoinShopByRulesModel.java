package com.jd.mallcoo.service.contract.dto.v1.rule.model;

import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.JoinMallDto;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.JoinShopDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 获取一批指定券模板对应的适用商户 回参Model
 */
@ApiModel("获取一批指定券模板对应的适用商户 回参Model")
public class GetJoinShopByRulesModel {

    @ApiModelProperty(value = "券模板编号", required = false)
    private String RuleNo;

    @ApiModelProperty(value = "券模板ID", required = false)
    private long RuleID;

    @ApiModelProperty(value = "核销方（1:不用核销 2：商场 3：商家）（VerificationType 枚举类型）", required = false)
    private int Verification;

    @ApiModelProperty(value = "参与商场集合（核销商场）", required = false)
    private List<JoinMallDto> JoinMallList;

    @ApiModelProperty(value = "参与商家集合（核销商户）", required = false)
    private List<JoinShopDto> JoinShopList;

    public String getRuleNo() {
        return RuleNo;
    }

    public void setRuleNo(String ruleNo) {
        RuleNo = ruleNo;
    }

    public long getRuleID() {
        return RuleID;
    }

    public void setRuleID(long ruleID) {
        RuleID = ruleID;
    }

    public int getVerification() {
        return Verification;
    }

    public void setVerification(int verification) {
        Verification = verification;
    }

    public List<JoinMallDto> getJoinMallList() {
        return JoinMallList;
    }

    public void setJoinMallList(List<JoinMallDto> joinMallList) {
        JoinMallList = joinMallList;
    }

    public List<JoinShopDto> getJoinShopList() {
        return JoinShopList;
    }

    public void setJoinShopList(List<JoinShopDto> joinShopList) {
        JoinShopList = joinShopList;
    }
}
