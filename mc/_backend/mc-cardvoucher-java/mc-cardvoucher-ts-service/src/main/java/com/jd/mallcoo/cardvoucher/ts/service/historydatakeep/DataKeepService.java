package com.jd.mallcoo.cardvoucher.ts.service.historydatakeep;

import com.jd.mallcoo.cardvoucher.common.JobResponse;
import org.springframework.beans.factory.ObjectProvider;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 历史数据留存切割任务
 */
@Service
public class DataKeepService {

    private static DataKeepService instance;

    @Autowired
    private ObjectProvider<IKeep> keepProviders;

    private DataKeepService() {
    }


    /**
     * 执行任务
     *
     * @return 处理结果
     */
    public JobResponse<String> work() {
        List<IKeep> callList = keepProviders.stream().toList();
        for (IKeep keep : callList) {
            keep.doit();
        }
        return JobResponse.ok(String.format("共处理 %d 张表的数据", callList.size()));
    }
}
