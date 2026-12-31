package com.jd.mallcoo.crm.mp.client;

import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.crm.mp.client.model.task.JobAndTrigger;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import retrofit2.http.GET;
import retrofit2.http.Query;

/**
 * @author yuanchengman
 * @date 2022-09-23
 */
@RetrofitClient(baseUrl = "${task.api.host}")
public interface TaskServiceApi {
    @GET("job/queryjob")
    BizResult<Page<JobAndTrigger>> queryJob(@Query("pageNum") int pageNum, @Query("pageSize") int pageSize);

    @GET("job/pausejob")
    BizResult<String> pauseJob(@Query("groupName") String groupName, @Query("jobName") String jobName);

    @GET("job/resumejob")
    BizResult<String> resumeJob(@Query("groupName") String groupName, @Query("jobName") String jobName);

    @GET("job/triggerjob")
    BizResult<String> triggerJob(@Query("groupName") String groupName, @Query("jobName") String jobName);

    @GET("job/updatejob")
    BizResult<String> updateJob(@Query("groupName") String groupName, @Query("jobName") String jobName, @Query("cronExp") String cronExp);
}
