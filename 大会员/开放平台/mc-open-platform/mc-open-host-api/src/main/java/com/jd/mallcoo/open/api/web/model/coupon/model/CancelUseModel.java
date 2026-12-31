package com.jd.mallcoo.open.api.web.model.coupon.model;

import com.jd.mallcoo.open.api.web.model.coupon.entity.CancelUseOut;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.ArrayList;
import java.util.List;

/**
 * [撤销核销接口]返回结果
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class CancelUseModel {

    /**
     * 撤销券操作结果集合
     */
    private List<CancelUseOut> couponInfoList = new ArrayList<>();
}
