package com.jd.mallcoo.cardvoucher.repository.mongo;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import com.jd.mallcoo.cardvoucher.repository.mysql.MySqlBaseRepository;

import java.util.List;

/**
 * 卡券扩展基础仓储基类[数据量大的表专用]
 * 对应 C#: Ext_CardVoucherBaseRepository_Mongo / Ext_CardVoucherBaseRepositoryAsync_Mongo
 * 数据库: Coupon_Ext (MySQL: coupon_ext)
 *
 * @param <TEntity> 实体类型
 * @param <TKey> 主键类型
 */
@DS(DynamicDsConst.COUPON_EXT)
public class ExtCardVoucherBaseRepository<TEntity, TKey> extends MySqlBaseRepository<TEntity, TKey> {

    public static final String LongID = "id";
    public static final String DB_NAME = "Coupon_Ext";

    /**
     * 查询列表（带 limit）
     */
    public List<TEntity> getList(QueryWrapper<TEntity> qw, int limit) {
        qw.last("LIMIT " + limit);
        return getList(qw);
    }

    /**
     * 查询总数（带 limit）
     */
    public long count(QueryWrapper<TEntity> qw, int limit) {
        qw.last("LIMIT " + limit);
        return count(qw);
    }
}