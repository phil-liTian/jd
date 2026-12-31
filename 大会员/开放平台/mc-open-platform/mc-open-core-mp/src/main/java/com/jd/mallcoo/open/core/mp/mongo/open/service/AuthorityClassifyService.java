package com.jd.mallcoo.open.core.mp.mongo.open.service;

import com.jd.mallcoo.open.contract.mpapi.AddAuthorityClassifyRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateAuthorityClassifyRequest;
import com.jd.mallcoo.open.contract.mpapi.dto.AuthorityClassifyDTO;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.core.mp.mongo.open.mapper.AuthorityMapper;
import com.jd.mallcoo.open.repository.open.AuthorityClassifyRepository;
import com.jd.mallcoo.open.model.mongo.open.entity.AuthorityClassify;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.util.List;

/**
 * @author zhangzhiheng19
 */
@Service
public class AuthorityClassifyService {

    @Autowired
    private AuthorityClassifyRepository authorityClassifyRepository;

    @Autowired
    private AuthorityService authorityService;

    /**
     * 查询接口权限分类列表
     *
     * @return
     */
    public List<AuthorityClassify> getList() {

        return authorityClassifyRepository.listAll();
    }

    /**
     * 获取接口权限分类下拉列表
     *
     * @return
     */
    public BizResult<List<AuthorityClassifyDTO>> getDownList() {

        var data = AuthorityMapper.INSTANCE.toAuthorityClassifyDTOList(authorityClassifyRepository.listAll());
        return BizResultBuilder.Success(data);
    }

    /**
     * 新增接口权限
     *
     * @return
     */
    public BizResult<Boolean> add(AddAuthorityClassifyRequest request) {

        if (authorityClassifyRepository.existsByName(request.getName(), null)) {
            return BizResultBuilder.Fail("权限分类名称已存在");
        }

        var authorityClassify = AuthorityMapper.INSTANCE.toAuthorityClassify(request);
        authorityClassifyRepository.addAuthorityClassify(authorityClassify);

        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 保存接口权限
     *
     * @return
     */
    public BizResult<Boolean> update(UpdateAuthorityClassifyRequest request) {

        if (authorityClassifyRepository.existsByName(request.getName(), request.getId())) {
            return BizResultBuilder.Fail("权限分类名称已存在");
        }

        var authorityClassify = AuthorityMapper.INSTANCE.toAuthorityClassify(request);
        authorityClassifyRepository.updateAuthorityClassify(authorityClassify);

        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 删除接口分类
     *
     * @param id
     */
    public BizResult<Boolean> delete(long id) {

        var authorityList = authorityService.getListByClassifyId(id);
        if (!CollectionUtils.isEmpty(authorityList)) {
            return BizResultBuilder.Fail("删除失败，请先删除此权限分类下的权限再删除权限分类");
        }

        authorityClassifyRepository.deleteById(id);
        return BizResultBuilder.Success(Boolean.TRUE);
    }
}
