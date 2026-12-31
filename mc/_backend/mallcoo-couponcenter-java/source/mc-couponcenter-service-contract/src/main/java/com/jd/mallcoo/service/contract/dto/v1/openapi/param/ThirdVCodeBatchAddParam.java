package com.jd.mallcoo.service.contract.dto.v1.openapi.param;

import com.jd.mallcoo.service.contract.dto.v1.openapi.entity.VCode;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;
import java.util.ArrayList;

/**
 * 导入第三方券码接口 入参
 */
@ApiModel("导入第三方券码接口 入参")
public class ThirdVCodeBatchAddParam {

    /**
     * 商场ID【必填】
     */
    @ApiModelProperty(value = "商场ID【必填】", required = true)
    private long MallID;

    /**
     * 需要导入第三方券码的券模板编号【与 CardVoucherRuleID 二选一】
     */
    @ApiModelProperty(value = "需要导入第三方券码的券模板编号【与 CardVoucherRuleID 二选一】", required = false)
    private String CardVoucherRuleNo;

    /**
     * 需要导入第三方券码的券模板ID【与 CardVoucherRuleNo 二选一，优先使用此列】
     */
    @ApiModelProperty(value = "需要导入第三方券码的券模板ID【与 CardVoucherRuleNo 二选一，优先使用此列】", required = false)
    private long CardVoucherRuleID;

    /**
     * 需要导入的第三方券码集合【必填】
     */
    @ApiModelProperty(value = "需要导入的第三方券码集合【必填】", required = true)
    private List<VCode> VCodeList;

    /**
     * 操作人ID【必填】
     */
    @ApiModelProperty(value = "操作人ID【必填】", required = true)
    private long OperateID;

    /**
     * 操作人姓名【必填】
     */
    @ApiModelProperty(value = "操作人姓名【必填】", required = true)
    private String OperateName;

    /**
     * 默认构造函数
     */
    public ThirdVCodeBatchAddParam() {
        this.VCodeList = new ArrayList<>();
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public String getCardVoucherRuleNo() {
        return CardVoucherRuleNo;
    }

    public void setCardVoucherRuleNo(String cardVoucherRuleNo) {
        CardVoucherRuleNo = cardVoucherRuleNo;
    }

    public long getCardVoucherRuleID() {
        return CardVoucherRuleID;
    }

    public void setCardVoucherRuleID(long cardVoucherRuleID) {
        CardVoucherRuleID = cardVoucherRuleID;
    }

    public List<VCode> getVCodeList() {
        return VCodeList;
    }

    public void setVCodeList(List<VCode> vCodeList) {
        VCodeList = vCodeList;
    }

    public long getOperateID() {
        return OperateID;
    }

    public void setOperateID(long operateID) {
        OperateID = operateID;
    }

    public String getOperateName() {
        return OperateName;
    }

    public void setOperateName(String operateName) {
        OperateName = operateName;
    }
}
