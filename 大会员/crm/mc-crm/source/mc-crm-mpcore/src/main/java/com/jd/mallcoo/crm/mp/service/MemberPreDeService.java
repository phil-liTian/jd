package com.jd.mallcoo.crm.mp.service;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.ExportStatusEnum;
import com.jd.mallcoo.crm.enums.ExportTaskTypeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.desensitize.DesensitizeCheckUtils;
import com.jd.mallcoo.crm.mp.domain.MemberPreDePageQueryParam;
import com.jd.mallcoo.crm.mp.domain.MemberPreDeWrapper;
import com.jd.mallcoo.crm.mp.repository.ExportTaskMpRepository;
import com.jd.mallcoo.crm.mp.repository.MemberPreDeRepository;
import com.jd.mallcoo.crm.mp.repository.OrganizeRepository;
import com.jd.mallcoo.crm.pojo.ExportTask;
import com.jd.mallcoo.crm.pojo.Organize;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-17
 */
@Service
public class MemberPreDeService {

    @Resource
    private MemberPreDeRepository memberPreDeRepository;

    @Resource
    private OrganizeRepository organizeRepository;

    @Resource
    private ExportTaskMpRepository exportTaskMpRepository;

    /**
     * 分页查询会员降级进度
     *
     * @param param 查询参数
     * @return
     */
    @Desensitized
    public Page<MemberPreDeWrapper> getMemberPreDePage(MemberPreDePageQueryParam param) {
        List<MemberPreDeWrapper> list = memberPreDeRepository.selectWrapperPage(param);
        long totalCount = memberPreDeRepository.selectWrapperCount(param);
        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }

    public Boolean export(MemberPreDePageQueryParam param) {
        Organize organize = organizeRepository.selectById(param.getGroupId());
        if (organize == null) {
            throw new BizException(MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getCode(), MpBizCodeEnum.ORGANIZE_NOT_EXISTS.getDesc());
        }

        StringBuilder sqlBuilder = new StringBuilder();
        if (StrUtil.isNotBlank(param.getMobile())) {
            sqlBuilder.append(MessageFormat.format(" and a.mobile = ''{0}''", param.getMobile()));
        }
        if (StrUtil.isNotBlank(param.getCardNo())) {
            sqlBuilder.append(MessageFormat.format(" and a.card_no = ''{0}''", param.getCardNo()));
        }
        if (param.getIsDe() != null) {
            sqlBuilder.append(MessageFormat.format(" and a.is_de = {0}", param.getIsDe()));
        }
        if (param.getCardTypeBeforeId() != null) {
            sqlBuilder.append(MessageFormat.format(" and a.card_type_before_id = {0}", param.getCardTypeBeforeId().toString()));
        }
        if (param.getCardTypeAfterId() != null) {
            sqlBuilder.append(MessageFormat.format(" and a.card_type_after_id = {0}", param.getCardTypeAfterId().toString()));
        }
        if (param.getMemberPoolId() != null) {
            sqlBuilder.append(MessageFormat.format(" and a.member_pool_id = {0}", param.getMemberPoolId().toString()));
        }
        if (param.getRunTimeStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and a.run_time >= ''{0}''", param.getRunTimeStart()));
        }
        if (param.getRunTimeEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and a.run_time <= ''{0}''", param.getRunTimeEnd()));
        }
        if (param.getProjectId() != null) {
            sqlBuilder.append(MessageFormat.format(" and a.project_id = {0}", param.getProjectId().toString()));
        }

        ExportTask task = new ExportTask();
        task.setExportStatus(ExportStatusEnum.WAIT.getCode());
        task.setSqlWhere(sqlBuilder.toString());
        task.setGroupId(param.getGroupId());
        task.setProjectId(0L);
        task.setTaskType(ExportTaskTypeEnum.MEMBER_PRE_DE_LIST.getCode());
        task.setTaskName(ExportTaskTypeEnum.MEMBER_PRE_DE_LIST.getDesc());
        task.setExportDataSource(organize.getName());
        task.setPageSize(2000);
        task.setExportCount(param.getPageSize());
        task.setBizStatus(BizStatusEnum.NORMAL.getCode());
        task.setTaskCreateTime(LocalDateTime.now());
        task.setDataControl(DesensitizeCheckUtils.getDataControl());
        return exportTaskMpRepository.insert(task);
    }
}
