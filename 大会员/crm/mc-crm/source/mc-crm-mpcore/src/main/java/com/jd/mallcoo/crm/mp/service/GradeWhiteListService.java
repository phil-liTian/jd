package com.jd.mallcoo.crm.mp.service;

import cn.hutool.core.util.StrUtil;
import com.baomidou.mybatisplus.core.conditions.Wrapper;
import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.metadata.IPage;
import com.jd.mallcoo.bizlock.aop.annotation.BizLock;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.ExportStatusEnum;
import com.jd.mallcoo.crm.enums.ExportTaskTypeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.contract.request.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.GradeWhiteExDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.GradeWhiteOpLogExDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.desensitize.DesensitizeCheckUtils;
import com.jd.mallcoo.crm.mp.domain.GetGradeWhiteListPageParam;
import com.jd.mallcoo.crm.mp.domain.ProjectBase;
import com.jd.mallcoo.crm.mp.objmapping.GradeWhiteMapping;
import com.jd.mallcoo.crm.mp.repository.*;
import com.jd.mallcoo.crm.mp.upload.EasyExcelUtils;
import com.jd.mallcoo.crm.mp.upload.GradeWhiteUploadData;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import java.io.InputStream;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.Optional;
import java.util.function.Consumer;
import java.util.stream.Collectors;

/**
 * 降级白名单服务
 *
 * @author yuanchengman
 * @date 2023-02-13
 */
@Service
public class GradeWhiteListService {

    //region 仓储
    private final Logger logger = LoggerFactory.getLogger(getClass());
    @Autowired
    private GradeWhiteListRepository gradeWhiteListRepository;
    @Autowired
    private GradeWhiteListOperationlogRepository gradeWhiteLogRepository;
    @Autowired
    private BusinessPoolRepository poolRepository;
    @Autowired
    private MemberRepository memberRepository;
    @Autowired
    private MemberPreDeRepository memberPreDeRepository;
    @Autowired
    private ProjectRepository projectRepository;
    @Autowired
    private MemberPoolConfigRepository memberPoolConfigRepository;
    @Autowired
    private ExportTaskMpRepository exportTaskMpRepository;
    //endregion

    //region 更新降级白名单配置开关

    /**
     * 更新降级白名单配置开关
     *
     * @param request
     * @return
     */
    public BizResult<?> switchGradeWhite(SwitchGradeWhiteRequest request) {
        BusinessPool pool = poolRepository.selectById(request.getMemberPoolId());
        if (pool == null || pool.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
            return new BizResult<>(MpBizCodeEnum.BUSINESS_POOL_NOT_EXISTS.getCode(), MpBizCodeEnum.BUSINESS_POOL_NOT_EXISTS.getDesc());
        }

        MemberPoolConfig memberPoolConfig = memberPoolConfigRepository.selectByMemberPoolId(request.getMemberPoolId());
        if (memberPoolConfig == null) {
            return new BizResult<>(MpBizCodeEnum.MEMBER_POOL_CONFIG_NOT_EXISTS.getCode(), MpBizCodeEnum.MEMBER_POOL_CONFIG_NOT_EXISTS.getDesc());
        }

        memberPoolConfig.setIsGradeWhiteList(request.getIsGradeWhiteList());
        memberPoolConfigRepository.updateById(memberPoolConfig);

        return new BizResult<>();
    }
    //endregion

    //region 降级白名单列表

    /**
     * 降级白名单列表
     *
     * @param request
     * @return
     */
    public BizResult<Page<GradeWhiteExDTO>> getGradeWhiteList(GetGradeWhiteListPageRequest request) {
        GetGradeWhiteListPageParam param = GradeWhiteMapping.INSTANCE.toPageParam(request);
        //1.查询列表
        IPage<GradeWhiteList> pageRequest = new com.baomidou.mybatisplus.extension.plugins.pagination.Page<>(param.getPageIndex(), param.getPageSize());

        if (StrUtil.isNotBlank(request.getKeyword())) {
            Member member = memberRepository.selectByKeyword(request.getMemberPoolId(), request.getProjectId(), request.getKeyword());
            if (member != null) {
                param.setMemberId(member.getId());
            } else {
                //通过keyword未查询到会员，则赋值该查询条件，返回空
                param.setMemberId(0L);
            }
        }
        IPage<GradeWhiteList> pageResult = gradeWhiteListRepository.selectPage(pageRequest, param);

        //2.组装数据
        Page<GradeWhiteExDTO> page = getGradeWhiteExDTOPage(param, pageResult);

        return new BizResult<>(page);
    }
    //endregion

