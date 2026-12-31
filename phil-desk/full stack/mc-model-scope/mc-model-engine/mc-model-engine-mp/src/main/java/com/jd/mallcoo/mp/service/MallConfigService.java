package com.jd.mallcoo.mp.service;

import com.jd.mallcoo.mp.contract.GetMallListRequest;
import com.jd.mallcoo.mp.contract.vo.MallSimple;
import com.jd.mallcoo.mp.objmapping.MallConfigMapping;
import com.jd.mallcoo.mp.repository.MallConfigRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 项目配置
 *
 * @author mallcoo
 */
@Service
public class MallConfigService {

    @Autowired
    private MallConfigRepository mallConfigRepository;

    /**
     * 获取项目列表（用于搜索框）
     */
    public List<MallSimple> getMallSimpleList(GetMallListRequest request) {
        return MallConfigMapping.INSTANCE.toMallSimpleList(mallConfigRepository.getMallSimpleList(request));
    }
}
