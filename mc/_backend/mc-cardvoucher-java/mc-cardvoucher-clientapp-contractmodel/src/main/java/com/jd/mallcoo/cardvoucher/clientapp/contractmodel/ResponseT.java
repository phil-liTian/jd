package com.jd.mallcoo.cardvoucher.clientapp.contractmodel;

import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.common.ResponseModel;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 接口结果返回 (泛型版本)
 *
 * @param <T> 数据类型
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class ResponseT<T> extends ResponseModel<T, Code> {
}
