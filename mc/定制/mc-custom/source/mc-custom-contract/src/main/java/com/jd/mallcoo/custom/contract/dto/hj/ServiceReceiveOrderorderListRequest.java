package com.jd.mallcoo.custom.contract.dto.hj;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.PageModel;

public class ServiceReceiveOrderorderListRequest extends BaseUserIdRequest {
    /**
     * 1:物品领取
     * 2:礼品包装
     */
    private Integer type;
    /**
     * 1:待支付
     * 2：已支付
     * 3：订单关闭
     */
    private Integer status;
    private PageModel pageModel;

    public PageModel getPageModel() {
        return pageModel;
    }

    public void setPageModel(PageModel pageModel) {
        this.pageModel = pageModel;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    @Override
    public String validate() {
        if (type != 1 && type != 2) {
            return "type输入错误";
        }
        if (status != null && (status < 0 || status > 3)) {
            return "订单状态错误";
        }
        return super.validate();
    }
}
