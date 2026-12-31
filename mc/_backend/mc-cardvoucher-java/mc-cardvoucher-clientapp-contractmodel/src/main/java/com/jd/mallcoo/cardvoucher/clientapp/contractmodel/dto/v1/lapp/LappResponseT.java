package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp;

import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.common.ResponseModel;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 接口结果返回 (泛型版本)
 *
 * @param <T> 数据类型
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class LappResponseT<T> extends ResponseModel<T, Integer> {
}
