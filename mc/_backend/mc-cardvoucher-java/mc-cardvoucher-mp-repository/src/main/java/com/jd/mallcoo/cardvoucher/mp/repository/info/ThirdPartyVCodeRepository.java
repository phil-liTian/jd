package com.jd.mallcoo.cardvoucher.mp.repository.info;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.common.utils.BaseNumberUtil;
import com.jd.mallcoo.cardvoucher.common.utils.TimeUtil;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.contract.common.Tuple;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.ThirdPartyVCodeListRequest;
import com.jd.mallcoo.cardvoucher.contract.import_.VCode;
import com.jd.mallcoo.cardvoucher.entity.info.ThirdPartyVCode;
import com.jd.mallcoo.cardvoucher.entity.log.OperatingLog;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.enums.Log.LogType;
import com.jd.mallcoo.cardvoucher.mp.repository.log.OperatingLogRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.mapper.ThirdPartyVCodeV2SqlMapper;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 第三方VCode仓储
 * 对应 C#: ThirdPartyVCodeRepositoryAsync (Mc.CardVoucher.MP.Repository.Info)
 */
@Repository
public class ThirdPartyVCodeRepository extends ExtCardVoucherBaseRepository<ThirdPartyVCode, String> {

    private static final String TABLE_NAME = "ThirdPartyVCode";

    @Autowired
    private OperatingLogRepository operatingLogRepository;

    @Autowired
    private ThirdPartyVCodeV2SqlMapper v2SqlMapper;

    /**
     * 分页查询（V2，DTO 入参）
     *
     * @param req       查询条件
     * @param pageSize  数量
     * @param pageIndex 页数
     * @return 数据列表
     */
    public List<ThirdPartyVCode> getPageList(ThirdPartyVCodeListRequest req, int pageSize, int pageIndex) {
        int offset = (pageIndex - 1) * pageSize;
        return v2SqlMapper.selectThirdPartyVCodePageList(req, offset, pageSize);
    }

    /**
     * 查询总数（V2，DTO 入参）
     *
     * @param req 查询条件
     * @return 总数
     */
    public long getCount(ThirdPartyVCodeListRequest req) {
        return v2SqlMapper.countThirdPartyVCodeList(req);
    }

    /**
     * 分页查询
     *
     * @param tpvc            第三方VCode实体
     * @param createTimeBegin 创建时间[开始]
     * @param createTimeEnd   创建时间[结束]
     * @param pageSize        数量
     * @param pageIndex       页数
     * @return Tuple(数据列表, 总数)
     */
    public Tuple getPageList(ThirdPartyVCode tpvc, LocalDateTime createTimeBegin, LocalDateTime createTimeEnd,
                             int pageSize, int pageIndex) {
        QueryWrapper<ThirdPartyVCode> countQw = getSelectWhere(tpvc, createTimeBegin, createTimeEnd);
        long count = count(countQw);

        QueryWrapper<ThirdPartyVCode> qw = getSelectWhere(tpvc, createTimeBegin, createTimeEnd);
        int skip = (pageIndex - 1) * pageSize;
        qw.orderByDesc("ImportTime");
        qw.last("LIMIT " + skip + ", " + pageSize);
        List<ThirdPartyVCode> dataList = getList(qw);
        return new Tuple(dataList, count);
    }

