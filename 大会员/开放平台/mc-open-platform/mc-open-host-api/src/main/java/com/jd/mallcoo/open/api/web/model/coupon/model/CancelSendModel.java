package com.jd.mallcoo.open.api.web.model.coupon.model;

import com.jd.mallcoo.open.api.web.model.coupon.entity.CancelSendOut;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.ArrayList;
import java.util.List;

/**
 * 券作废(领取撤销)返回结果
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CancelSendModel {

    /**
     * 返回结果集合
     */
    private List<CancelSendOut> cancelSendList = new ArrayList<>();
}
