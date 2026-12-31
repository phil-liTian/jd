package com.jd.mallcoo.invoicecenter.common.utils.async;

import com.jd.mallcoo.invoicecenter.common.utils.ExptUtil;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.scheduling.annotation.Async;
import org.springframework.stereotype.Service;

/**
 * @author : penghaiqing3
 * @date : 2023/8/16 11:42
 * @desc : 文件描述
 */
@Service
public class AsyncService {
    private static final Logger logger = LoggerFactory.getLogger(AsyncService.class);

    @Async
    public void asyncDo(AsyncMethod method) {
        try {
            method.result();
        } catch (Exception e) {
            logger.error("异步执行函数异常：" + ExptUtil.getStackTrace(e));
        }
    }
}