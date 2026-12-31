package com.jd.mallcoo.crm.common.utils;

import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;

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
    public static <T> void checkResultVOT(ResultVO<BizResult<T>> resultVO) {
        if (resultVO.code != 1) {
            throw new BizException(resultVO.code, resultVO.msg);
        }
        if (resultVO.data.bizCode != 1) {
            throw new BizException(resultVO.data.bizCode, resultVO.data.msg);
        }
    }

    /**
     * 校验结果是否正常
     *
     * @param resultVO
     */
    public static void checkResultVO(ResultVO<BizResult> resultVO) {
        if (resultVO.code != 1) {
            throw new BizException(resultVO.code, resultVO.msg);
        }
        if (resultVO.data.bizCode != 1) {
            throw new BizException(resultVO.data.bizCode, resultVO.data.msg);
        }
    }

    public static <T> T getData(ResultVO<BizResult<T>> resultVO) {
        if (resultVO == null) {
            return null;
        }

        if (resultVO.code == 1 && resultVO.data.bizCode == 1) {
            return resultVO.data.data;
        }

        return null;
    }
}
