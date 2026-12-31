package com.jd.mallcoo.cardvoucher.coupon.api.repository.rule;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.common.utils.TimeUtil;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.CouponInfo_CancelVerifiParam;
import com.jd.mallcoo.cardvoucher.entity.log.OperatingLog;
import com.jd.mallcoo.cardvoucher.entity.info.ThirdPartyVCode;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.enums.Log.LogType;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.Collection;
import java.util.List;

/**
 * 第三方VCode仓储
 * 对应 C#: ThirdPartyVCodeRepositoryAsync (Mc.Coupon.API.Repository)
 */
@Repository
public class ThirdPartyVCodeRepository extends ExtCardVoucherBaseRepository<ThirdPartyVCode, String> {

    private static final String TABLE_NAME = "ThirdPartyVCode";

    /**
     * 获取一个未使用的VCode
     *
     * @param cvrID   卡券模板ID
     * @return VCode记录
     */
    public ThirdPartyVCode getVCode(long cvrID) {
        UpdateWrapper<ThirdPartyVCode> uw = new UpdateWrapper<>();
        uw.eq("CVRID", cvrID)
          .eq("UseState", UseCouponState.Normal.getCode())
          .eq("State", State.Normal.getCode());
        uw.set("UseState", UseCouponState.Used.getCode())
          .set("UsageTime", LocalDateTime.now());

        QueryWrapper<ThirdPartyVCode> qw = new QueryWrapper<>();
        qw.eq("CVRID", cvrID)
          .eq("UseState", UseCouponState.Used.getCode())
          .eq("State", State.Normal.getCode());

        return findOneAndUpdate(qw, uw);
    }

    /**
     * 恢复一个使用掉的VCode[发券失败退回专用]
     *
     * @param tpvcID 第三方VCodeID
     * @return VCode记录
     */
    public ThirdPartyVCode restoreVCode(String tpvcID) {
        UpdateWrapper<ThirdPartyVCode> uw = new UpdateWrapper<>();
        uw.eq("id", tpvcID);
        uw.set("UseState", UseCouponState.Normal.getCode())
          .set("CVIID", 0L)
          .set("UsageTime", TimeUtil.getLocalDateTimeMin());

        QueryWrapper<ThirdPartyVCode> qw = new QueryWrapper<>();
        qw.eq("id", tpvcID);

        return findOneAndUpdate(qw, uw);
    }

    /**
     * 恢复一批使用掉的VCode[发券失败退回专用]
     *
     * @param cviIDList 券ID集合
     */
    public void restoreVCode(List<Long> cviIDList) {
        UpdateWrapper<ThirdPartyVCode> uw = new UpdateWrapper<>();
        uw.in("CVIID", cviIDList);
        uw.set("UseState", UseCouponState.Normal.getCode())
          .set("UsageTime", TimeUtil.getLocalDateTimeMin());

        updateMany(uw);
    }

    /**
     * VCode绑定券
     *
     * @param tpvcID 第三方券码ID
     * @param cviID  券ID
     * @return VCode记录
     */
    public ThirdPartyVCode bindCoupon(String tpvcID, long cviID) {
        UpdateWrapper<ThirdPartyVCode> uw = new UpdateWrapper<>();
        uw.eq("id", tpvcID)
          .eq("UseState", UseCouponState.Used.getCode())
          .eq("State", State.Normal.getCode());
        uw.set("CVIID", cviID);

   QueryWrapper<ThirdPartyVCode> qw = new QueryWrapper<>();
        qw.eq("id", tpvcID);

        return findOneAndUpdate(qw, uw);
    }

    /**
     * 查询VCode
     *
     * @param vCode  验证码
     * @return VCode记录
     */
    public ThirdPartyVCode getByVCode(String vCode) {
        QueryWrapper<ThirdPartyVCode> qw = new QueryWrapper<>();
        qw.eq("VCode", vCode);
        return get(qw);
    }

    /**
     * 查询VCode集合
     *
     * @param vCodeList  验证码集合
     * @return VCode列表
     */
    public List<ThirdPartyVCode> getListVCodes(Collection<String> vCodeList) {
        QueryWrapper<ThirdPartyVCode> qw = new QueryWrapper<>();
        qw.in("VCode", vCodeList);
        return getList(qw);
    }

