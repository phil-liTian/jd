package com.jd.mallcoo.open.core.mp.mongo.open.service;

import com.jd.mallcoo.open.contract.mpapi.AddAuthorityRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateAuthorityRequest;
import com.jd.mallcoo.open.contract.mpapi.dto.AuthorityClassifyDTO;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.core.mp.mongo.open.mapper.AuthorityMapper;
import com.jd.mallcoo.open.repository.open.AuthorityRepository;
import com.jd.mallcoo.open.model.mongo.open.entity.Authority;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @author zhangzhiheng19
 */
@Service
public class AuthorityService {

    @Autowired
    private AuthorityRepository authorityRepository;

    @Autowired
    private AuthorityClassifyService authorityClassifyService;

    /**
     * 查询接口权限列表
     *
     * @return
     */
    public List<AuthorityClassifyDTO> getList() {

        var authorityList = authorityRepository.listAll();
        var classifyList = authorityClassifyService.getList();

        if (CollectionUtils.isEmpty(classifyList)) {
            return Collections.EMPTY_LIST;
        }

        List<AuthorityClassifyDTO> result = new ArrayList(classifyList.size());

        classifyList.forEach(authorityClassify -> {
            var dto = AuthorityMapper.INSTANCE.toAuthorityClassifyDTO(authorityClassify);
            var data = authorityList.stream()
                    .filter(authority -> authority.getAuthorityClassifyID() == authorityClassify.getId())
                    .collect(Collectors.toList());
            dto.setAuthorityDTOList(AuthorityMapper.INSTANCE.toAuthorityDTOList(data));
            result.add(dto);
        });

        return result;
    }

    /**
     * 保存接口权限
     *
     * @return
     */
    public BizResult<Boolean> add(AddAuthorityRequest request) {

        if (authorityRepository.existsByApiName(request.getApiName(), null)) {
            return BizResultBuilder.Fail("接口名称已存在");
        }

        var authority = AuthorityMapper.INSTANCE.toAuthority(request);
        authorityRepository.addAuthority(authority);
        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 保存接口权限
     *
     * @return
     */
    public BizResult<Boolean> update(UpdateAuthorityRequest request) {

        if (authorityRepository.existsByApiName(request.getApiName(), request.getId())) {
            return BizResultBuilder.Fail("接口名称已存在");
        }

        var authority = AuthorityMapper.INSTANCE.toAuthority(request);
        authorityRepository.updateAuthority(authority);
        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 删除接口
     *
     * @param id
     */
    public BizResult<Boolean> delete(long id) {

        authorityRepository.deleteById(id);
        return BizResultBuilder.Success(Boolean.TRUE);
    }

    /**
     * 根据分类id查询接口
     *
     * @param classifyId
     */
    public List<Authority> getListByClassifyId(long classifyId) {

        return authorityRepository.findListByClassifyId(classifyId);
    }
}
