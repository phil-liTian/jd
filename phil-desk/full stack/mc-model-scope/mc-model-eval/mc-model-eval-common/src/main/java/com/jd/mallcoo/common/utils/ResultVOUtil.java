package com.jd.mallcoo.common.utils;

import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.common.exception.BizException;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;

/**
 *
 */
public class ResultVOUtil {

    public static <T> ResultVO<T> of(CodeEnum code) {
        return of(code, code.getDesc());
    }

    public static <T> ResultVO<T> of(CodeEnum code, String msg) {
        return new ResultVO<>(code.getCode(), msg, null);
    }


    public static <T> ResultVO<T> success(T data) {
        return new ResultVO<>(CodeEnum.SUCCESS.getCode(), "success", data);
    }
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

    public static <T> T checkData(ResultVO<BizResult<T>> resultVO, String resultErrorMsg) {
        if (resultVO == null || CodeEnum.SUCCESS.getCode() != resultVO.code) {
            throw new BizException(CodeEnum.FAIL.getCode(), resultErrorMsg);
        }
        return resultVO.data.data;
    }

    public static <T> T checkDataOriginalError(ResultVO<BizResult<T>> resultVO, String resultErrorMsg) {
        if (resultVO == null || CodeEnum.SUCCESS.getCode() != resultVO.code) {
            throw new BizException(CodeEnum.FAIL.getCode(), resultErrorMsg);
        }
        if (resultVO.data == null || CodeEnum.SUCCESS.getCode() != resultVO.data.bizCode) {
            throw new BizException(CodeEnum.FAIL.getCode(), resultVO.msg);
        }
        return resultVO.data.data;
    }

    public static <T> T checkDataOriginalError(ResultVO<BizResult<T>> resultVO, String resultErrorMsg, String dataErrorMsg) {
        if (resultVO == null || CodeEnum.SUCCESS.getCode() != resultVO.code) {
            throw new BizException(CodeEnum.FAIL.getCode(), resultErrorMsg);
        }
        if (resultVO.data == null || CodeEnum.SUCCESS.getCode() != resultVO.data.bizCode) {
            throw new BizException(CodeEnum.FAIL.getCode(), resultVO.msg);
        }
        if (resultVO.data.data == null) {
            throw new BizException(CodeEnum.FAIL.getCode(), dataErrorMsg);
        }
        return resultVO.data.data;
    }

    public static <T> T checkData(ResultVO<BizResult<T>> resultVO, String resultErrorMsg, String bizErrorMsg) {
        if (resultVO == null || CodeEnum.SUCCESS.getCode() != resultVO.code) {
            throw new BizException(CodeEnum.FAIL.getCode(), resultErrorMsg);
        }
        if (resultVO.data == null || CodeEnum.SUCCESS.getCode() != resultVO.data.bizCode) {
            throw new BizException(CodeEnum.FAIL.getCode(), bizErrorMsg);
        }
        return resultVO.data.data;
    }

    public static <T> T checkData(ResultVO<BizResult<T>> resultVO, String resultErrorMsg, String bizErrorMsg, String dataErrorMsg) {
        T data = checkData(resultVO, resultErrorMsg, bizErrorMsg);
        if (data == null) {
            throw new BizException(CodeEnum.FAIL.getCode(), dataErrorMsg);
        }
        return data;
    }

    public static <T> T checkData(ResultVO<BizResult<T>> resultVO, CodeEnum resultCodeEnum, CodeEnum bizCodeEnum) {
        if (resultVO == null || CodeEnum.SUCCESS.getCode() != resultVO.code) {
            throw new BizException(resultCodeEnum);
        }
        if (resultVO.data == null || CodeEnum.SUCCESS.getCode() != resultVO.data.bizCode) {
            throw new BizException(bizCodeEnum);
        }
        return resultVO.data.data;
    }

    public static <T> T checkData(ResultVO<BizResult<T>> resultVO, CodeEnum resultCodeEnum, CodeEnum bizCodeEnum, CodeEnum dataCodeEnum) {
        T data = checkData(resultVO, resultCodeEnum, bizCodeEnum);
        if (data == null) {
            throw new BizException(dataCodeEnum);
        }
        return data;
    }

}
