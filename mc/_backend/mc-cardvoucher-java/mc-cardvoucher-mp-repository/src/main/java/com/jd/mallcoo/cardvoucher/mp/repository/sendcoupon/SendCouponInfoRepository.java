package com.jd.mallcoo.cardvoucher.mp.repository.sendcoupon;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.common.utils.BaseNumberUtil;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.SendCouponInfo;
import com.jd.mallcoo.cardvoucher.enums.Basic.ReceiveState;
import com.jd.mallcoo.cardvoucher.enums.Basic.ScanCodeState;
import com.jd.mallcoo.cardvoucher.mp.repository.log.OperatingLogRepository;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 发券信息表仓储
 * 对应 C#: SendCouponInfoRepositoryAsync (Mc.CardVoucher.MP.Repository.SendCoupon)
 */
@Repository
public class SendCouponInfoRepository extends ExtCardVoucherBaseRepository<SendCouponInfo, String> {

    /**
     * 表名
     */
    private static final String TABLE_NAME = "SendCouponInfo";

    @Autowired
    private OperatingLogRepository olRepAsync;

    /**
     * 新增
     *
     * @param sci 发券信息实体
     */
    public void add(SendCouponInfo sci) {
        insert(sci);
    }

    /**
     * 通过ID查询发券信息
     *
     * @param id 发券ID
     * @return 发券信息
     */
    public SendCouponInfo getById(String id) {
        QueryWrapper<SendCouponInfo> qw = new QueryWrapper<>();
        qw.eq("_id", id);
        return get(qw);
    }

    /**
     * 通过[微信带参二维码唯一ID]查询发券信息
     *
     * @param qrId   微信带参二维码唯一ID
     * @param mallId 商场ID
     * @return 发券信息（ID与扫描状态）
     */
    public SendCouponInfo getByQrIdAndMallId(String qrId, long mallId) {
        QueryWrapper<SendCouponInfo> qw = new QueryWrapper<>();
        qw.eq("MallID", mallId).eq("QrID", qrId)
                .select("_id", "ScanCodeState");
        return get(qw);
    }

    /**
     * 通过[创建人ID+商场ID+投放ID]查询未扫描的发券信息
     *
     * @param createId 当前登录猫管家账号的人的ID
     * @param mallId   商场ID
     * @param picmId   投放ID
     * @return 发券信息
     */
    public SendCouponInfo getByCreateIdAndMallIdAndPicmId(long createId, long mallId, long picmId) {
        QueryWrapper<SendCouponInfo> qw = new QueryWrapper<>();
        qw.eq("MallID", mallId)
                .eq("CreateID", createId)
                .eq("PICMID", picmId)
                .eq("ScanCodeState", ScanCodeState.NotScan.getCode());
        return get(qw);
    }

    /**
     * 修改扫码状态
     *
     * @param id           ID
     * @param scanCodeState 扫码状态
     */
    public void modifyScanCodeState(String id, ScanCodeState scanCodeState) {
        UpdateWrapper<SendCouponInfo> uw = new UpdateWrapper<>();
        uw.eq("_id", id).set("ScanCodeState", scanCodeState.getCode());
        updateOne(uw);
    }

    /**
     * 修改领取状态为已领取
     *
     * @param id           ID
     * @param cviId        券ID
     * @param receiveState 领取状态
     * @return 更新后的发券信息
     */
    public SendCouponInfo modifyReceiveState(String id, long cviId, ReceiveState receiveState) {
        QueryWrapper<SendCouponInfo> readQw = new QueryWrapper<>();
        readQw.eq("_id", id);

        UpdateWrapper<SendCouponInfo> uw = new UpdateWrapper<>();
        uw.eq("_id", id).set("ReceiveState", receiveState.getCode());
        if (BaseNumberUtil.gtZero(cviId)) {
            uw.set("CVIID", cviId);
        }
        return findOneAndUpdate(readQw, uw);
    }

    /**
     * 通过券ID集合获取发券信息集合
     *
     * @param idList 券ID集合
     * @return 发券信息列表
     */
    public List<SendCouponInfo> getList(List<Long> idList) {
        QueryWrapper<SendCouponInfo> qw = new QueryWrapper<>();
        qw.in("CVIID", idList);
        return getList(qw);
    }
}
