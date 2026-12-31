package com.jd.mallcoo.task.contract.response;

import com.jd.mallcoo.common.enums.CodeEnum;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;

/** Hangfire 任务统一响应。 */
public class HangFireTaskResponse extends ResultVO {

    public static HangFireTaskResponse build(String msg) {
        HangFireTaskResponse target = new HangFireTaskResponse();
        target.msg = msg;
        return target;
    }

    public static HangFireTaskResponse build(CodeEnum codeEnum) {
        HangFireTaskResponse target = new HangFireTaskResponse();
        target.msg = codeEnum.getDesc();
        target.code = codeEnum.getCode();
        return target;
    }

    public static HangFireTaskResponse build(int code, String msg) {
        HangFireTaskResponse target = new HangFireTaskResponse();
        target.msg = msg;
        target.code = code;
        return target;
    }
}
