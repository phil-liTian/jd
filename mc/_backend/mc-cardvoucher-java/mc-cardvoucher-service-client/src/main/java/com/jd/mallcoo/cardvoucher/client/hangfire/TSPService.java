package com.jd.mallcoo.cardvoucher.client.hangfire;

import com.jd.mallcoo.boot.starter.tsp.ITaskScheduleService;
import com.jd.mallcoo.boot.starter.tsp.models.TaskScheduleRequest;
import com.jd.mallcoo.boot.starter.tsp.models.TaskScheduleRequestItem;
import com.jd.mallcoo.boot.starter.tsp.models.TaskScheduleResult;
import com.jd.mallcoo.boot.starter.tsp.models.TaskScheduleResultItem;
import com.jd.mallcoo.cardvoucher.client.hangfire.request.BatchStagingRequest;
import com.jd.mallcoo.cardvoucher.client.hangfire.request.StagingRequestString;
import com.jd.mallcoo.cardvoucher.client.hangfire.response.BatchEnqueueV3Model;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import retrofit2.http.Body;
import retrofit2.http.POST;

import java.util.ArrayList;
import java.util.List;

@Service
public class TSPService {

    @Autowired
    private ITaskScheduleService taskScheduleService;

    /**
     * 单条推送任务
     *
     * @param request 接口入参
     * @return
     */
    public ResultVO<String> enqueue(TaskScheduleRequest request) {
        ResultVO<String> result = new ResultVO<>();
        TaskScheduleResult res = taskScheduleService.enqueue(request);
        result.code = res.isSuccess() && !res.isHasFailed()? 1 : -1;
        return result;
    }

    /**
     * 批量推送任务
     *
     * @param request 接口入参
     * @return
     */
    public ResultVO<List<TaskScheduleResultItem>> batchEnqueueV3(TaskScheduleRequest request) {
        ResultVO<List<TaskScheduleResultItem>> result = new ResultVO<>();
        var res = taskScheduleService.enqueue(request);
        result.code = res.isSuccess() ? 1 : -1;
        result.data = res.getFailedItems() == null ? new ArrayList<>() : res.getFailedItems();
        return result;
    }
}