    //region 导出降级白名单列表

    /**
     * 导出降级白名单列表
     *
     * @param request
     * @return
     */
    public Boolean export(GetGradeWhiteListPageRequest request) {
        GetGradeWhiteListPageParam param = GradeWhiteMapping.INSTANCE.toPageParam(request);
        //1.查询列表
        IPage<GradeWhiteList> pageRequest = new com.baomidou.mybatisplus.extension.plugins.pagination.Page<>(param.getPageIndex(), param.getPageSize());
        BusinessPool memberPoolItem = poolRepository.getById(request.getMemberPoolId());
        if (memberPoolItem == null) {
            throw new BizException(MpBizCodeEnum.BUSINESS_POOL_NOT_EXISTS.getCode(), MpBizCodeEnum.BUSINESS_POOL_NOT_EXISTS.getDesc());
        }

        if (StrUtil.isNotBlank(request.getKeyword())) {
            Member member = memberRepository.selectByKeyword(request.getMemberPoolId(), request.getProjectId(), request.getKeyword());
            if (member != null) {
                param.setMemberId(member.getId());
            } else {
                //通过keyword未查询到会员，则赋值该查询条件，返回空
                param.setMemberId(0L);
            }
        }
        StringBuilder sqlBuilder = new StringBuilder();
        sqlBuilder.append(MessageFormat.format(" and a.member_pool_id = {0}", request.getMemberPoolId().toString()));
        if (param.getMemberId() != null && param.getMemberId() > 0) {
            sqlBuilder.append(MessageFormat.format(" and a.member_id = {0}", param.getMemberId().toString()));
        }

        if (param.getProjectId() != null && param.getProjectId() > 0) {
            sqlBuilder.append(MessageFormat.format(" and b.project_id = {0}", param.getProjectId().toString()));
        } else {
            param.setProjectId(0L);
        }

        if (param.getUpdateTimeStart() != null) {
            sqlBuilder.append(MessageFormat.format(" and a.update_time >= ''{0}''", param.getUpdateTimeStart()));
        }
        if (param.getUpdateTimeEnd() != null) {
            sqlBuilder.append(MessageFormat.format(" and a.update_time <= ''{0}''", param.getUpdateTimeEnd()));
        }

        ExportTask task = new ExportTask();
        task.setExportStatus(ExportStatusEnum.WAIT.getCode());
        task.setSqlWhere(sqlBuilder.toString());
        task.setGroupId(memberPoolItem.getGroupId());

        if (request.getExportProjectId() != null && request.getExportProjectId() > 0) {
            task.setProjectId(request.getExportProjectId());
        } else {
            task.setProjectId(0L);
        }

        task.setTaskType(ExportTaskTypeEnum.GRADE_WHITE_LIST.getCode());
        task.setTaskName(ExportTaskTypeEnum.GRADE_WHITE_LIST.getDesc());
        task.setExportDataSource(memberPoolItem.getName());
        task.setPageSize(2000);
        task.setExportCount(param.getPageSize());
        task.setBizStatus(BizStatusEnum.NORMAL.getCode());
        task.setTaskCreateTime(LocalDateTime.now());
        task.setDataControl(DesensitizeCheckUtils.getDataControl());
        return exportTaskMpRepository.insert(task);
    }
    //endregion

