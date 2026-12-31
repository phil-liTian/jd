package com.jd.mallcoo.task.core.service.baseinfocomplement;

import com.jd.mallcoo.pojo.othersys.Mall;
import com.jd.mallcoo.pojo.taskz.RecordIDTask;
import com.jd.mallcoo.task.core.repository.othersys.MallRepository;
import com.jd.mallcoo.task.core.repository.taskz.RecordIDTaskRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.util.concurrent.ConcurrentHashMap;

/**
 * 信息补全帮助类
 */
@Component
public class ComplementCommon {
    /**
     * 商场仓储
     */
    @Autowired
    private MallRepository mallRepo;

    /**
     * 执行任务的当前的ID记录表 仓储
     */
    @Autowired
    private RecordIDTaskRepository recordIDRepo;

    /**
     * 商场信息记录字典
     */
    private static ConcurrentHashMap<Long, Mall> mallDic = new ConcurrentHashMap<>();

    /**
     * 根据商场ID获取对应商场基本信息
     *
     * @param mallID 商场ID
     * @return 商场实体
     */
    public Mall getMallByID(long mallID) {
        Mall mall = mallDic.get(mallID);
        if (mall != null) {
            return mall;
        }

        mall = mallRepo.getByID(mallID);
        if (mall != null) {
            mallDic.put(mallID, mall);
        }
        return mall;
    }

    /**
     * 记录本批次执行数据
     *
     * @param record 记录ID实体
     * @param dataID 本批次数据的最大ID
     * @return CompletableFuture对象
     */
    public void recordUpdate(RecordIDTask record, String dataID) {
        record.setDataID(dataID);
        record.setUpdateTime(LocalDateTime.now());
        recordIDRepo.recordUpdate(record);
    }
}