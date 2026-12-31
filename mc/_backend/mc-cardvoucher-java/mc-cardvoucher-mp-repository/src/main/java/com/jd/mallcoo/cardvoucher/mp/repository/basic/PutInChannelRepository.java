package com.jd.mallcoo.cardvoucher.mp.repository.basic;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.cardvoucher.common.utils.BaseNumberUtil;
import com.jd.mallcoo.cardvoucher.contract.common.Tuple;
import com.jd.mallcoo.cardvoucher.entity.basic.PutInChannel;
import com.jd.mallcoo.cardvoucher.enums.Basic.ChannelType;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 投放渠道仓储
 * 对应 C#: PutInChannelRepository (Mc.CardVoucher.MP.Repository.Basic)
 */
@Repository
public class PutInChannelRepository extends CardVoucherBaseRepository<PutInChannel, Long> {

    /**
     * 获取最大投放渠道编号
     * 按 id 倒序取第一条 ChannelNo 非空的记录；LIMIT 1 避免 selectOne 在多行命中时抛 TooManyResultsException
     */
    public String getMaxRuleNo() {
        QueryWrapper<PutInChannel> qw = new QueryWrapper<>();
        qw.ge("id", 0)
                .select("ChannelNo")
                .isNotNull("ChannelNo")
                .ne("ChannelNo", "")
                .orderByDesc("id")
                .last("LIMIT 1");
        PutInChannel result = get(qw);
        return result == null ? null : result.getChannelNo();
    }

    /**
     * 获取投放渠道
     *
     * @param picID 投放渠道ID
     * @return 投放渠道
     */
    public PutInChannel get(long picID) {
        QueryWrapper<PutInChannel> qw = new QueryWrapper<>();
        qw.eq("id", picID);
        return get(qw);
    }

    /**
     * 分页查询[后台]
     *
     * @param pic      投放渠道实体
     * @param pageSize 数量
     * @param pageIndex 页数
     * @return Tuple(数据列表, 总数)
     */
    public Tuple<List<PutInChannel>, Long> getPageList(PutInChannel pic, int pageSize, int pageIndex) {
        QueryWrapper<PutInChannel> countQw = new QueryWrapper<>();
        if (pic.getChannelNo() != null && !pic.getChannelNo().isEmpty()) {
            countQw.eq("ChannelNo", pic.getChannelNo());
        }
        if (pic.getName() != null && !pic.getName().isEmpty()) {
            countQw.eq("Name", pic.getName());
        }
        if (BaseNumberUtil.gtZero(pic.getState())) {
            countQw.eq("State", pic.getState());
        }
        long count = count(countQw);

        QueryWrapper<PutInChannel> qw = new QueryWrapper<>();
        if (pic.getChannelNo() != null && !pic.getChannelNo().isEmpty()) {
            qw.eq("ChannelNo", pic.getChannelNo());
        }
        if (pic.getName() != null && !pic.getName().isEmpty()) {
            qw.eq("Name", pic.getName());
        }
        if (BaseNumberUtil.gtZero(pic.getState())) {
            qw.eq("State", pic.getState());
        }
        int skip = (pageIndex - 1) * pageSize;
        qw.orderByDesc("id").last("LIMIT " + skip + ", " + pageSize);
        List<PutInChannel> dataList = getList(qw);
        return new Tuple<>(dataList, count);
    }

    /**
     * 分页查询[后台]（DTO 入参版）
     *
     * @param channelNo 渠道编号（精确匹配，可空）
     * @param name      渠道名称（精确匹配，可空）
     * @param state     状态（大于 0 时精确匹配，可空）
     * @param pageSize  每页数量
     * @param pageIndex 当前页码
     * @return Tuple(数据列表, 总数)
     */
    public Tuple<List<PutInChannel>, Long> getPageList(String channelNo, String name, Integer state,
                                                       int pageSize, int pageIndex) {
        QueryWrapper<PutInChannel> countQw = new QueryWrapper<>();
        if (channelNo != null && !channelNo.isEmpty()) {
            countQw.eq("ChannelNo", channelNo);
        }
        if (name != null && !name.isEmpty()) {
            countQw.eq("Name", name);
        }
        if (state != null && BaseNumberUtil.gtZero(state)) {
            countQw.eq("State", state);
        }
        long count = count(countQw);

        QueryWrapper<PutInChannel> qw = new QueryWrapper<>();
        if (channelNo != null && !channelNo.isEmpty()) {
            qw.eq("ChannelNo", channelNo);
        }
        if (name != null && !name.isEmpty()) {
            qw.eq("Name", name);
        }
        if (state != null && BaseNumberUtil.gtZero(state)) {
            qw.eq("State", state);
        }
        int skip = (pageIndex - 1) * pageSize;
        qw.orderByDesc("id").last("LIMIT " + skip + ", " + pageSize);
        List<PutInChannel> dataList = getList(qw);
        return new Tuple<>(dataList, count);
    }

