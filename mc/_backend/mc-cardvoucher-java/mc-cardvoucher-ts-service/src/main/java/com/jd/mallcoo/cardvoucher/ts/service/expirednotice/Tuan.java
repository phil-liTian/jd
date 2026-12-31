package com.jd.mallcoo.cardvoucher.ts.service.expirednotice;

import com.jd.mallcoo.cardvoucher.client.tuan.TuanClient;
import com.jd.mallcoo.cardvoucher.client.tuan.dto.request.CouponExpiredNotifyRequest;
import com.jd.mallcoo.cardvoucher.entity.basic.PutInChannel;
import com.jd.mallcoo.cardvoucher.entity.task.CouponExpiredNoticeTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.framework.utils.JsonUtil;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

/**
 * 团购过期通知处理
 */
@Slf4j
@Component
public class Tuan extends ExpiredNoticeBase implements IExpiredNotice {

    @Autowired
    private TuanClient tuanClient;

    @Override
    public void callBusiness(CouponExpiredNoticeTask task, PutInChannel pic) {
        // 如果是团购且已经通知成功了，则不需要再次通知
        if (pic.getChannelEnumValue() != CouponChangeChannelV2.Groupbuy.getCode() ||
                !callCheck(task, CouponChangeChannelV2.Groupbuy)) {
            return;
        }

        String request = "";
        String response = "";
        int code = 0;

        try {
            // 构建团购过期通知请求
            // 调用团购服务的过期通知接口
            CouponExpiredNotifyRequest tuanRequest = new CouponExpiredNotifyRequest();
            tuanRequest.setBussinessId(task.getBussinessID());
            tuanRequest.setCouponId(task.getCviiD());
            tuanRequest.setExpiredTime(task.getOverdueTime());

            request = JsonUtil.serialize(tuanRequest);
            var tuanResponse = tuanClient.couponExpiredNotify(tuanRequest);
            code = tuanResponse.code;
            response = JsonUtil.serialize(tuanResponse);


        } catch (Exception ex) {
            request = String.format("Error：%s", ex.toString());
            log.error("Tuan callBusiness failed", ex);
        }

        // 业务系统通知结果处理
        resultHandle(task, CouponChangeChannelV2.Groupbuy, code, request, response);
    }
}
