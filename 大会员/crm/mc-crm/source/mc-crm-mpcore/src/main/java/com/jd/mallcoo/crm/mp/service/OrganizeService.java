package com.jd.mallcoo.crm.mp.service;

import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;
import com.jd.mallcoo.crm.enums.BusinessPoolTypeEnum;
import com.jd.mallcoo.crm.enums.OrganizeTypeEnum;
import com.jd.mallcoo.crm.exception.BizException;
import com.jd.mallcoo.crm.mp.contract.response.dto.Page;
import com.jd.mallcoo.crm.mp.domain.OrganizeBase;
import com.jd.mallcoo.crm.mp.domain.OrganizeSimple;
import com.jd.mallcoo.crm.mp.domain.OrganizeSimplePageParam;
import com.jd.mallcoo.crm.mp.repository.BusinessPoolRepository;
import com.jd.mallcoo.crm.mp.repository.OrganizeRepository;
import com.jd.mallcoo.crm.pojo.BusinessPool;
import com.jd.mallcoo.crm.pojo.Organize;
import com.jd.mallcoo.mp.user.auth.enums.CMSUserType;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import javax.annotation.Resource;
import javax.validation.constraints.NotNull;
import java.util.ArrayList;
import java.util.List;
import java.util.Optional;

/**
 * 集团服务
 *
 * @author YUANCHENGMAN
 * @date 2020-08-26
 */
@Service
public class OrganizeService {

    @Resource
    private OrganizeRepository organizeRepository;

    @Resource
    private BusinessPoolRepository businessPoolRepository;

    /**
     * 查询集团信息
     *
     * @param id 集团id
     * @return
     */
    public Organize getOrganize(Long id) {
        return organizeRepository.selectById(id);
    }

    /**
     * 新增集团
     *
     * @param name             集团名称
     * @param businessPoolType 集团类型
     * @param ogDesc           集团描述
     * @param businessPoolName 业务池名称
     * @return
     */
    @Transactional(rollbackFor = Exception.class)
    public boolean insert(@NotNull String name, @NotNull Integer businessPoolType, String ogDesc, String businessPoolName) {
        // 判断集团名称是否重复
        boolean isExist = organizeRepository.isExistByName(name);
        if (isExist) {
            throw new BizException(MpBizCodeEnum.GROUP_NAME_ALREADY_EXISTS);
        }

        Organize organize = new Organize();
        organize.setName(name);
        organize.setBusinessPoolType(businessPoolType);
        organize.setIsMultiProject(1);
        organize.setOgDesc(ogDesc);
        organize.setIsEmpty(1);

        organizeRepository.insert(organize);

        // 全集团会员积分通 默认创建一个会员积分池
        if (businessPoolType.equals(OrganizeTypeEnum.MEMBER_AND_BONUS.getCode())) {
            BusinessPool businessPool = new BusinessPool();
            businessPool.setGroupId(organize.getId());
            businessPool.setBusinessType(BusinessPoolTypeEnum.MEMBER_BONUS.getCode());
            businessPool.setName(businessPoolName);
            businessPool.setRemark("");
            businessPoolRepository.insert(businessPool);
        }

        return true;
    }

    /**
     * 更新集团
     *
     * @param name   集团名称
     * @param ogDesc 集团描述
     * @return
     */
    public boolean update(@NotNull Long id, @NotNull String name, String ogDesc) {
        Organize organize = organizeRepository.selectById(id);
        if (organize == null) {
            throw new BizException(MpBizCodeEnum.ORGANIZE_NOT_EXISTS);
        }
        if (!organize.getName().equals(name)) {
            if (organizeRepository.isExistByName(name)) {
                throw new BizException(MpBizCodeEnum.ORGANIZE_NAME_EXISTS);
            }
        }

        Organize updateOrganize = new Organize();
        updateOrganize.setId(id);
        updateOrganize.setName(name);
        updateOrganize.setOgDesc(ogDesc);

        return organizeRepository.updateById(updateOrganize);
    }

    /**
     * 分页查询集团集合
     *
     * @param param 查询参数
     * @return
     */
    public Page<OrganizeSimple> listSimpleOrganizes(OrganizeSimplePageParam param) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (!currentUser.getUserType().equals(CMSUserType.InnerUser.getCode())) {
            param.setAvailableGroupIds(Optional.ofNullable(currentUser.getGroupIdList()).orElse(new ArrayList<>()));
        }

        List<OrganizeSimple> list = organizeRepository.listSimpleOrganizes(param);
        Long totalCount = organizeRepository.countSimpleOrganizes(param);
        return new Page<>(param.getPageIndex(), param.getPageSize(), totalCount, list);
    }

    /**
     * 查询用户所有集团列表
     *
     * @return
     */
    public List<OrganizeBase> listAllOrganizes() {
        List<Long> ids = null;
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (!currentUser.getUserType().equals(CMSUserType.InnerUser.getCode())) {
            ids = currentUser.getGroupIdList();
        }
        return organizeRepository.listAllOrganizes(ids);
    }
}