    /**
     * 投放渠道新增
     *
     * @param pic 投放渠道
     */
    public void add(PutInChannel pic) {
        insert(pic);
    }

    /**
     * 判断渠道名称是否存在
     *
     * @param id   渠道ID
     * @param name 渠道名称
     * @return 是否存在
     */
    public boolean isNameExists(Long id, String name) {
        QueryWrapper<PutInChannel> qw = new QueryWrapper<>();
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
        QueryWrapper<PutInChannel> qw = new QueryWrapper<>();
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
     * @param channelNo    渠道编号
     * @param name         渠道名称
     * @param channel      对应的枚举值
     * @param desc         描述
     * @param channelType  渠道类型
     * @param mallIDList   商场ID列表（已废弃，保留兼容）
     * @param nodeIDList   组织架构节点ID列表
     * @param updateID     修改人ID
     * @param updatorName  修改人
     * @param state        状态
     */
    public void picModify(long id, String channelNo, String name, int channel,
                         String desc, int channelType, List<Long> mallIDList, List<Long> nodeIDList,
                         long updateID, String updatorName, int state) {
        UpdateWrapper<PutInChannel> uw = new UpdateWrapper<>();
        uw.eq("id", id)
                .set("ChannelNo", channelNo)
                .set("Name", name)
                .set("`Desc`", desc)
                .set("ChannelEnumValue", channel)
                .set("ChannelType", channelType);
        // JSON 列：用 SQL CAST 显式转型，规避驱动把字符串按 binary charset 处理导致 "Cannot create a JSON"
        // List<Long> 的 JSON 仅含数字/[]/,，无单引号，setSql 拼接安全
        if (mallIDList != null) {
            uw.setSql("MallIDList = CAST('" + JSON.toJSONString(mallIDList) + "' AS JSON)");
        }
        if (nodeIDList != null) {
            String nodeJson = JSON.toJSONString(nodeIDList).replace("'", "''");
            uw.setSql("NodeIDList = CAST('" + nodeJson + "' AS JSON)");
        }
        uw.set("UpdateID", updateID)
                .set("UpdateName", updatorName)
                .set("State", state)
                .set("UpdateTime", LocalDateTime.now());
        updateOne(uw);
    }

    /**
     * 禁用渠道
     *
     * @param id    渠道ID
     * @param state 状态
     * @param uid   修改人ID
     * @param uname 修改人名称
     */
    public void disablePic(long id, int state, long uid, String uname) {
        UpdateWrapper<PutInChannel> uw = new UpdateWrapper<>();
        uw.eq("id", id)
                .set("State", state)
                .set("UpdateID", uid)
                .set("UpdateName", uname)
                .set("UpdateTime", LocalDateTime.now());
        updateOne(uw);
    }

    /**
     * 获取所有可用的投放渠道基础信息
     *
     * @return 投放渠道列表
     */
    public List<PutInChannel> getList() {
        QueryWrapper<PutInChannel> qw = new QueryWrapper<>();
        qw.eq("State", State.Normal.getCode()).select("id", "Name");
        return getList(qw);
    }

    /**
     * 获取当前可以展示的渠道（发券业务渠道）
     * 标准类型全部返回；定制类型按 MallIDList 或 NodeIDList 命中返回（兼容历史数据）
     *
     * @param mallID 商场ID
     * @return 投放渠道列表
     */
    public List<PutInChannel> getListBySendBusiness(long mallID) {
        QueryWrapper<PutInChannel> qw = new QueryWrapper<>();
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

    public List<PutInChannel> getByIds(List<Long> ids) {
        QueryWrapper<PutInChannel> qw = new QueryWrapper<>();
        qw.in("id", ids);
        return getList(qw);
    }
}
