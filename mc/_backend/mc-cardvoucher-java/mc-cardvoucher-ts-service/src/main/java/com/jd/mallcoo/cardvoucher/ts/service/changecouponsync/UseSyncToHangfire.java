package com.jd.mallcoo.cardvoucher.ts.service.changecouponsync;

import com.jd.mallcoo.boot.starter.tsp.models.TaskScheduleRequest;
import com.jd.mallcoo.boot.starter.tsp.models.TaskScheduleRequestItem;
import com.jd.mallcoo.cardvoucher.client.hangfire.TSPService;
import com.jd.mallcoo.cardvoucher.common.utils.JsonEsUtil;
import com.jd.mallcoo.cardvoucher.entity.task.ChangeCouponFollowUpTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;

import java.util.Arrays;

/**
 * 券核销接口补全任务推入hangfire 实现
 * 对应 C#: UseSyncToHangfire
 */
@Component
public class UseSyncToHangfire implements IChangeSyncToHangfire {

    private static final Logger _logger = LoggerFactory.getLogger(UseSyncToHangfire.class);

    @Override
    public CouponChangeType getChangeType() {
        return CouponChangeType.Use;
    }

    @Autowired
    private TSPService hangfireApi;

    @Value("${hangfire.appid.usecouponfollowuptask}")
    private String appId;


    @Value("${hangfire.route.usecouponfollowuptask}")
    private String route;

    @Override
    public boolean syncToHangfire(ChangeCouponFollowUpTask task) {
        TaskScheduleRequest request = new TaskScheduleRequest();
        request.setAppId(appId);
        request.setRouteUrl(route);
        TaskScheduleRequestItem item = new TaskScheduleRequestItem();
        item.setMallId(0L);
        item.setData(String.valueOf(task.getId()));
        request.setData(Arrays.asList(item));
        ResultVO<String> res = hangfireApi.enqueue(request);
        return res.code == 1;
    }
}