    /**
     * 查询VCode是否已经存在
     *
     * @param vcodeList 第三方验证码集合
     * @param mallID    商场ID
     * @param cvrid     卡券模板ID
     * @return 第三方VCode列表
     */
    public List<ThirdPartyVCode> getList(List<VCode> vcodeList, long mallID, long cvrid) {
        QueryWrapper<ThirdPartyVCode> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID).eq("CVRID", cvrid);
        if (vcodeList != null && !vcodeList.isEmpty()) {
            List<String> codes = new java.util.ArrayList<>();
            for (VCode item : vcodeList) {
                codes.add(item.getCode());
            }
            qw.in("VCode", codes);
        }
        return getList(qw);
    }

    /**
     * 获取查询条件
     *
     * @param tpvc            第三方VCode实体
     * @param createTimeBegin 创建时间[开始]
     * @param createTimeEnd   创建时间[结束]
     * @return 查询条件
     */
    private QueryWrapper<ThirdPartyVCode> getSelectWhere(ThirdPartyVCode tpvc, LocalDateTime createTimeBegin, LocalDateTime createTimeEnd) {
        QueryWrapper<ThirdPartyVCode> qw = new QueryWrapper<>();
        if (BaseNumberUtil.gtZero(tpvc.getMallID())) {
            qw.eq("MallID", tpvc.getMallID());
        }

        if (BaseNumberUtil.gtZero(tpvc.getCardVoucherInfoID())) {
            qw.eq("CVIID", tpvc.getCardVoucherInfoID());
        }
        if (BaseNumberUtil.gtZero(tpvc.getCardVoucherRuleID())) {
            qw.eq("CVRID", tpvc.getCardVoucherRuleID());
        }
        if (tpvc.getRuleNo() != null && !tpvc.getRuleNo().isEmpty()) {
            qw.eq("RuleNo", tpvc.getRuleNo());
        }
        if (BaseNumberUtil.gtZero(tpvc.getType())) {
            qw.eq("Type", tpvc.getType());
        }
        if (BaseNumberUtil.gtZero(tpvc.getUseState())) {
            qw.eq("UseState", tpvc.getUseState());
        }
        if (tpvc.getVCode() != null && !tpvc.getVCode().isEmpty()) {
            qw.eq("VCode", tpvc.getVCode());
        }
        boolean hasCreateTimeBegin = createTimeBegin != null && createTimeBegin.isAfter(TimeUtil.getLocalDateTimeMin());
        boolean hasCreateTimeEnd = createTimeEnd != null && createTimeEnd.isAfter(TimeUtil.getLocalDateTimeMin());
        if (hasCreateTimeBegin && hasCreateTimeEnd && !createTimeEnd.isBefore(createTimeBegin)) {
            qw.ge("ImportTime", createTimeBegin).le("ImportTime", createTimeEnd);
        } else if (hasCreateTimeBegin) {
            qw.ge("ImportTime", createTimeBegin);
        } else if (hasCreateTimeEnd) {
            qw.le("ImportTime", createTimeEnd);
        }
        if (tpvc.getBatchNumber() != null && !tpvc.getBatchNumber().isEmpty()) {
            qw.ge("BatchNumber", tpvc.getBatchNumber());
        }
        if (BaseNumberUtil.gtZero(tpvc.getState())) {
            qw.eq("State", tpvc.getState());
        }

        return qw;
    }

    /**
     * 逻辑删除
     *
     * @param cvrID      券模板ID
     * @param vcode      验证码
     * @param updateID   修改人ID
     * @param updateName 修改人姓名
     * @param mallID     商场ID
     * @return 第三方VCode
     */
    public ThirdPartyVCode logicalDelete(long cvrID, String vcode, long updateID, String updateName, long mallID) {
        if (vcode == null || vcode.isEmpty() || !BaseNumberUtil.gtZero(cvrID) || !BaseNumberUtil.gtZero(mallID)) {
            return null;
        }
        QueryWrapper<ThirdPartyVCode> readQw = new QueryWrapper<>();
        readQw.eq("MallID", mallID).eq("CVRID", cvrID).eq("VCode", vcode)
                .eq("UseState", UseCouponState.Normal.getCode()).eq("State", State.Normal.getCode());

        UpdateWrapper<ThirdPartyVCode> uw = new UpdateWrapper<>();
        uw.eq("MallID", mallID).eq("CVRID", cvrID).eq("VCode", vcode)
                .eq("UseState", UseCouponState.Normal.getCode()).eq("State", State.Normal.getCode())
                .set("State", State.Deleted.getCode());
        ThirdPartyVCode data = findOneAndUpdate(readQw, uw);
        String msg = String.format("把券模板ID为【%d】、VCode为【%s】、MallID为【%d】的数据状态改为删除", cvrID, vcode, mallID);
        OperatingLog log = new OperatingLog();
        log.setContentAfter(msg);
        log.setMallID(mallID);
        log.setOperatingID(updateID);
        log.setOperatingName(updateName);
        log.setOperatingTime(LocalDateTime.now());
        log.setTableName(TABLE_NAME);
        log.setType(LogType.UpdateState.getCode());
        operatingLogRepository.insert(log);
        return data;
    }

    /**
     * 按 CVRID 分页查询未使用的第三方券码（忽略 MallID）
     */
    public Tuple getUnusedPageList(long cvrID, int pageSize, int pageIndex) {
        QueryWrapper<ThirdPartyVCode> countQw = new QueryWrapper<>();
        countQw.eq("CVRID", cvrID)
                .eq("State", State.Normal.getCode())
                .eq("UseState", UseCouponState.Normal.getCode());
        long count = count(countQw);

        QueryWrapper<ThirdPartyVCode> qw = new QueryWrapper<>();
        qw.eq("CVRID", cvrID)
                .eq("State", State.Normal.getCode())
                .eq("UseState", UseCouponState.Normal.getCode())
                .orderByDesc("ImportTime");
        int skip = (pageIndex - 1) * pageSize;
        qw.last("LIMIT " + skip + ", " + pageSize);
        List<ThirdPartyVCode> dataList = getList(qw);
        return new Tuple(dataList, count);
    }

    /**
     * 按 CVRID + VCode 逻辑删除（忽略 MallID，供 V2 使用）
     */
    public ThirdPartyVCode logicalDeleteByCvrIdAndVCode(long cvrID, String vcode,
                                                       long updateID, String updateName) {
        if (vcode == null || vcode.isEmpty() || !BaseNumberUtil.gtZero(cvrID)) {
            return null;
        }
        QueryWrapper<ThirdPartyVCode> readQw = new QueryWrapper<>();
        readQw.eq("CVRID", cvrID).eq("VCode", vcode)
                .eq("UseState", UseCouponState.Normal.getCode())
                .eq("State", State.Normal.getCode());

        UpdateWrapper<ThirdPartyVCode> uw = new UpdateWrapper<>();
        uw.eq("CVRID", cvrID).eq("VCode", vcode)
                .eq("UseState", UseCouponState.Normal.getCode())
                .eq("State", State.Normal.getCode())
                .set("State", State.Deleted.getCode());
        ThirdPartyVCode data = findOneAndUpdate(readQw, uw);
        String msg = String.format("把券模板ID为【%d】、VCode为【%s】的数据状态改为删除(V2)", cvrID, vcode);
        OperatingLog log = new OperatingLog();
        log.setContentAfter(msg);
        log.setOperatingID(updateID);
        log.setOperatingName(updateName);
        log.setOperatingTime(LocalDateTime.now());
        log.setTableName(TABLE_NAME);
        log.setType(LogType.UpdateState.getCode());
        operatingLogRepository.insert(log);
        return data;
    }

    /**
     * 逻辑删除（批量）
     *
     * @param cvrID      券模板ID
     * @param updateID   修改人ID
     * @param updateName 修改人姓名
     * @param mallID     商场ID
     * @return 是否成功
     */
    public boolean logicalDelete(long cvrID, long updateID, String updateName, long mallID) {
        if (!BaseNumberUtil.gtZero(cvrID) || !BaseNumberUtil.gtZero(mallID)) {
            return false;
        }
        UpdateWrapper<ThirdPartyVCode> uw = new UpdateWrapper<>();
        uw.eq("MallID", mallID).eq("CVRID", cvrID)
                .eq("UseState", UseCouponState.Normal.getCode()).eq("State", State.Normal.getCode())
                .set("State", State.Deleted.getCode());
        updateMany(uw);
        String msg = String.format("把券模板ID为【%d】、MallID为【%d】的数据状态改为删除", cvrID, mallID);
        OperatingLog log = new OperatingLog();
        log.setContentAfter(msg);
        log.setMallID(mallID);
        log.setOperatingID(updateID);
        log.setOperatingName(updateName);
        log.setOperatingTime(LocalDateTime.now());
        log.setTableName(TABLE_NAME);
        log.setType(LogType.UpdateState.getCode());
        operatingLogRepository.insert(log);
        return true;
    }

    /**
     * 批量新增
     *
     * @param tpvcList 第三方VCode列表
     */
    /*public void addList(List<ThirdPartyVCode> tpvcList) {
        insertBatch(tpvcList);
        if (tpvcList != null && !tpvcList.isEmpty()) {
            ThirdPartyVCode first = tpvcList.get(0);
            OperatingLog log = new OperatingLog();
            log.setContentAfter(tpvcList);
            log.setMallID(first.getMallID());
            log.setOperatingID(first.getImportID());
            log.setOperatingName(first.getImportName());
            log.setOperatingTime(first.getImportTime());
            log.setTableName(TABLE_NAME);
            log.setType(LogType.Import.getCode());
            operatingLogRepository.insert(log);
        }
    }*/

    /**
     * 新增
     *
     * @param tpvc 第三方VCode实体
     */
    /*public void add(ThirdPartyVCode tpvc) {
        tpvc.setId(tpvc.getMallID() + tpvc.getVCode());
        QueryWrapper<ThirdPartyVCode> qw = new QueryWrapper<>();
        qw.eq("_id", tpvc.getId());
        ThirdPartyVCode result = get(qw);
        if (result == null) {
            insert(tpvc);
            OperatingLog log = new OperatingLog();
            log.setContentAfter(tpvc);
            log.setMallID(tpvc.getMallID());
            log.setOperatingID(tpvc.getImportID());
            log.setOperatingName(tpvc.getImportName());
            log.setOperatingTime(tpvc.getImportTime());
            log.setTableName(TABLE_NAME);
            log.setType(LogType.Import.getCode());
            operatingLogRepository.insert(log);
        } else {
            if (result.getState() == State.Normal.getCode() || result.getUseState() != UseCouponState.Normal.getCode()) {
                throw new DataExistException("数据已经存在");
            } else {
                QueryWrapper<ThirdPartyVCode> readQw = new QueryWrapper<>();
                readQw.eq("_id", tpvc.getId())
                        .eq("UseState", UseCouponState.Normal.getCode())
                        .eq("State", State.Deleted.getCode());

                UpdateWrapper<ThirdPartyVCode> uw = new UpdateWrapper<>();
                uw.eq("_id", tpvc.getId())
                        .eq("UseState", UseCouponState.Normal.getCode())
                        .eq("State", State.Deleted.getCode())
                        .set("State", State.Normal.getCode())
                        .set("CVRID", tpvc.getCardVoucherRuleID())
                        .set("ImportID", tpvc.getImportID())
                        .set("ImportName", tpvc.getImportName())
                        .set("ImportTime", tpvc.getImportTime())
                        .set("RuleNo", tpvc.getRuleNo())
                        .set("Type", tpvc.getType())
                        .set("BatchNumber", tpvc.getBatchNumber());
                ThirdPartyVCode updateResult = findOneAndUpdate(readQw, uw);
                OperatingLog log = new OperatingLog();
                log.setContentAfter(updateResult);
                log.setContentBefore(result);
                log.setMallID(tpvc.getMallID());
                log.setOperatingID(tpvc.getImportID());
                log.setOperatingName(tpvc.getImportName());
                log.setOperatingTime(LocalDateTime.now());
                log.setTableName(TABLE_NAME);
                log.setType(LogType.ImportDeleteRecovery.getCode());
                operatingLogRepository.insert(log);
            }
        }
    }*/

    /**
     * 通过批次编号查询本批次导入的数据
     *
     * @param batchNumber 批次编号
     * @return 第三方VCode列表
     */
    public List<ThirdPartyVCode> getByBatchNumber(String batchNumber) {
        QueryWrapper<ThirdPartyVCode> qw = new QueryWrapper<>();
        qw.eq("BatchNumber", batchNumber).select("VCode");
        return getList(qw);
    }

    /**
     * 把使用状态改为已使用
     *
     * @param cviID    卡券ID
     * @param mallID   商场ID
     * @param userID   用户ID
     * @param userName 用户姓名
     * @return 第三方VCode
     */
    public ThirdPartyVCode updateUseState(long cviID, long mallID, long userID, String userName) {
        LocalDateTime time = LocalDateTime.now();
        QueryWrapper<ThirdPartyVCode> readQw = new QueryWrapper<>();
        readQw.eq("CVIID", cviID)
                .eq("UseState", UseCouponState.Normal.getCode())
                .eq("State", State.Normal.getCode());

        UpdateWrapper<ThirdPartyVCode> uw = new UpdateWrapper<>();
        uw.eq("CVIID", cviID)
                .eq("UseState", UseCouponState.Normal.getCode())
                .eq("State", State.Normal.getCode())
                .set("UseState", UseCouponState.Used.getCode())
                .set("UsageTime", time);
        ThirdPartyVCode data = findOneAndUpdate(readQw, uw);
        OperatingLog log = new OperatingLog();
        log.setContentAfter("把卡券ID为【" + cviID + "】的数据状态改为已使用");
        log.setMallID(mallID);
        log.setOperatingID(userID);
        log.setOperatingName(userName);
        log.setOperatingTime(time);
        log.setTableName(TABLE_NAME);
        log.setType(LogType.UpdateState.getCode());
        operatingLogRepository.insert(log);
        return data;
    }

    /**
     * 恢复删除的VCode
     *
     * @param cvrID      券模板ID
     * @param mallID     商场ID
     * @param vcode      vcode
     * @param updateID   操作人ID
     * @param updateName 操作人姓名
     * @return 第三方VCode
     */
    public ThirdPartyVCode recoveryDeleteVCode(long cvrID, long mallID, String vcode, long updateID, String updateName) {
        QueryWrapper<ThirdPartyVCode> readQw = new QueryWrapper<>();
        readQw.eq("MallID", mallID).eq("CVRID", cvrID).eq("VCode", vcode)
                .eq("UseState", UseCouponState.Normal.getCode()).eq("State", State.Deleted.getCode());

        UpdateWrapper<ThirdPartyVCode> uw = new UpdateWrapper<>();
        uw.eq("MallID", mallID).eq("CVRID", cvrID).eq("VCode", vcode)
                .eq("UseState", UseCouponState.Normal.getCode()).eq("State", State.Deleted.getCode())
                .set("State", State.Normal.getCode());
        ThirdPartyVCode data = findOneAndUpdate(readQw, uw);
        String msg = String.format("把券模板ID为【%d】、VCode为【%s】、MallID为【%d】的数据从删除状态改为正常状态", cvrID, vcode, mallID);
        OperatingLog log = new OperatingLog();
        log.setContentAfter(msg);
        log.setMallID(mallID);
        log.setOperatingID(updateID);
        log.setOperatingName(updateName);
        log.setOperatingTime(LocalDateTime.now());
        log.setTableName(TABLE_NAME);
        log.setType(LogType.UpdateState.getCode());
        operatingLogRepository.insert(log);
        return data;
    }

    /**
     * 获取一个未使用的VCode
     *
     * @param mallID 商场ID
     * @param cvrID  卡券模板ID
     * @return 第三方VCode
     */
    public ThirdPartyVCode getVCode(long mallID, long cvrID) {
        QueryWrapper<ThirdPartyVCode> readQw = new QueryWrapper<>();
        readQw.eq("MallID", mallID).eq("CVRID", cvrID)
                .eq("UseState", UseCouponState.Normal.getCode()).eq("State", State.Normal.getCode());

        UpdateWrapper<ThirdPartyVCode> uw = new UpdateWrapper<>();
        uw.eq("MallID", mallID).eq("CVRID", cvrID)
                .eq("UseState", UseCouponState.Normal.getCode()).eq("State", State.Normal.getCode())
                .set("UseState", UseCouponState.Used.getCode())
                .set("UsageTime", LocalDateTime.now());
        return findOneAndUpdate(readQw, uw);
    }

    /**
     * VCode绑定券ID
     *
     * @param mallID 商场ID
     * @param cviID  券ID
     * @param vcode  VCode【验证码】
     * @return 第三方VCode
     */
    public ThirdPartyVCode vCodeBindCVIID(long mallID, long cviID, String vcode) {
        QueryWrapper<ThirdPartyVCode> readQw = new QueryWrapper<>();
        readQw.eq("MallID", mallID).eq("VCode", vcode)
                .eq("UseState", UseCouponState.Used.getCode()).eq("State", State.Normal.getCode());

        UpdateWrapper<ThirdPartyVCode> uw = new UpdateWrapper<>();
        uw.eq("MallID", mallID).eq("VCode", vcode)
                .eq("UseState", UseCouponState.Used.getCode()).eq("State", State.Normal.getCode())
                .set("CVIID", cviID);
        return findOneAndUpdate(readQw, uw);
    }

    /**
     * 查询VCode
     *
     * @param mallID 商场ID
     * @param vCode  验证码
     * @return 第三方VCode
     */
    public ThirdPartyVCode getVCode(long mallID, String vCode) {
        QueryWrapper<ThirdPartyVCode> qw = new QueryWrapper<>();
        qw.eq("MallID", mallID).eq("VCode", vCode);
        return get(qw);
    }

    /**
     * 查询VCode[撤销核销接口专用]
     *
     * @param mallID    商场ID列表
     * @param vCodeList 券码列表
     * @return 第三方VCode列表
     */
    public List<ThirdPartyVCode> getVCodeList(List<Long> mallID, List<String> vCodeList) {
        QueryWrapper<ThirdPartyVCode> qw = new QueryWrapper<>();
        if (mallID != null && !mallID.isEmpty() && vCodeList != null && !vCodeList.isEmpty()) {
            qw.and(w -> {
                for (int i = 0; i < mallID.size() && i < vCodeList.size(); i++) {
                    final int idx = i;
                    if (i == 0) {
                        w.eq("MallID", mallID.get(idx)).eq("VCode", vCodeList.get(idx));
                    } else {
                        w.or(inner -> inner.eq("MallID", mallID.get(idx)).eq("VCode", vCodeList.get(idx)));
                    }
                }
            });
        }
        return getList(qw);
    }

    public List<ThirdPartyVCode> getQuery(QueryWrapper<ThirdPartyVCode> qw, int skip, Integer limit) {
        qw.orderByDesc("_id");
        qw.last("LIMIT " + skip + ", " + limit);
        return getList(qw);
    }
}
