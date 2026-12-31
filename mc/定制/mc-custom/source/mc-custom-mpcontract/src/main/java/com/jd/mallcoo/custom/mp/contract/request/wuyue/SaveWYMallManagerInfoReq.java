package com.jd.mallcoo.custom.mp.contract.request.wuyue;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.util.CollectionUtils;

import java.util.List;

/**
 * @Autor： ygm
 * @date： 2022/1/18
 * @description：
 */
public class SaveWYMallManagerInfoReq implements ICustomValidate {

    @ApiModelProperty("所选商场信息")
    private List<MallInfosReq> selectedMallsReq;

    @Override
    public String validate() {
        if (CollectionUtils.isEmpty(this.selectedMallsReq)) {
            throw new BizException(-1, "新增商场信息不能为空");
        }
        return null;
    }

    public List<MallInfosReq> getSelectedMallsReq() {
        return selectedMallsReq;
    }

    public void setSelectedMallsReq(List<MallInfosReq> selectedMallsReq) {
        this.selectedMallsReq = selectedMallsReq;
    }
}
