package com.jd.mallcoo.cardvoucher.taskservice.export;

import com.jd.mallcoo.cardvoucher.common.utils.ExcelHelper;
import com.jd.mallcoo.cardvoucher.common.utils.GUDIHelper;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.ThirdPartyVCodeListRequest;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.entity.info.ThirdPartyVCode;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Basic.ReceiveState;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.cardvoucher.mp.repository.info.CardVoucherInfoRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.info.ThirdPartyVCodeRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.rule.CardVoucherRuleRepository;
import com.jd.mallcoo.cardvoucher.taskservice.util.ConfigHelper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.io.File;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 第三方券导出任务
 * <p>
 * 对应 ExportTaskType.ThirdPartyVCode。查询条件以 {@link JsonUtil#serialize(Object)}
 * 序列化的 {@link ThirdPartyVCodeListRequest} 形式存储于 UserExportTask.QueryString，
 * 这里反序列化后走 V2 Repository（SqlMapper）查询。
 */
@Service
public class TPVCodeService implements IExportService {

    @Autowired
    private ThirdPartyVCodeRepository thirdPartyVCodeRep;

    @Autowired
    private CardVoucherInfoRepository cardVoucherInfoRep;

    @Autowired
    private CardVoucherRuleRepository cardVoucherRuleRep;

    @Autowired
    private ExportCore exportCore;

    @Autowired
    private ConfigHelper configHelper;

    @Override
    public void export(UserExportTask item) {
        if (item.getExportTaskType() != ExportTaskType.ThirdPartyVCode.getCode()) {
            return;
        }

        if (item.getQueryString() == null || item.getQueryString().isEmpty()) {
            item.setDesc("未检测到查询条件");
            exportCore.failure(item);
            return;
        }

        try {
            if (exportCore.checkExportIn(item.getId())) {
                return;
            }

            exportCore.exportIn(item);

            // 反序列化查询条件
            ThirdPartyVCodeListRequest request = JsonUtil.parseObject(item.getQueryString(), ThirdPartyVCodeListRequest.class);
            if (request == null) {
                item.setDesc("查询条件解析失败");
                exportCore.failure(item);
                return;
            }

            // 设置目录
            LocalDateTime dt = LocalDateTime.now();
            String saveAbsolutePath = System.getProperty("user.dir") + "/";
            String saveRelativePath = "CouponExport/" + dt.getYear() + "/" +
                    dt.getMonthValue() + "/" + dt.getDayOfMonth() + "/" + item.getUid() + "/ThirdPartyVCode/";
            String yaSuoFileName = GUDIHelper.getBy16();
            saveRelativePath += "Release/" + yaSuoFileName + "/";
            saveAbsolutePath += saveRelativePath;
            String tempPath = System.getProperty("user.dir") + File.separator +
                    "CouponExport/" + dt.getYear() + "/" + dt.getMonthValue() + "/" + dt.getDayOfMonth() + "/" +
                    item.getUid() + "/ThirdPartyVCode/" + yaSuoFileName + "/";

            long count = thirdPartyVCodeRep.getCount(request);
            if (count == 0) {
                item.setDesc("当前查询条件下无任何数据");
                exportCore.failure(item);
                return;
            }

            Long maxCount = Long.valueOf(configHelper.getMaxExportCount());
            if (count > maxCount) {
                item.setDesc("当前查询条件下得到的数据数量为：[" + count + "],已经超出导出数据最大值上限!");
                exportCore.failure(item);
                return;
            }

            int singleCount = Integer.valueOf(configHelper.getSingleQueryCount());
            int maxPageSize = (int) Math.ceil((double) count / singleCount);

            for (int i = 0; i < maxPageSize; i++) {
                List<ThirdPartyVCode> tpvcList = thirdPartyVCodeRep.getPageList(request, singleCount, i + 1);

                if (tpvcList == null || tpvcList.isEmpty()) {
                    item.setDesc("当前查询条件下无任何数据");
                    exportCore.failure(item);
                    break;
                }

                var cviIdList = tpvcList.stream().map(ThirdPartyVCode::getCardVoucherInfoID).collect(Collectors.toList());
                List<CardVoucherInfo> cviList = new ArrayList<>();
                if (!cviIdList.isEmpty()) {
                    cviList = cardVoucherInfoRep.getByIDList(cviIdList);
                }

                var cvrIdList = tpvcList.stream().map(ThirdPartyVCode::getCardVoucherRuleID).collect(Collectors.toList());
                List<CardVoucherRule> cvrList = new ArrayList<>();
                if (!cvrIdList.isEmpty()) {
                    cvrList = cardVoucherRuleRep.getListByIDList(cvrIdList);
                }

                String fileName = "第三方券列表 " + LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss")) + "-[" + i + "].xls";
                var dataTable = createThirdVCodeDataTable(tpvcList, cviList, cvrList);
                ExcelHelper.exportExcel(dataTable, tempPath, fileName);
            }

            String fileKey = configHelper.getUploadBaseKey() + "/ThirdPartyVCode/" + item.getUid();
            exportCore.uploadFile(fileKey, tempPath, saveAbsolutePath, "第三方券列表", item);
        } catch (Exception ex) {
            item.setDesc("生成失败，异常原因：【" + ex.getMessage() + "】");
            exportCore.failure(item);
        }
    }

    private List<Map<String, Object>> createThirdVCodeDataTable(List<ThirdPartyVCode> tpvcList,
                                                                List<CardVoucherInfo> cviList,
                                                                List<CardVoucherRule> cvrList) {
        List<Map<String, Object>> table = new ArrayList<>();

        for (var item : tpvcList) {
            CardVoucherInfo cvi = null;
            CardVoucherRule cvr = null;

            if (item.getCardVoucherInfoID() > 0) {
                cvi = cviList.stream().filter(x -> x.getId() == item.getCardVoucherInfoID()).findFirst().orElse(null);
            }

            if (item.getCardVoucherRuleID() > 0) {
                cvr = cvrList.stream().filter(x -> x.getId() == item.getCardVoucherRuleID()).findFirst().orElse(null);
            }

            Map<String, Object> row = new LinkedHashMap<>();
            row.put("券种类", CommonEnum.getEnum(item.getType(), CardVoucherType.class).getDesc());
            row.put("券模板编号", cvr != null ? cvr.getRuleNo() : "");
            row.put("券名称", cvr != null ? cvr.getName() : "");
            row.put("券码(验证码)", item.getVCode());
            row.put("领取状态", cvi == null ? "未领取" : CommonEnum.getEnum(cvi.getReceiveState(), ReceiveState.class).getDesc());
            row.put("使用状态", CommonEnum.getEnum(item.getUseState(), UseCouponState.class).getDesc());
            row.put("导入时间", item.getImportTime() != null ? item.getImportTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) : "");
            row.put("状态", CommonEnum.getEnum(item.getState(), State.class).getDesc());
            // 以下展示字段由列表查询 LEFT JOIN CardVoucherInfo/CardVoucherRule 直接补全至 ThirdPartyVCode 行
            // （券明细名优先、模板兜底），与列表页展示口径一致
            row.put("三方名", item.getThirdPartyName() != null ? item.getThirdPartyName() : "");
            row.put("三方券模板编号", item.getTprNo() != null ? item.getTprNo() : "");
            row.put("三方券业务参数", item.getTprCustomParam() != null ? item.getTprCustomParam() : "");
            table.add(row);
        }

        return table;
    }
}
