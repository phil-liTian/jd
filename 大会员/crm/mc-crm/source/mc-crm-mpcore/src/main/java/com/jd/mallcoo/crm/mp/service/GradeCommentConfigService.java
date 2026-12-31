package com.jd.mallcoo.crm.mp.service;

import com.baomidou.mybatisplus.core.metadata.IPage;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.contract.request.*;
import com.jd.mallcoo.crm.mp.contract.response.dto.GradeCommentConfigDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.GradeWhiteExDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.GetGradeCommentConfigListParam;
import com.jd.mallcoo.crm.mp.domain.GetGradeWhiteListPageParam;
import com.jd.mallcoo.crm.mp.domain.ProjectBase;
import com.jd.mallcoo.crm.mp.objmapping.GradeCommentMapping;
import com.jd.mallcoo.crm.mp.objmapping.GradeWhiteMapping;
import com.jd.mallcoo.crm.mp.repository.*;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.Optional;
import java.util.stream.Collectors;

/**
 * 升降级备注配置
 *
 * @author wangchongfei
 * @date 2023-11-23
 */
@Service
public class GradeCommentConfigService {
    private final Logger logger = LoggerFactory.getLogger(getClass());
    @Autowired
    private GradeCommentConfigRepository gradeCommentConfigRepository;

    @Autowired
    private BusinessPoolRepository poolRepository;

    @Autowired
    private ProjectRepository projectRepository;

    @Autowired
    private MemberPoolConfigRepository memberPoolConfigRepository;

    /**
     * 更新升降级备注配置开关
     *
     * @param request
     * @return
     */
    public BizResult<?> switchGradeComment(SwitchGradeCommentRequest request) {
        BusinessPool pool = poolRepository.selectById(request.getMemberPoolId());
        if (pool == null || pool.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
            return new BizResult<>(MpBizCodeEnum.BUSINESS_POOL_NOT_EXISTS.getCode(), MpBizCodeEnum.BUSINESS_POOL_NOT_EXISTS.getDesc());
        }

        MemberPoolConfig memberPoolConfig = memberPoolConfigRepository.selectByMemberPoolId(request.getMemberPoolId());
        if (memberPoolConfig == null) {
            return new BizResult<>(MpBizCodeEnum.MEMBER_POOL_CONFIG_NOT_EXISTS.getCode(), MpBizCodeEnum.MEMBER_POOL_CONFIG_NOT_EXISTS.getDesc());
        }

        memberPoolConfig.setIsOpenGradeComment(request.getIsOpenGradeComment());
        memberPoolConfigRepository.updateById(memberPoolConfig);

        return new BizResult<>();
    }

    /**
     * 升降级备注配置列表
     *
     * @param request
     * @return
     */
    public  BizResult<Page<GradeCommentConfigDTO>> getGradeCommentConfigList(GetGradeCommentConfigListRequest request) {

        GetGradeCommentConfigListParam param = GradeCommentMapping.INSTANCE.toPageParam(request);

        IPage<GradeCommentConfig> pageResult = gradeCommentConfigRepository.selectPage( param);

        //2.组装数据
        Page<GradeCommentConfigDTO> page = getDTOPage(param, pageResult);

        return new BizResult<>(page);
    }

    private Page<GradeCommentConfigDTO> getDTOPage(GetGradeCommentConfigListParam param, IPage<GradeCommentConfig> pageResult) {
        List<GradeCommentConfigDTO> dtos = new ArrayList<>();
        List<GradeCommentConfig> list = pageResult.getRecords();

        if(pageResult.getRecords()!=null && pageResult.getRecords().size()>0)
        {
            dtos = GradeCommentMapping.INSTANCE.toGradeCommentConfigDTOs(list);
        }

        Page<GradeCommentConfigDTO> page = new Page<>(param.getPageIndex(), param.getPageSize(), pageResult.getTotal(), dtos);
        return page;
    }


    /**
     * 新增备注配置
     *
     * @param request
     * @return
     */
    public BizResult<?> saveGradeComment(AddUpdateGradeCommentConfigRequest request) {

        if(!StringUtils.hasText(request.getComment()))
        {
            return new BizResult<>(BizCodeEnum.PARAMS_ERROR.getCode(), "请输入有效备注内容");
        }
        //移除首尾空格
        request.setComment(request.getComment().trim());

        BusinessPool pool = poolRepository.selectById(request.getMemberPoolId());
        if (pool == null || pool.getBizStatus() == BizStatusEnum.DELETED.getCode()) {
            return new BizResult<>(MpBizCodeEnum.BUSINESS_POOL_NOT_EXISTS.getCode(), MpBizCodeEnum.BUSINESS_POOL_NOT_EXISTS.getDesc());
        }
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();

        //判断是否存在
        GradeCommentConfig oldEntityByComment = gradeCommentConfigRepository.selectOneByComment(request.getMemberPoolId(), request.getComment());

        if(request.getId()!=null && request.getId()>0)
        {
            if (oldEntityByComment != null && oldEntityByComment.getId().equals(request.getId())==false) {
                return new BizResult<>(BizCodeEnum.PARAMS_ERROR.getCode(), "该备注已存在，请勿重复添加");
            }

            GradeCommentConfig oldEntity = gradeCommentConfigRepository.getById(request.getId());
            if (oldEntity != null) {
                oldEntity.setUpdaterId(currentUser.getId());
                oldEntity.setUpdater(currentUser.getName());
                oldEntity.setUpdateTime(LocalDateTime.now());
                oldEntity.setComment(request.getComment());
                gradeCommentConfigRepository.updateById(oldEntity);
                return new BizResult<>();
            }
        }

        if (oldEntityByComment != null) {
            return new BizResult<>(BizCodeEnum.PARAMS_ERROR.getCode(), "该备注已存在，请勿重复添加");
        }

        GradeCommentConfig entity = new GradeCommentConfig();
        entity.setGroupId(pool.getGroupId());
        entity.setMemberPoolId(pool.getId());
        entity.setComment(request.getComment());
        entity.setCreaterId(currentUser.getId());
        entity.setCreater(currentUser.getName());
        entity.setUpdaterId(currentUser.getId());
        entity.setUpdater(currentUser.getName());
        gradeCommentConfigRepository.save(entity);

        return new BizResult<>();
    }

    /**
     * 移除备注配置
     *
     * @param request
     * @return
     */
    public BizResult<?> removeGradeComment(RemoveGradeCommentConfigRequest request) {
        GradeCommentConfig entity = gradeCommentConfigRepository.getById(request.getId());
        if (entity == null) {
            return new BizResult<>();
        }

        //备注配置，可以直接删除
        gradeCommentConfigRepository.removeById(request.getId());

        return new BizResult<>();
    }

}
