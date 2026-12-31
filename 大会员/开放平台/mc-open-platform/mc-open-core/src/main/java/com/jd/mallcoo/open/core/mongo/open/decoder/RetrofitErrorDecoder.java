package com.jd.mallcoo.open.core.mongo.open.decoder;

import com.github.lianjiatech.retrofit.spring.boot.core.ErrorDecoder;
import com.github.lianjiatech.retrofit.spring.boot.exception.RetrofitException;
import com.jd.mallcoo.open.common.exception.BizException;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import okhttp3.Request;
import okhttp3.Response;

import java.io.IOException;
import java.net.SocketTimeoutException;

/**
 * 在HTTP发生请求错误(包括发生异常或者响应数据不符合预期)的时候，错误解码器可将HTTP相关信息解码到自定义异常中
 */
public class RetrofitErrorDecoder implements ErrorDecoder {

    /**
     * 当无效响应的时候，将HTTP信息解码到异常中，无效响应由业务自行判断。
     * When the response is invalid, decode the HTTP information into the exception, invalid response is determined by business.
     *
     * @param request  request
     * @param response response
     * @return If it returns null, the processing is ignored and the processing continues with the original response.
     */
    public RuntimeException invalidRespDecode(Request request, Response response) {

        if (!response.isSuccessful()) {
            throw new BizException(response.code(), response.message());
        }

        return null;
    }


    /**
     * 当请求发生IO异常时，将HTTP信息解码到异常中。
     * When an IO exception occurs in the request, the HTTP information is decoded into the exception.
     *
     * @param request request
     * @param cause   IOException
     * @return RuntimeException
     */
    public RuntimeException ioExceptionDecode(Request request, IOException cause) {

        if(cause instanceof SocketTimeoutException){
            throw new BizException(BizCodeEnum.TIME_OUT);
        }

        return RetrofitException.errorExecuting(request, cause);
    }

}