    /**
     * 查询已使用的VCode集合
     *
     * @param vCodeList  验证码集合
     * @return VCode列表
     */
    public List<ThirdPartyVCode> getListVCodesAndUse(Collection<String> vCodeList) {
        QueryWrapper<ThirdPartyVCode> qw = new QueryWrapper<>();
        qw.in("VCode", vCodeList)
          .eq("UseState", UseCouponState.Used.getCode());
        return getList(qw);
    }

    /**
     * 查询VCode[撤销核销接口专用]
     *
     * @param params 参数列表
     * @return VCode列表
     */
    public List<ThirdPartyVCode> getVCodeList(List<CouponInfo_CancelVerifiParam> params) {
        QueryWrapper<ThirdPartyVCode> qw = new QueryWrapper<>();
        qw.and(w -> {
            for (int i = 0; i < params.size(); i++) {
                CouponInfo_CancelVerifiParam item = params.get(i);
                if (i == 0) {
                    w.and(inner -> inner.eq("VCode", item.getVCode()));
                } else {
                    w.or(inner -> inner.eq("VCode", item.getVCode()));
                }
            }
        });
        return getList(qw);
    }

    /**
     * 新增
     *
     * @param tpvc 第三方VCode实体
     * @return 是否成功
     */
    public boolean add(ThirdPartyVCode tpvc) {
        tpvc.setId(tpvc.getVCode());

        QueryWrapper<ThirdPartyVCode> checkQw = new QueryWrapper<>();
        checkQw.eq("id", tpvc.getId());
        ThirdPartyVCode result = get(checkQw);

        if (result == null) {
            insert(tpvc);
            return true;
        } else {
            if (result.getState() == State.Normal.getCode() || result.getUseState() != UseCouponState.Normal.getCode()) {
                return false;
            }

            UpdateWrapper<ThirdPartyVCode> uw = new UpdateWrapper<>();
            uw.eq("id", tpvc.getId())
              .eq("UseState", UseCouponState.Normal.getCode())
              .eq("State", State.Deleted.getCode());
            uw.set("State", State.Normal.getCode())
              .set("CVRID", tpvc.getCardVoucherRuleID())
              .set("ImportID", tpvc.getImportID())
              .set("ImportName", tpvc.getImportName())
              .set("ImportTime", tpvc.getImportTime())
              .set("RuleNo", tpvc.getRuleNo())
              .set("Type", tpvc.getType())
              .set("BatchNumber", tpvc.getBatchNumber());

            QueryWrapper<ThirdPartyVCode> qw = new QueryWrapper<>();
            qw.eq("id", tpvc.getId());

            findOneAndUpdate(qw, uw);
            return true;
        }
    }

    /**
     * 恢复删除的VCode
     *
     * @param cvrID       券模板ID
     * @param vcode       vcode
     * @param updateID    操作人ID
     * @param updateName  操作人姓名
     * @return VCode记录
     */
    public ThirdPartyVCode recoveryDeleteVCode(long cvrID, String vcode, long updateID, String updateName) {
        UpdateWrapper<ThirdPartyVCode> uw = new UpdateWrapper<>();
        uw.eq("CVRID", cvrID)
          .eq("VCode", vcode)
          .eq("UseState", UseCouponState.Normal.getCode())
          .eq("State", State.Deleted.getCode());
        uw.set("State", State.Normal.getCode());

        QueryWrapper<ThirdPartyVCode> qw = new QueryWrapper<>();
        qw.eq("CVRID", cvrID)
          .eq("VCode", vcode);

        ThirdPartyVCode data = findOneAndUpdate(qw, uw);

        String msg = String.format("把券模板ID为【%d】、VCode为【%s】的数据从删除状态改为正常状态",
                cvrID, vcode);

        // 新增日志
        OperatingLog log = new OperatingLog();
        log.setContentAfter(msg);
        log.setOperatingID(updateID);
        log.setOperatingName(updateName);
        log.setOperatingTime(LocalDateTime.now());
        log.setTableName(TABLE_NAME);
        log.setType(LogType.UpdateState.getCode());

        // 日志记录
        // operatingLogRepository.add(log);

        return data;
    }
}