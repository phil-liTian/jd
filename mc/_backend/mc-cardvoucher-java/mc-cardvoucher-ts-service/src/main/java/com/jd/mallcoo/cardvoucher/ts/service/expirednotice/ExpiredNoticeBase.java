package com.jd.mallcoo.cardvoucher.ts.service.expirednotice;

import com.jd.mallcoo.cardvoucher.entity.task.CouponExpiredNoticeTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.CouponExpiredNoticeTaskRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.util.HashMap;

/**
 * 过期通知基础类
 */
@Component
public class ExpiredNoticeBase {

    /**
     * 请求/返回 参数保存格式（调用批次_业务系统标识_请求/返回参数）
     */
    private static final String RR_FORMAT = "[%d_%s_%s]";

    @Autowired
    protected CouponExpiredNoticeTaskRepository couponExpiredNoticeTaskRepository;

    /**
     * 检查是否需要去通知指定的业务系统（如果已通知成功则无需再次通知）
     *
     * @param task    任务实体
     * @param channel 该任务对应的业务系统
     * @return 是否需要通知
     */
    protected boolean callCheck(CouponExpiredNoticeTask task, CouponChangeChannelV2 channel) {
        String channelString = channel.name();
        if (task.getRequestResult() == null) {
            return true;
        }
        if (!task.getRequestResult().containsKey(channelString)) {
            return true;
        }
        if (task.getRequestResult().containsKey(channelString) && !task.getRequestResult().get(channelString)) {
            return true;
        }
        return false;
    }

    /**
     * 业务系统通知结果处理（处理调用该业务系统是否成功）
     *
     * @param task     任务实体
     * @param channel  业务系统
     * @param code     接口返回Code
     * @param request  业务系统请求参数序列化字符串
     * @param response 业务系统返回参数序列化字符串
     */
    protected void resultHandle(CouponExpiredNoticeTask task, CouponChangeChannelV2 channel,
                                int code, String request, String response) {
        String channelString = channel.name();
        if (task.getRequestResult() == null) {
            task.setRequestResult(new HashMap<>());
        }
        if (!task.getRequestResult().containsKey(channelString)) {
            task.getRequestResult().put(channelString, false);
        }
        if (code == Code.Success.getCode()) {
            task.getRequestResult().put(channelString, true);
        } else {
            task.getRequestResult().put(channelString, false);
        }

        String formattedRequest = String.format(RR_FORMAT, task.getExecuteCount() + 1, channel.name(), request);
        String formattedResponse = String.format(RR_FORMAT, task.getExecuteCount() + 1, channel.name(), response);
        task.setRequest(task.getRequest() + formattedRequest);
        task.setResponse(task.getResponse() + formattedResponse);

        couponExpiredNoticeTaskRepository.insert(task);
    }
}
