package com.jdd.mallcoo.risk.control.common.utils;

import com.jdd.mallcoo.risk.control.common.exception.BizException;
import com.jdd.mallcoo.risk.control.common.vo.CrmV2Result;

import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2020-12-17
 */
public class CrmV2ResultUtil {
    /**
     * 校验结果是否正常
     *
     * @param result
     * @param <T>
     */
    public static <T> void checkResultVOT(@NotNull CrmV2Result<T> result) {
        if (result.getCode() != 1) {
            throw new BizException(result.getCode(), result.getMsg());
        }

//        if (result.getData() == null) {
//            throw new BizException(BizCodeEnum.DATA_IS_NULL);
//        }
    }
}
