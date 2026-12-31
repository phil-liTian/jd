package com.jd.mallcoo.cardvoucher.coupon.api.repository.putin;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.basic.PutInChannel;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.enums.Basic.ChannelType;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 投放渠道仓储
 * 对应 C#: PutInChannelRepositoryAsync (Mc.CardVoucher.MP.Repository.Basic)
 */
@Repository
public class PutInChannelRepository extends CardVoucherBaseRepository<PutInChannel, Long> {

    /**
     * 获取最大投放渠道编号
     *
     * @return 最大渠道编号
     */
    public String getMaxRuleNo() {
        QueryWrapper<PutInChannel> qw = new QueryWrapper<>();
        qw.ge("id", 0)
                .select("ChannelNo")
                .isNotNull("ChannelNo")
                .ne("ChannelNo", "")
                .orderByDesc("id");
        qw.last("LIMIT 1");

        PutInChannel pic = get(qw);
        return pic == null ? null : pic.getChannelNo();
    }

    /**
     * 获取投放渠道
     *
     * @param picID 投放渠道ID
     * @return 投放渠道
     */
    public PutInChannel getByID(long picID) {
      QueryWrapper<PutInChannel> qw = new QueryWrapper<>();
        qw.eq("id", picID);
        return get(qw);
    }

    /**
     * 根据业务渠道枚举值(ChannelEnumValue)获取投放渠道
     *
     * @param channelEnumValue 业务渠道枚举值(CouponChangeChannelV2)
     * @return 投放渠道（取匹配的第一条）
     */
    public PutInChannel getByChannelEnumValue(int channelEnumValue) {
        QueryWrapper<PutInChannel> qw = new QueryWrapper<>();
        qw.eq("ChannelEnumValue", channelEnumValue);
        qw.orderByAsc("id");
        qw.last("LIMIT 1");
        return get(qw);
    }

    /**
     * 分页查询[后台]
     *
     * @param pic      投放渠道实体
     * @param pageSize 数量
     * @param pageIndex 页数
     * @return Tuple(列表, 总数)
     */
    public Tuple getPageList(PutInChannel pic, int pageSize, int pageIndex) {
        // 取得查询条件
        QueryWrapper<PutInChannel> qw = getSelectWhere(pic);

        // 查询当前条件下数据的数量
        long count = count(qw);

        // 跳过的数量
        int skip = (pageIndex - 1) * pageSize;

        QueryWrapper<PutInChannel> listQw = getSelectWhere(pic);
        listQw.orderByDesc("id");
        listQw.last("LIMIT " + skip + "," + pageSize);

        List<PutInChannel> dataList = getList(listQw);

        return new Tuple(dataList, count);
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
     * 获取查询条件
     *
     * @param pic 投放渠道实体
     * @return 查询条件
     */
    private QueryWrapper<PutInChannel> getSelectWhere(PutInChannel pic) {
        QueryWrapper<PutInChannel> qw = new QueryWrapper<>();

        if (pic.getChannelNo() != null && !pic.getChannelNo().isEmpty()) {
            qw.eq("ChannelNo", pic.getChannelNo());
        }

        if (pic.getName() != null && !pic.getName().isEmpty()) {
            qw.eq("Name", pic.getName());
        }

        if (pic.getState() > 0) {
            qw.eq("State", pic.getState());
        }

        return qw;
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

        if (id != null && id > 0) {
            qw.ne("id", id);
        }

        return get(qw) != null;
    }

    /**
     * 修改渠道信息
     */
    public void picModify(long id, String channelNo, String name, CouponChangeChannelV2 channel,
                          String desc, ChannelType channelType, List<Long> mallIDList,
                          long updateID, String updatorName, State state) {
        QueryWrapper<PutInChannel> readQw = new QueryWrapper<>();
        readQw.eq("id", id);
        UpdateWrapper<PutInChannel> uw = new UpdateWrapper<>();
        uw.eq("id", id)
                .set("ChannelNo", channelNo)
                .set("Name", name)
                .set("`Desc`", desc)
                .set("ChannelEnumValue", channel)
                .set("ChannelType", channelType)
                .set("MallIDList", mallIDList)
                .set("UpdateID", updateID)
                .set("UpdateName", updatorName)
                .set("State", state)
                .set("UpdateTime", LocalDateTime.now());

        findOneAndUpdate(readQw, uw);
    }

    /**
     * 禁用/启用渠道
     */
    public void disablePic(long id, State state, long uid, String uname) {
        QueryWrapper<PutInChannel> readQw = new QueryWrapper<>();
        readQw.eq("id", id);
        UpdateWrapper<PutInChannel> uw = new UpdateWrapper<>();
        uw.eq("id", id)
                .set("State", state)
                .set("UpdateID", uid)
                .set("UpdateName", uname)
                .set("UpdateTime", LocalDateTime.now());

        findOneAndUpdate(readQw, uw);
    }

    /**
     * 获取所有可用的投放渠道基础信息
     */
    public List<PutInChannel> getList() {
        QueryWrapper<PutInChannel> qw = new QueryWrapper<>();
        qw.eq("State", State.Normal.getCode());
        qw.select("id", "ChannelEnumValue");
        return getList(qw);
    }

    /**
     * 获取当前可以展示的渠道（发券业务渠道）
     */
    public List<PutInChannel> getListBySendBusiness(long mallID) {
        QueryWrapper<PutInChannel> qw = new QueryWrapper<>();
        qw.and(w -> w
                .eq("ChannelType", ChannelType.Standard.getCode())
                .or(ow -> ow.eq("ChannelType", ChannelType.Custom.getCode()).in("MallIDList", mallID))
        );
        qw.select("id", "ChannelEnumValue", "Name");

        return getList(qw);
    }

    /**
     * 简单Tuple实现
     */
    public static class Tuple {
        private final List<PutInChannel> list;
        private final long count;

        public Tuple(List<PutInChannel> list, long count) {
            this.list = list;
            this.count = count;
        }

        public List<PutInChannel> getList() {
            return list;
        }

        public long getCount() {
            return count;
        }
    }
}