    //region getGradeWhiteExDTOPage
    private Page<GradeWhiteExDTO> getGradeWhiteExDTOPage(GetGradeWhiteListPageParam param, IPage<GradeWhiteList> pageResult) {
        List<GradeWhiteExDTO> dtos = new ArrayList<>();
        List<GradeWhiteList> list = pageResult.getRecords();

        List<Long> memberIds = list.stream().map(GradeWhiteList::getMemberId).distinct().collect(Collectors.toList());
        List<MemberPreDe> memberPreDes = memberPreDeRepository.selectListByMemberIds(memberIds);
        List<Member> members = memberRepository.selectByIds(memberIds);

        //MemberPreDe表中项目名称可能没保存，所以需要主动查询项目表获取项目名称。
        List<Long> projectIds = members.stream().map(Member::getProjectId).distinct().collect(Collectors.toList());
        List<ProjectBase> projects = projectRepository.selectProjectNamesById(projectIds);

        for (GradeWhiteList item : list) {
            GradeWhiteExDTO dto = GradeWhiteMapping.INSTANCE.toExDTO(item);


            //填充会员基本信息
            Optional<Member> memberOptional = members.stream().filter(t -> Objects.equals(t.getId(), item.getMemberId())).findFirst();
            memberOptional.ifPresent(member -> {
                dto.setCardNo(member.getCardNo());
                dto.setMobile(member.getMobile());
                dto.setProjectId(member.getProjectId());

                Optional<ProjectBase> projectOptional = projects.stream().filter(t -> Objects.equals(t.getId(), member.getProjectId())).findFirst();
                projectOptional.ifPresent(project -> {
                    dto.setProjectName(project.getName());
                });
            });
            if (!memberOptional.isPresent()) {
                dto.setMobile("【会员已注销】");
            }

            //填充降级进度相关信息
            Optional<MemberPreDe> optional = memberPreDes.stream().filter(t -> Objects.equals(t.getMemberId(), item.getMemberId())).findFirst();
            optional.ifPresent(memberPreDe -> {
                dto.setCardTypeId(memberPreDe.getCardTypeBeforeId());
                dto.setCardTypeTitle(memberPreDe.getTitleBefore());
                dto.setProgress(getProgressStr(memberPreDe));
                dto.setRunTime(memberPreDe.getRunTime());
            });

            dtos.add(dto);
        }

        Page<GradeWhiteExDTO> page = new Page<>(param.getPageIndex(), param.getPageSize(), pageResult.getTotal(), dtos);
        return page;
    }
    //endregion

    //region getProgressStr
    private String getProgressStr(MemberPreDe memberPreDe) {
        if (memberPreDe == null) {
            return null;
        }

        String unit = "";
        switch (memberPreDe.getDeGradeCondition()) {
            case 1:
                unit = "积分";
                break;
            case 2:
                unit = "元";
                break;
            case 3:
                unit = "次";
                break;
            case 4:
                unit = "消费积分";
                break;
            default:
                break;
        }
        String progress = MessageFormat.format("{0}/{1}{2}", memberPreDe.getCurrentConditionValue(), memberPreDe.getConditionValue(), unit);
        return progress;
    }
    //endregion

    //region 降级白名单移除记录列表

    /**
     * 降级白名单移除记录列表
     *
     * @param request
     * @return
     */
    public BizResult<Page<GradeWhiteOpLogExDTO>> getGradeWhiteOpLogList(GetGradeWhiteOpLogListRequest request) {
        //1.查询列表
        IPage<GradeWhiteListOperationlog> pageRequest = new com.baomidou.mybatisplus.extension.plugins.pagination.Page<>(request.getPageIndex(), request.getPageSize());
        Wrapper<GradeWhiteListOperationlog> queryWrapper = getQueryWrapper(request);
        IPage<GradeWhiteListOperationlog> pageResult = gradeWhiteLogRepository.page(pageRequest, queryWrapper);

        //2.组装数据
        Page<GradeWhiteOpLogExDTO> page = getGradeWhiteOpLogExDTOPage(request, pageResult);
        return new BizResult<>(page);
    }

    private Wrapper<GradeWhiteListOperationlog> getQueryWrapper(GetGradeWhiteOpLogListRequest request) {
        LambdaQueryWrapper<GradeWhiteListOperationlog> queryWrapper = new LambdaQueryWrapper<>();
        queryWrapper.eq(GradeWhiteListOperationlog::getMemberPoolId, request.getMemberPoolId())
                .eq(GradeWhiteListOperationlog::getBizStatus, BizStatusEnum.NORMAL.getCode());

        if (StrUtil.isNotBlank(request.getKeyword())) {
            Member member = memberRepository.selectByKeyword(request.getMemberPoolId(), null, request.getKeyword());
            if (member != null) {
                queryWrapper.eq(GradeWhiteListOperationlog::getMemberId, member.getId());
            } else {
                queryWrapper.eq(GradeWhiteListOperationlog::getMemberId, 0);
            }
        }
        queryWrapper.orderByDesc(GradeWhiteListOperationlog::getUpdateTime);

        return queryWrapper;
    }
    //endregion

