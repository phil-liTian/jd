package com.jd.mallcoo.cardvoucher.dto.v1.rule.param;

import java.util.List;

import com.jd.mallcoo.cardvoucher.dto.BaseParam;
import com.jd.mallcoo.cardvoucher.dto.v1.rule.entity.VCode;

/**
 * 导入第三方券码接口 入参
 */
public class ThirdVCodeBatchAddParam extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【已作废，不再由调用方传入，下游通过 cvrid 查模板获取】
     */
    @Deprecated
    private long MallID;

    /**
     * 需要导入第三方券码的券模板编号【与 CardVoucherRuleID 二选一】
     */
    private String CardVoucherRuleNo;

    /**
     * 需要导入第三方券码的券模板ID【与 CardVoucherRuleNo 二选一，优先使用此列】
     */
    private long CardVoucherRuleID;

    /**
     * 需要导入的第三方券码集合【必填】
     */
    private List<VCode> VCodeList;

    /**
     * 操作人ID【必填】
     */
    private long OperateID;

    /**
     * 操作人姓名【必填】
     */
    private String OperateName;

    /**
     * 组织架构节点ID集合
     */
    private List<Long> NodeIDList;

    @Deprecated
    public long getMallID() {
        return MallID;
    }

    @Deprecated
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

    public List<Long> getNodeIDList() {
        return NodeIDList;
    }

    public void setNodeIDList(List<Long> nodeIDList) {
        NodeIDList = nodeIDList;
    }
}