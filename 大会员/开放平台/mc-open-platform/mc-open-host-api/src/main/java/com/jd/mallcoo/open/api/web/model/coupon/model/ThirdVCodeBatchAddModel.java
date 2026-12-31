package com.jd.mallcoo.open.api.web.model.coupon.model;

import com.jd.mallcoo.open.api.web.model.coupon.entity.FailVCode;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.ArrayList;
import java.util.List;

/**
 * 上传第三方券码返回结果
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ThirdVCodeBatchAddModel {

    /**
     * 总数据量
     */
    private Integer sumCount;

    /**
     * 失败的数量
     */
    private Integer failureCount;

    /**
     * 失败的券码集合
     */
    private List<FailVCode> failureList = new ArrayList<>();

    /**
     * 成功的数量
     */
    private Integer successCount;
}