    //region getGradeWhiteOpLogExDTOPage
    private Page<GradeWhiteOpLogExDTO> getGradeWhiteOpLogExDTOPage(GetGradeWhiteOpLogListRequest request, IPage<GradeWhiteListOperationlog> pageResult) {
        List<GradeWhiteOpLogExDTO> dtos = new ArrayList<>();
        List<GradeWhiteListOperationlog> list = pageResult.getRecords();

        List<Long> memberIds = list.stream().map(GradeWhiteListOperationlog::getMemberId).distinct().collect(Collectors.toList());
        List<Member> members = memberRepository.selectByIds(memberIds);

        for (GradeWhiteListOperationlog item : list) {
            GradeWhiteOpLogExDTO dto = GradeWhiteMapping.INSTANCE.toLogExDTO(item);

            Optional<Member> optional = members.stream().filter(t -> Objects.equals(t.getId(), item.getMemberId())).findFirst();
            optional.ifPresent(member -> {
                dto.setCardNo(member.getCardNo());
                dto.setMobile(member.getMobile());
            });

            dtos.add(dto);
        }
        Page<GradeWhiteOpLogExDTO> page = new Page<>(request.getPageIndex(), request.getPageSize(), pageResult.getTotal(), dtos);
        return page;
    }
    //endregion

    //region 新增降级白名单

    /**
     * 新增降级白名单
     *
     * @param request
     * @return
     */
    @BizLock(nameTemplate = {"request.memberPoolId", "request.memberId"})
    public BizResult<?> addGradeWhite(AddGradeWhiteRequest request) {
        BusinessPool pool = poolRepository.selectById(request.getMemberPoolId());
        if (pool == null || pool.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
            return new BizResult<>(MpBizCodeEnum.BUSINESS_POOL_NOT_EXISTS.getCode(), MpBizCodeEnum.BUSINESS_POOL_NOT_EXISTS.getDesc());
        }

        Member member = memberRepository.selectById(request.getMemberId());
        if (member == null) {
            return new BizResult<>(MpBizCodeEnum.MEMBER_NOT_EXISTS.getCode(), MpBizCodeEnum.MEMBER_NOT_EXISTS.getDesc());
        }

        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();

        //判断是否存在
        GradeWhiteList oldEntity = gradeWhiteListRepository.selectOneByMemberId(request.getMemberPoolId(), request.getMemberId());
        if (oldEntity != null) {
            oldEntity.setUpdaterId(currentUser.getId());
            oldEntity.setUpdater(currentUser.getName());
            oldEntity.setUpdateTime(LocalDateTime.now());
            gradeWhiteListRepository.updateById(oldEntity);
            return new BizResult<>();
        }

        GradeWhiteList entity = new GradeWhiteList();
        entity.setGroupId(pool.getGroupId());
        entity.setMemberPoolId(pool.getId());
        entity.setUserId(member.getUserId());
        entity.setMemberId(member.getId());
        entity.setCreaterId(currentUser.getId());
        entity.setCreater(currentUser.getName());
        entity.setUpdaterId(currentUser.getId());
        entity.setUpdater(currentUser.getName());
        gradeWhiteListRepository.save(entity);

        return new BizResult<>();
    }
    //endregion

    //region 移除降级白名单

    /**
     * 移除降级白名单
     *
     * @param request
     * @return
     */
    @Transactional(rollbackFor = Exception.class)
    public BizResult<?> removeGradeWhite(RemoveGradeWhiteRequest request) {
        GradeWhiteList entity = gradeWhiteListRepository.getById(request.getId());
        if (entity == null) {
            return new BizResult<>();
        }

        GradeWhiteListOperationlog logEntity = new GradeWhiteListOperationlog();
        logEntity.setGroupId(entity.getGroupId());
        logEntity.setMemberPoolId(entity.getMemberPoolId());
        logEntity.setUserId(entity.getUserId());
        logEntity.setMemberId(entity.getMemberId());

        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        logEntity.setCreaterId(currentUser.getId());
        logEntity.setCreater(currentUser.getName());
        logEntity.setUpdaterId(currentUser.getId());
        logEntity.setUpdater(currentUser.getName());

        gradeWhiteLogRepository.save(logEntity);
        gradeWhiteListRepository.removeById(request.getId());

        return new BizResult<>();
    }
    //endregion

    //region 上传降级白名单

