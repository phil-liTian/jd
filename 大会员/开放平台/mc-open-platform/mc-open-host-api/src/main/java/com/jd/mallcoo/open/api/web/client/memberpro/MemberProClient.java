package com.jd.mallcoo.open.api.web.client.memberpro;

import com.jd.mallcoo.open.api.web.client.memberpro.request.*;
import com.jd.mallcoo.open.api.web.client.memberpro.response.*;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.util.function.Supplier;

/**
 * 付费会员服务API客户端封装
 */
@Component
public class MemberProClient {

    private static final Logger logger = LoggerFactory.getLogger(MemberProClient.class);

    @Resource
    private MemberProApi memberProApi;

    private <T> T execute(String methodName, Supplier<ResultVO<T>> supplier) {
        try {
            ResultVO<T> result = supplier.get();
            if (result != null && result.data != null) {
                return result.data;
            } else {
                logger.info("{} failed", methodName);
                return null;
            }
        } catch (Exception e) {
            logger.error("{} exception", methodName, e);
            return null;
        }
    }

    private Boolean executeVoid(String methodName, Supplier<ResultVO<Void>> supplier) {
        try {
            ResultVO<Void> result = supplier.get();
            if (result != null && result.data != null) {
                return true;
            } else {
                logger.info("{} failed", methodName);
                return false;
            }
        } catch (Exception e) {
            logger.error("{} exception", methodName, e);
            return false;
        }
    }

    public GetInfoByUIDModel getInfoByUID(GetInfoByUIDRequest request) {
        return execute("getInfoByUID", () -> memberProApi.getInfoByUID(request));
    }

    /**
     * 获取付费会员信息，返回完整结果（含 code/message），供业务层透传错误码
     */
    public ResultVO<GetInfoByUIDModel> getInfoByUIDRaw(GetInfoByUIDRequest request) {
        try {
            return memberProApi.getInfoByUID(request);
        } catch (Exception e) {
            logger.error("getInfoByUID exception", e);
            return null;
        }
    }

    public Boolean privilegeRecordUploadData(UploadDataRequest request) {
        return executeVoid("privilegeRecordUploadData", () -> memberProApi.privilegeRecordUploadData(request));
    }

    /**
     * 权益发放记录上传，返回完整结果（含 code/message）
     */
    public ResultVO<Void> privilegeRecordUploadDataRaw(UploadDataRequest request) {
        try {
            return memberProApi.privilegeRecordUploadData(request);
        } catch (Exception e) {
            logger.error("privilegeRecordUploadData exception", e);
            return null;
        }
    }

    public Void freeze(FreezeRequest request) {
        executeVoid("freeze", () -> memberProApi.freeze(request));
        return null;
    }

    public GetConfigByMallIDModel getConfigByMallID(GetConfigByMallIDRequest request) {
        return execute("getConfigByMallID", () -> memberProApi.getConfigByMallID(request));
    }
}