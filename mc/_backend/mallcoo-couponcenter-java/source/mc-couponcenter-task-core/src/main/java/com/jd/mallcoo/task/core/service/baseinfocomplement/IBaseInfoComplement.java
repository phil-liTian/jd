package com.jd.mallcoo.task.core.service.baseinfocomplement;


import com.jd.mallcoo.pojo.taskz.RecordIDTask;

/**
 * 基础信息补全接口
 */
public interface IBaseInfoComplement {
    /**
     * 获取当前类型的标识ID
     *
     * @return 类型标识ID
     */
    String getTypeID();

    /**
     * 处理当前类型商场信息补全
     *
     * @param record 当前处理的执行记录
     * @param limit  每批次获取的数据量
     * @return CompletableFuture对象
     */
    void complement(RecordIDTask record, int limit);
}