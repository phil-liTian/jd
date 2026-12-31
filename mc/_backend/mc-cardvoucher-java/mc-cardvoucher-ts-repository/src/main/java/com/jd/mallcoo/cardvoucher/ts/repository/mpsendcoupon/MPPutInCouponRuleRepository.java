package com.jd.mallcoo.cardvoucher.ts.repository.mpsendcoupon;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.entity.log.OperatingLog;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInCouponRule;
import com.jd.mallcoo.cardvoucher.enums.Log.LogType;
import com.jd.mallcoo.cardvoucher.enums.SendCoupon.MPPutInState;
import com.jd.mallcoo.cardvoucher.repository.mongo.CardVoucherBaseRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.log.OperatingLogRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 后台发券任务表 - 异步仓储
 * 对应 C#: MPPutInCouponRuleRepositoryAsync
 */
@Repository
public class MPPutInCouponRuleRepository extends CardVoucherBaseRepository<MPPutInCouponRule, Long> {

    private static final String TABLE_NAME = "MPPutInCouponRule";

    private final OperatingLogRepository operatingLogRepository;

    public MPPutInCouponRuleRepository(OperatingLogRepository operatingLogRepository) {
        this.operatingLogRepository = operatingLogRepository;
    }

    /**
     * 根据ID获取对应实体
     *
     * @param id 主键
     * @return 实体
     */
    public MPPutInCouponRule getById(long id) {
        QueryWrapper<MPPutInCouponRule> qw = new QueryWrapper<>();
        qw.eq("id", id);
        return get(qw);
    }

    /**
     * 根据一批ID获取对应的标题信息
     *
     * @param ids ID集合
     * @return 实体列表
     */
    public List<MPPutInCouponRule> getListByIds(List<Long> ids) {
        QueryWrapper<MPPutInCouponRule> qw = new QueryWrapper<>();
        qw.in("id", ids);
        qw.select("id", "Title", "PutInTimeEnd");
        return getList(qw);
    }

    /**
     * 更新发券结果
     *
     * @param id           后台发券模板任务主键ID
     * @param successCount 发放成功的数量
     * @param failCount    发放失败的数量
     * @return 更新后的实体
     */
    public MPPutInCouponRule updateSend(long id, int successCount, int failCount) {
        QueryWrapper<MPPutInCouponRule> qw = new QueryWrapper<>();
        qw.eq("id", id);

        UpdateWrapper<MPPutInCouponRule> uw = new UpdateWrapper<>();
        uw.eq("id", id)
                .setSql("SuccessCount = SuccessCount + " + successCount)
                .setSql("FailCount = FailCount + " + failCount);

        MPPutInCouponRule mppicr = findOneAndUpdate(qw, uw);

        return updateSendState(mppicr);
    }

    /**
     * 更新后台发券模板任务的最终发放状态
     *
     * @param mppicr 后台发券模板任务实体
     * @return 更新后的实体
     */
    private MPPutInCouponRule updateSendState(MPPutInCouponRule mppicr) {
        if (mppicr == null) {
            return null;
        }

        int totalCount = mppicr.getExceptionCount() + mppicr.getFailCount() + mppicr.getSuccessCount();
        if (totalCount >= mppicr.getSumSendCount()) {
            MPPutInState putInState = getPutInState(mppicr);

            QueryWrapper<MPPutInCouponRule> qw = new QueryWrapper<>();
            qw.eq("id", mppicr.getId());

            UpdateWrapper<MPPutInCouponRule> uw = new UpdateWrapper<>();
            uw.eq("id", mppicr.getId())
                    .set("PutInTimeEnd", LocalDateTime.now())
                    .set("PutInState", putInState.getCode());

            return findOneAndUpdate(qw, uw);
        } else {
            return mppicr;
        }
    }

    /**
     * 获取后台发券任务的投放状态
     *
     * @param mppicr 后台发券模板任务实体
     * @return 投放状态
     */
    private MPPutInState getPutInState(MPPutInCouponRule mppicr) {
        if (mppicr.getSuccessCount() == 0) {
            return MPPutInState.AllFail;
        } else if (mppicr.getExceptionCount() > 0 || mppicr.getFailCount() > 0) {
            return MPPutInState.PartSuccess;
        }
        return MPPutInState.Success;
    }

    /**
     * 获取一个待执行的后台发券任务
     *
     * @return 实体
     */
    public MPPutInCouponRule findAndUpdate() {
        QueryWrapper<MPPutInCouponRule> qw = new QueryWrapper<>();
        qw.eq("PutInState", MPPutInState.HaveInHand.getCode()).last("LIMIT 1");

        UpdateWrapper<MPPutInCouponRule> uw = new UpdateWrapper<>();
        uw.eq("PutInState", MPPutInState.Queue.getCode())
                .set("PutInState", MPPutInState.HaveInHand.getCode());
        return findOneAndUpdate(qw, uw);
    }

    /**
     * 记录总的需要发放的券数量
     *
     * @param mppicrId     后台发券模板ID
     * @param sumSendCount 总的需要发放的券数量
     */
    public void recordSumSendCount(long mppicrId, int sumSendCount) {
        UpdateWrapper<MPPutInCouponRule> uw = new UpdateWrapper<>();
        uw.eq("id", mppicrId).set("SumSendCount", sumSendCount);
        updateOne(uw);
    }

