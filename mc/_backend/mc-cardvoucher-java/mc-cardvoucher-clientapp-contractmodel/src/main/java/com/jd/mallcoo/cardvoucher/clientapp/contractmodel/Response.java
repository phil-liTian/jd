package com.jd.mallcoo.cardvoucher.clientapp.contractmodel;

import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.common.ResponseModel;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 接口结果返回
 *
 * @param <T> 数据类型
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class Response<T> extends ResponseModel<T, Integer> {
}
