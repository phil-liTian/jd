package com.jd.mallcoo.cardvoucher.mp.repository.basic;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.cardvoucher.common.utils.BaseNumberUtil;
import com.jd.mallcoo.cardvoucher.contract.common.Tuple;
import com.jd.mallcoo.cardvoucher.entity.basic.UseChannel;
import com.jd.mallcoo.cardvoucher.enums.Basic.ChannelType;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 投放渠道仓储
 * 对应 C#: UseChannelRepositoryAsync
 */
@Repository
public class UseChannelRepository extends CardVoucherBaseRepository<UseChannel, Long> {

    /**
     * 获取ID对应的实体信息
     *
     * @param id 渠道ID
     * @return 实体信息
     */
    public UseChannel getById(long id) {
        QueryWrapper<UseChannel> qw = new QueryWrapper<>();
        qw.eq("id", id);
        return get(qw);
    }

    /**
     * 分页查询[后台]
     *
     * @param uc        查询条件（name 模糊匹配）
     * @param pageSize  每页数量
     * @param pageIndex 当前页码
     * @return Tuple(数据列表, 总数)
     */
    public Tuple<List<UseChannel>, Long> getPageList(UseChannel uc, int pageSize, int pageIndex) {
        QueryWrapper<UseChannel> countQw = new QueryWrapper<>();
        if (uc.getName() != null && !uc.getName().isEmpty()) {
            countQw.like("Name", uc.getName());
        }
        long count = count(countQw);

        QueryWrapper<UseChannel> qw = new QueryWrapper<>();
        if (uc.getName() != null && !uc.getName().isEmpty()) {
            qw.like("Name", uc.getName());
        }
        int skip = (pageIndex - 1) * pageSize;
        qw.orderByDesc("id").last("LIMIT " + skip + ", " + pageSize);
        List<UseChannel> dataList = getList(qw);
        return new Tuple<>(dataList, count);
    }

    /**
     * 分页查询[后台]（DTO 入参版）
     *
     * @param name      渠道名称（模糊匹配，可空）
     * @param pageSize  每页数量
     * @param pageIndex 当前页码
     * @return Tuple(数据列表, 总数)
     */
    public Tuple<List<UseChannel>, Long> getPageList(String name, int pageSize, int pageIndex) {
        QueryWrapper<UseChannel> countQw = new QueryWrapper<>();
        if (name != null && !name.isEmpty()) {
            countQw.like("Name", name);
        }
        long count = count(countQw);

        QueryWrapper<UseChannel> qw = new QueryWrapper<>();
        if (name != null && !name.isEmpty()) {
            qw.like("Name", name);
        }
        int skip = (pageIndex - 1) * pageSize;
        qw.orderByDesc("id").last("LIMIT " + skip + ", " + pageSize);
        List<UseChannel> dataList = getList(qw);
        return new Tuple<>(dataList, count);
    }

    /**
     * 新增投放渠道
     *
     * @param uc 渠道实体
     */
    public void add(UseChannel uc) {
        insert(uc);
    }

    /**
     * 判断渠道名称是否存在
     *
     * @param id   渠道ID（大于 0 时排除自身）
     * @param name 渠道名称
     * @return 是否存在
     */
    public boolean isNameExists(Long id, String name) {
        QueryWrapper<UseChannel> qw = new QueryWrapper<>();
        qw.eq("Name", name);
        if (BaseNumberUtil.gtZero(id)) {
            qw.ne("id", id);
        }
        return count(qw) > 0;
    }

    /**
     * 判断枚举对应值是否存在
     *
     * @param id               渠道ID（大于 0 时排除自身）
     * @param channelEnumValue 枚举对应值
     * @return 是否存在
     */
    public boolean isEnumValueExists(Long id, int channelEnumValue) {
        QueryWrapper<UseChannel> qw = new QueryWrapper<>();
        qw.eq("ChannelEnumValue", channelEnumValue);
        if (BaseNumberUtil.gtZero(id)) {
            qw.ne("id", id);
        }
        return count(qw) > 0;
    }

    /**
     * 修改渠道信息
     *
     * @param id           主键ID
     * @param name         渠道名称
     * @param channel      对应的枚举值
     * @param desc         描述
     * @param channelType  渠道类型
     * @param mallIDList   商场ID列表（已废弃，保留兼容）
     * @param nodeIDList   组织架构节点ID列表
     * @param updateID     修改人ID
     * @param updatorName  修改人名称
     */
    public void ucModify(long id, String name, int channel,
                         String desc, int channelType, List<Long> mallIDList, List<Long> nodeIDList,
                         long updateID, String updatorName) {
        UpdateWrapper<UseChannel> uw = new UpdateWrapper<>();
        uw.eq("id", id)
                .set("Name", name)
                .set("`Desc`", desc)
                .set("ChannelEnumValue", channel)
                .set("ChannelType", channelType);
        if (mallIDList != null) {
            uw.setSql("MallIDList = CAST('" + JSON.toJSONString(mallIDList) + "' AS JSON)");
        } else {
            uw.setSql("MallIDList = NULL");
        }
        if (nodeIDList != null) {
            String nodeJson = JSON.toJSONString(nodeIDList).replace("'", "''");
            uw.setSql("NodeIDList = CAST('" + nodeJson + "' AS JSON)");
        } else {
            uw.setSql("NodeIDList = NULL");
        }
        uw.set("UpdateID", updateID)
                .set("UpdateName", updatorName)
                .set("UpdateTime", LocalDateTime.now());
        updateOne(uw);
    }

    /**
     * 获取所有投放渠道基础信息（仅 id、Name 字段，用于下拉等场景）
     *
     * @return 投放渠道列表
     */
    public List<UseChannel> getList() {
        QueryWrapper<UseChannel> qw = new QueryWrapper<>();
        qw.select("id", "Name");
        return getList(qw);
    }

    /**
     * 获取所有投放渠道（全字段）
     *
     * @return 投放渠道列表
     */
    public List<UseChannel> getAll() {
        return getList(new QueryWrapper<>());
    }

    /**
     * 获取当前可以展示的渠道（发券业务渠道）
     * 标准类型全部返回；定制类型按 MallIDList 或 NodeIDList 命中返回（兼容历史数据）
     *
     * @param mallID 商场ID
     * @return 投放渠道列表
     */
    public List<UseChannel> getListByUseBusiness(long mallID) {
        QueryWrapper<UseChannel> qw = new QueryWrapper<>();
        qw.and(w -> w
                .eq("ChannelType", ChannelType.Standard.getCode())
                .or(o -> o.eq("ChannelType", ChannelType.Custom.getCode())
                        .and(inner -> inner
                                .in("MallIDList", mallID)
                                .or()
                                .in("NodeIDList", mallID))))
                .select("id", "ChannelEnumValue", "Name");
        return getList(qw);
    }

    public List<UseChannel> getByIds(List<Long> ids) {
        QueryWrapper<UseChannel> qw = new QueryWrapper<>();
        qw.in("id", ids);
        return getList(qw);
    }
}
