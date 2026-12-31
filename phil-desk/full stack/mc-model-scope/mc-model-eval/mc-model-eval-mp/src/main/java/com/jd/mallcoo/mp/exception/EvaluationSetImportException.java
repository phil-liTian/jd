package com.jd.mallcoo.mp.exception;

import com.jd.mallcoo.common.enums.CodeEnum;

/** 评测集文件导入校验异常。 */
public class EvaluationSetImportException extends RuntimeException {
    private final CodeEnum code;

    public EvaluationSetImportException(CodeEnum code, String message) {
        super(message);
        this.code = code;
    }

    public EvaluationSetImportException(CodeEnum code, String message, Throwable cause) {
        super(message, cause);
        this.code = code;
    }

    public CodeEnum getCode() {
        return code;
    }
}
