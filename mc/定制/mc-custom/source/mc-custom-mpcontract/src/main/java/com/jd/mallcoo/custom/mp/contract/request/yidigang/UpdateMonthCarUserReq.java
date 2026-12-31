package com.jd.mallcoo.custom.mp.contract.request.yidigang;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import javax.validation.constraints.NotNull;
import java.util.List;


public class UpdateMonthCarUserReq extends BaseMallIDRequest {

    @ApiModelProperty(value = "id")
    @NotNull(message = "ID不能为空！")
    private Long id;

    private List<String> carNumStr;

    @ApiModelProperty(value = "修改类型（1代表冻结用户，2代表解冻用户，3代表解绑车辆）")
    @NotNull(message = "修改类型不能为空")
    private Integer updateType;

    @Override
    public String validate() {
        if (updateType == 3 && CollectionUtils.isEmpty(carNumStr)) {
            return "请必须选择一个车牌号进行解绑！";
        }
        return null;
    }

    public List<String> getCarNumStr() {
        return carNumStr;
    }

    public void setCarNumStr(List<String> carNumStr) {
        this.carNumStr = carNumStr;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Integer getUpdateType() {
        return updateType;
    }

    public void setUpdateType(Integer updateType) {
        this.updateType = updateType;
    }
}