    /**
     * 更新投放失败的数量
     *
     * @param mppicrId   后台发券模板ID
     * @param errorCount 失败数量
     * @return 更新后的实体
     */
    public MPPutInCouponRule updateFailCount(long mppicrId, int errorCount) {
        QueryWrapper<MPPutInCouponRule> qw = new QueryWrapper<>();
        qw.eq("id", mppicrId);

        UpdateWrapper<MPPutInCouponRule> uw = new UpdateWrapper<>();
        uw.eq("id", mppicrId)
                .setSql("FailCount = FailCount + " + errorCount);
        return findOneAndUpdate(qw, uw);
    }

    /**
     * 更新投放异常数据数量
     *
     * @param mppicrId 后台发券模板ID
     * @param count    异常数据数量
     * @return 更新后的实体
     */
    public MPPutInCouponRule updateExceptionCount(long mppicrId, int count) {
        QueryWrapper<MPPutInCouponRule> qw = new QueryWrapper<>();
        qw.eq("id", mppicrId);

        UpdateWrapper<MPPutInCouponRule> uw = new UpdateWrapper<>();
        uw.eq("id", mppicrId)
                .setSql("ExceptionCount = ExceptionCount + " + count);
        return findOneAndUpdate(qw, uw);
    }

    /**
     * 更新投放结束时间与状态
     *
     * @param mppicrId   后台发券模板ID
     * @param putInState 投放状态
     * @return 更新后的实体
     */
    public MPPutInCouponRule updatePutInStopInfo(long mppicrId, MPPutInState putInState) {
        QueryWrapper<MPPutInCouponRule> qw = new QueryWrapper<>();
        qw.eq("id", mppicrId);

        UpdateWrapper<MPPutInCouponRule> uw = new UpdateWrapper<>();
        uw.eq("id", mppicrId)
                .eq("PutInState", MPPutInState.HaveInHand.getCode())
                .set("PutInTimeEnd", LocalDateTime.now())
                .set("PutInState", putInState.getCode());
        return findOneAndUpdate(qw, uw);
    }

    /**
     * 修改后台发券状态
     *
     * @param mppicrId   后台发券模板ID
     * @param putInState 后台发券状态
     * @param updateId   最后修改人ID
     * @param updateName 最后修改人姓名
     * @param mallId     商场ID
     * @return 更新后的实体
     */
    public MPPutInCouponRule updatePutInState(long mppicrId, MPPutInState putInState,
                                               long updateId, String updateName, long mallId) {
        UpdateWrapper<MPPutInCouponRule> uw = new UpdateWrapper<>();
        uw.set("PutInState", putInState.getCode())
                .set("UpdateID", updateId)
                .set("UpdateName", updateName)
                .set("UpdateTime", LocalDateTime.now());

        switch (putInState) {
            case HaveInHand:
                uw.set("PutInTimeBegin", LocalDateTime.now());
                uw.eq("id", mppicrId).eq("PutInState", MPPutInState.Queue.getCode());
                break;
            case Queue:
                uw.eq("id", mppicrId).eq("PutInState", MPPutInState.Ready.getCode());
                break;
            case Lock:
                uw.eq("id", mppicrId).eq("PutInState", MPPutInState.Ready.getCode());
                break;
            case Ready:
                uw.eq("id", mppicrId)
                        .and(w -> w.eq("PutInState", MPPutInState.Lock.getCode())
                                .or().eq("PutInState", MPPutInState.ThirdMPLoading.getCode()));
                break;
            case AllFail:
            case PartSuccess:
            case Success:
                uw.eq("id", mppicrId).eq("PutInState", MPPutInState.HaveInHand.getCode());
                break;
            case ThirdMPWaitLoad:
                uw.eq("id", mppicrId).eq("PutInState", MPPutInState.Lock.getCode());
                break;
            case ThirdMPLoading:
                uw.eq("id", mppicrId).eq("PutInState", MPPutInState.ThirdMPWaitLoad.getCode());
                break;
            case ThirdMPFail:
                uw.eq("id", mppicrId).eq("PutInState", MPPutInState.ThirdMPLoading.getCode());
                break;
        }

        QueryWrapper<MPPutInCouponRule> qw = new QueryWrapper<>();
        qw.eq("id", mppicrId);

        MPPutInCouponRule result = findOneAndUpdate(qw, uw);

        String contentAfter = String.format("后台发券模板ID为【%d】的数据，把投放状态更新为【%d(%s)】",
                mppicrId, putInState.getCode(), putInState.getDesc());

        if (result == null || result.getPutInState() != putInState.getCode() ) {
            OperatingLog log = new OperatingLog();
            log.setContentAfter(contentAfter + "失败");
            log.setMallID(mallId);
            log.setOperatingID(updateId);
            log.setOperatingName(updateName);
            log.setOperatingTime(LocalDateTime.now());
            log.setTableName(TABLE_NAME);
            log.setType(LogType.UpdateState.getCode());
            operatingLogRepository.insert(log);

            return result;
        } else {
            OperatingLog log = new OperatingLog();
            log.setContentAfter(contentAfter + "成功");
            log.setMallID(result.getMallID());
            log.setOperatingID(updateId);
            log.setOperatingName(updateName);
            log.setOperatingTime(LocalDateTime.now());
            log.setTableName(TABLE_NAME);
            log.setType(LogType.UpdateState.getCode());
            operatingLogRepository.insert(log);

            return result;
        }
    }
}
