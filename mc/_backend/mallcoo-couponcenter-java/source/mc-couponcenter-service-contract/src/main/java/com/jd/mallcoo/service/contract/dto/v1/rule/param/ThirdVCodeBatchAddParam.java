package com.jd.mallcoo.service.contract.dto.v1.rule.param;

import com.jd.mallcoo.service.contract.dto.v1.rule.entity.VCode;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 导入第三方券码接口 入参
 */
@ApiModel("导入第三方券码接口 入参")
public class ThirdVCodeBatchAddParam {

    @ApiModelProperty(value = "商场ID【必填】", required = true)
    private long MallID;

    @ApiModelProperty(value = "需要导入第三方券码的券模板编号【与 CardVoucherRuleID 二选一】", required = false)
    private String CardVoucherRuleNo;

    @ApiModelProperty(value = "需要导入第三方券码的券模板ID【与 CardVoucherRuleNo 二选一，优先使用此列】", required = false)
    private long CardVoucherRuleID;

    @ApiModelProperty(value = "需要导入的第三方券码集合【必填】", required = true)
    private List<VCode> VCodeList;

    @ApiModelProperty(value = "操作人ID【必填】", required = true)
    private long OperateID;

    @ApiModelProperty(value = "操作人姓名【必填】", required = true)
    private String OperateName;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public String getCardVoucherRuleNo() {
        return CardVoucherRuleNo;
    }

    public void setCardVoucherRuleNo(String CardVoucherRuleNo) {
        this.CardVoucherRuleNo = CardVoucherRuleNo;
    }

    public long getCardVoucherRuleID() {
        return CardVoucherRuleID;
    }

    public void setCardVoucherRuleID(long CardVoucherRuleID) {
        this.CardVoucherRuleID = CardVoucherRuleID;
    }

    public List<VCode> getVCodeList() {
        return VCodeList;
    }

    public void setVCodeList(List<VCode> VCodeList) {
        this.VCodeList = VCodeList;
    }

    public long getOperateID() {
        return OperateID;
    }

    public void setOperateID(long OperateID) {
        this.OperateID = OperateID;
    }

    public String getOperateName() {
        return OperateName;
    }

    public void setOperateName(String OperateName) {
        this.OperateName = OperateName;
    }
}
