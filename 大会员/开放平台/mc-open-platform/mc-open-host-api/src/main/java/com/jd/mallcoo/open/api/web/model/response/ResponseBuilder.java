package com.jd.mallcoo.open.api.web.model.response;

import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;

/**
 * 响应构建器
 */
public class ResponseBuilder {

    public static <T> APIResponse<T> create(ClientCode code) {
        return new APIResponse<>(code.getCode(), code.getDescription(), null);
    }

    public static <T> APIResponse<T> create(ClientCode code, String msg) {
        return new APIResponse<>(code.getCode(),
                StringUtils.isBlank(msg) ? code.getDescription() : msg, null);
    }

    public static <T> APIResponse<T> create(ClientCode code, T data) {
        return new APIResponse<>(code.getCode(), code.getDescription(), data);
    }

    public static <T> APIResponse<T> create(ClientCode code, T data, String msg) {
        return new APIResponse<>(code.getCode(),
                StringUtils.isBlank(msg) ? code.getDescription() : msg, data);
    }

    public static <T> APIResponse<T> success(T data) {
        return new APIResponse<>(ClientCode.SUCCESS.getCode(), ClientCode.SUCCESS.getDescription(), data);
    }

    public static APIResponse<Void> success() {
        return new APIResponse<>(ClientCode.SUCCESS.getCode(), ClientCode.SUCCESS.getDescription(), null);
    }

    /**
     * 将 ResultVO（用户中心返回）转换为 APIResponse，保留 code/message。
     */
    public static <T> APIResponse<T> from(ResultVO<?> resultVO) {
        if (resultVO == null) {
            return new APIResponse<>(ClientCode.FAIL.getCode(), ClientCode.FAIL.getDescription(), null);
        }
        return new APIResponse<>(resultVO.code == null ? ClientCode.FAIL.getCode() : resultVO.code,
                resultVO.msg == null ? "" : resultVO.msg, null);
    }
}
