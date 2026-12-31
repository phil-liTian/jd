package com.jd.mallcoo.task.core.service.baseinfocomplement;

import com.jd.mallcoo.pojo.taskz.RecordIDTask;
import com.jd.mallcoo.task.core.repository.taskz.RecordIDTaskRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 基础信息补全service
 */
@Service
public class BaseComplementService {
    /**
     * 每批次获取的条数
     */
    private static final int LIMIT = 1000;

    /**
     * 执行任务的当前的ID记录表 仓储
     */
    @Autowired
    private RecordIDTaskRepository recordIDRepo;

    /**
     * 需要处理商场信息补全的实例集合
     */
    @Autowired
    private List<IBaseInfoComplement> infoTasks;

    /**
     * 补全信息
     *
     * @return CompletableFuture对象
     */
    public void complement() {
        try {
            // 获取所有的任务最新标识
            List<RecordIDTask> recordList = recordIDRepo.getAll();

            for (IBaseInfoComplement miComplement : infoTasks) {
                RecordIDTask record = recordList.stream()
                        .filter(x -> x.getId().equals(miComplement.getTypeID()))
                        .findFirst()
                        .orElse(null);
                if (record != null) {
                    miComplement.complement(record, LIMIT);
                }
            }
        } catch (Exception e) {
            throw new RuntimeException("补全信息失败", e);
        }
    }
}