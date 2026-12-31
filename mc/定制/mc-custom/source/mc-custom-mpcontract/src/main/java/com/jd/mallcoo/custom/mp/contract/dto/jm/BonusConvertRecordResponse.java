package com.jd.mallcoo.custom.mp.contract.dto.jm;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

public class BonusConvertRecordResponse extends BaseDto {

    @ExcelAttribute(order = 2, headerName = "会员卡号")
    private String cardNo;
    @ExcelAttribute(order = 3, headerName = "手机号")
    private String mobile;
    private Integer operateResult;
    @ExcelAttribute(order = 4, headerName = "操作结果")
    private String txtoperateResult;
    @ExcelAttribute(order = 5, headerName = "备注")
    private String remark;

    @ExcelAttribute(order = 1, headerName = "ID")
    private Long txtId;

    @ExcelAttribute(order = 0, headerName = "商场名称")
    private String mallName;

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getOperateResult() {
        return operateResult;
    }

    public void setOperateResult(Integer operateResult) {
        this.operateResult = operateResult;
        if(operateResult==1){
            txtoperateResult="成功";
        }else {
            txtoperateResult="失败";
        }
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    @Override
    public void setId(Long id) {
        super.setId(id);
        txtId=id;
    }
}
