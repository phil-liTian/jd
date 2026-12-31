package com.jd.mallcoo.crm.exception;

import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.code.api.BonusBizCodeEnum;
import com.jd.mallcoo.crm.code.api.MemberCodeEnum;
import com.jd.mallcoo.crm.code.api.RiskCodeEnum;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;

/**
 * 业务异常
 *
 * @author YUANCHENGMAN
 * @date 2020-08-26
 */
public class BizException extends RuntimeException {
    private int code;

    private String message;

    public BizException(int code, String message) {
        super(message);
        this.code = code;
    }

    public BizException(BizCodeEnum exceptionEnum) {
        this(exceptionEnum.getCode(), exceptionEnum.getDesc());
    }

    public BizException(MpBizCodeEnum exceptionEnum) {
        this(exceptionEnum.getCode(), exceptionEnum.getDesc());
    }

    public BizException(BonusBizCodeEnum exceptionEnum) {
        this(exceptionEnum.getCode(), exceptionEnum.getDesc());
    }

    public BizException(MemberCodeEnum exceptionEnum) {
        this(exceptionEnum.getCode(), exceptionEnum.getDesc());
    }

    public BizException(RiskCodeEnum exceptionEnum) {
        this(exceptionEnum.getCode(), exceptionEnum.getDesc());
    }


    public int getCode() {
        return code;
    }
}
