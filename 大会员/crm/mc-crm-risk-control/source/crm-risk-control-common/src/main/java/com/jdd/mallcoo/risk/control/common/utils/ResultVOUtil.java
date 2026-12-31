package com.jdd.mallcoo.risk.control.common.utils;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jdd.mallcoo.risk.control.common.exception.BizException;

import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2020-12-11
 */
public class ResultVOUtil {
    /**
     * 校验结果是否正常
     *
     * @param resultVO
     * @param <T>
     */
    public static <T> void checkResultVOT(@NotNull ResultVO<BizResult<T>> resultVO) {
        if (resultVO.code != 1) {
            throw new BizException(resultVO.code, resultVO.msg);
        }
        if (resultVO.data.bizCode != 1) {
            throw new BizException(resultVO.data.bizCode, resultVO.data.msg);
        }
//        if (resultVO.data.data == null) {
//            throw new BizException(BizCodeEnum.DATA_IS_NULL);
//        }
    }

    /**
     * 校验结果是否正常
     *
     * @param resultVO
     */
    public static void checkResultVO(@NotNull ResultVO<BizResult> resultVO) {
        if (resultVO.code != 1) {
            throw new BizException(resultVO.code, resultVO.msg);
        }
        if (resultVO.data.bizCode != 1) {
            throw new BizException(resultVO.data.bizCode, resultVO.data.msg);
        }
    }
}
