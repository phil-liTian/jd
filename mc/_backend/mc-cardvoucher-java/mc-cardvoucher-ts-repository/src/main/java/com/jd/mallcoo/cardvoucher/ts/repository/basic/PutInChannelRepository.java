package com.jd.mallcoo.cardvoucher.ts.repository.basic;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.basic.PutInChannel;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 投放渠道仓储
 * 对应 C#: PutInChannelRepositoryAsync
 */
@Repository
public class PutInChannelRepository extends CardVoucherBaseRepository<PutInChannel, Long> {

    /**
     * 获取投放渠道
     *
     * @param picId 投放渠道ID
     * @return 投放渠道
     */
    public PutInChannel get(Long picId) {
        QueryWrapper<PutInChannel> qw = new QueryWrapper<>();
        qw.eq("id", picId);
        return get(qw);
    }

    /**
     * 获取所有可用的投放渠道基础信息
     *
     * @return 投放渠道列表
     */
    public List<PutInChannel> getList() {
        QueryWrapper<PutInChannel> qw = new QueryWrapper<>();
        qw.eq("State", State.Normal.getCode());
        qw.select("id", "ChannelEnumValue");
        return getList(qw);
    }

    public List<PutInChannel> getListByIds(List<Long> picIDs) {
        QueryWrapper<PutInChannel> qw = new QueryWrapper<>();
        qw.in("id", picIDs);
        return getList(qw);
    }
}
