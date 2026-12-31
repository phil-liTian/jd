package com.jd.mallcoo.custom.mp.contract.request.shjl;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;
import org.apache.commons.lang3.StringUtils;

/**
 * @Autor： ygm
 * @date： 2022/2/23
 * @description：
 */
public class UpdateBaseConfigReq extends BaseMallIDRequest {

    /**
     * 提现说明设置
     */
    @ApiModelProperty(value = "提现说明设置")
    private String withdrawalDescription;

    /**
     * 金币兑换比例
     */
    @ApiModelProperty(value = "金币兑换比例")
    private Integer goldCoinsRatio;


    @Override
    public String validate() {
        if (getMallID() == null) {
            throw new BizException(-1, "商场ID不能为空");
        }
        if (StringUtils.isBlank(withdrawalDescription)) {
            throw new BizException(-1, "提现说明设置不能为空");
        }
        if (withdrawalDescription.length() > 300) {
            throw new BizException(-1, "提现说明设置不能大于300字");
        }
        if (goldCoinsRatio == null) {
            throw new BizException(-1, "金币兑换比例不能为空");
        }
        return null;
    }

    public String getWithdrawalDescription() {
        return withdrawalDescription;
    }

    public void setWithdrawalDescription(String withdrawalDescription) {
        this.withdrawalDescription = withdrawalDescription;
    }

    public Integer getGoldCoinsRatio() {
        return goldCoinsRatio;
    }

    public void setGoldCoinsRatio(Integer goldCoinsRatio) {
        this.goldCoinsRatio = goldCoinsRatio;
    }
}
