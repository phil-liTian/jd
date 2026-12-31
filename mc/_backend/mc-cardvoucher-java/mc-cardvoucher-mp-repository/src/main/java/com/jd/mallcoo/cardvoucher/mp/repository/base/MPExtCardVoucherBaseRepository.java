package com.jd.mallcoo.cardvoucher.mp.repository.base;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import com.jd.mallcoo.cardvoucher.repository.mysql.MySqlBaseRepository;

import java.util.List;

/**
 * 卡券扩展基础仓储基类 - 专为 MP 模块设计
 * 避免依赖 mc-cardvoucher-repository 模块中的配置
 * 数据库: Coupon_Ext
 *
 * @param <TEntity> 实体类型
 * @param <TKey> 主键类型
 */
@DS(DynamicDsConst.COUPON_EXT)
public class MPExtCardVoucherBaseRepository<TEntity, TKey> extends MySqlBaseRepository<TEntity, TKey> {

    public static final String LongID = "_id";
    public static final String DB_NAME = "Coupon_Ext";

    public List<TEntity> getList(QueryWrapper<TEntity> qw, int limit) {
        qw.last("LIMIT " + limit);
        return getList(qw);
    }

    public long count(QueryWrapper<TEntity> qw, int limit) {
        qw.last("LIMIT " + limit);
        return count(qw);
    }
}
