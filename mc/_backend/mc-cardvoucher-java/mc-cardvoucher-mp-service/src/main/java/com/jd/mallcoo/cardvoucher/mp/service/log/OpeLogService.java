package com.jd.mallcoo.cardvoucher.mp.service.log;

import com.jd.mallcoo.cardvoucher.entity.log.OperatingLog;
import com.jd.mallcoo.cardvoucher.mp.repository.log.OperatingBsonLogRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.log.model.GetDataResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 日志查询服务
 * 对应 C#: Mc.CardVoucher.MP.Service.OpeLogService
 */
@Service
public class OpeLogService {

    @Autowired
    private OperatingBsonLogRepository opeLogRepository;

    /**
     * 获取日志列表
     *
     * @param jsonFind   查询条件JSON
     * @param jsonField  字段JSON
     * @param jsonSort   排序JSON
     * @param skip       跳过数量
     * @param limit      限制数量
     * @param page       页码
     * @param pageSize   每页大小
     * @param type       类型
     * @param exportType 导出类型
     * @param count      返回总数
     * @param opeList    返回操作日志列表
     * @return BsonDocument列表
     */
    public GetDataResult getList(String jsonFind, String jsonField, String jsonSort,
                                 int skip, int limit, int page, int pageSize,
                                 int type, int exportType,
                                 long[] count, List<OperatingLog> opeList) {
        return opeLogRepository.getData(jsonFind, jsonField, jsonSort, skip, limit,
                page > 1 ? page - 1 : 0, pageSize,
                type == 1, exportType == 1);
    }

    /**
     * 根据ID获取Bson数据
     *
     * @param jsonFind 查询条件JSON
     * @return BsonDocument列表
     */
    public List<Object> getBsonById(String jsonFind) {
        return opeLogRepository.getBsonData(jsonFind);
    }
}