    /**
     * 上传降级白名单
     *
     * @param memberPoolId 会员池Id
     * @param inputStream  文件流
     * @return
     */
    public BizResult<?> uploadGradeWhite(long memberPoolId, InputStream inputStream) {
        BusinessPool pool = poolRepository.selectById(memberPoolId);
        if (pool == null || pool.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
            return new BizResult<>(MpBizCodeEnum.BUSINESS_POOL_NOT_EXISTS.getCode(), MpBizCodeEnum.BUSINESS_POOL_NOT_EXISTS.getDesc());
        }

        EasyExcelUtils.handle(inputStream, 0, 2, saveGradeWhiteList(pool), null, GradeWhiteUploadData.class);

        return new BizResult<>();
    }

    private Consumer<List<GradeWhiteUploadData>> saveGradeWhiteList(BusinessPool pool) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();

        return list -> {
            for (GradeWhiteUploadData data : list) {
                try {
                    Member member = memberRepository.selectByMemberPoolIdMobile(pool.getId(), data.getMobile());
                    if (member == null) {
                        continue;
                    }

                    //若手机号对应的数据存在，则更新操作人相关信息
                    GradeWhiteList oldEntity = gradeWhiteListRepository.selectOneByMemberId(pool.getId(), member.getId());
                    if (oldEntity != null) {
                        oldEntity.setUpdaterId(currentUser.getId());
                        oldEntity.setUpdater(currentUser.getName());
                        oldEntity.setUpdateTime(LocalDateTime.now());
                        gradeWhiteListRepository.updateById(oldEntity);
                        continue;
                    }

                    GradeWhiteList entity = new GradeWhiteList();
                    entity.setGroupId(pool.getGroupId());
                    entity.setMemberPoolId(pool.getId());
                    entity.setUserId(member.getUserId());
                    entity.setMemberId(member.getId());
                    entity.setCreaterId(currentUser.getId());
                    entity.setCreater(currentUser.getName());
                    entity.setUpdaterId(currentUser.getId());
                    entity.setUpdater(currentUser.getName());
                    gradeWhiteListRepository.save(entity);
                } catch (Exception e) {
                    logger.error("上传降级白名单异常", e);
                }
            }
        };
    }
    //endregion

    //region 批量移除降级白名单

    /**
     * 批量移除降级白名单
     *
     * @param memberPoolId 会员池Id
     * @param inputStream  文件流
     * @return
     */
    public BizResult<?> removeGradeWhite(long memberPoolId, InputStream inputStream) {
        BusinessPool pool = poolRepository.selectById(memberPoolId);
        if (pool == null || pool.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
            return new BizResult<>(MpBizCodeEnum.BUSINESS_POOL_NOT_EXISTS.getCode(), MpBizCodeEnum.BUSINESS_POOL_NOT_EXISTS.getDesc());
        }

        EasyExcelUtils.handle(inputStream, 0, 2, removeGradeWhiteList(pool), null, GradeWhiteUploadData.class);

        return new BizResult<>();
    }

    private Consumer<List<GradeWhiteUploadData>> removeGradeWhiteList(BusinessPool pool) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();

        return list -> {
            for (GradeWhiteUploadData data : list) {
                try {
                    Member member = memberRepository.selectByMemberPoolIdMobile(pool.getId(), data.getMobile());
                    if (member == null) {
                        continue;
                    }
                    //若手机号对应的数据存在，则更新操作人相关信息
                    GradeWhiteList oldEntity = gradeWhiteListRepository.selectOneByMemberId(pool.getId(), member.getId());
                    if (oldEntity == null) {
                        continue;
                    }

                    GradeWhiteListOperationlog logEntity = new GradeWhiteListOperationlog();
                    logEntity.setGroupId(member.getGroupId());
                    logEntity.setMemberPoolId(member.getMemberPoolId());
                    logEntity.setUserId(member.getUserId());
                    logEntity.setMemberId(member.getId());
                    logEntity.setCreaterId(currentUser.getId());
                    logEntity.setCreater(currentUser.getName());
                    logEntity.setUpdaterId(currentUser.getId());
                    logEntity.setUpdater(currentUser.getName());

                    gradeWhiteLogRepository.save(logEntity);
                    gradeWhiteListRepository.removeById(oldEntity.getId());

                } catch (Exception e) {
                    logger.error("上传降级白名单异常", e);
                }
            }
        };
    }
    //endregion
}
