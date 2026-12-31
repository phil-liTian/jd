package com.jd.mallcoo.mp.user.pmsn.custom.service;

import com.jd.mallcoo.InnerAuth.ProjectConfig;
import com.jd.mallcoo.custom.JDThirdAccount;
import com.jd.mallcoo.mall.dao.MallDao;
import com.jd.mallcoo.mall.pojo.Mall;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.common.Pager;
import com.jd.mallcoo.mp.user.contract.pmsn.ThirdAccountListRequest;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.JDThirdAccountDTO;
import com.jd.mallcoo.mp.user.pmsn.custom.dao.JDThirdAccountDao;
import com.jd.mallcoo.mp.user.pmsn.innerauth.dao.ProjectConfigDao;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.Objects;
import java.util.stream.Collectors;

@Service
public class ThirdAccountService {

    @Autowired
    private ProjectConfigDao projectConfigDao;

    @Autowired
    private JDThirdAccountDao jdThirdAccountDao;

    @Autowired
    private MallDao mallDao;

    public Pager<JDThirdAccountDTO> thirdAccountList(ThirdAccountListRequest request) {
        Pager<JDThirdAccount> pager = jdThirdAccountDao.getThirdAccountList(request);
        return ModelConverter.pagerToVos(pager, JDThirdAccountDTO.class);
    }

    public List<ProjectConfig> getProjectConfigList() {
        return projectConfigDao.getList();
    }


    public List<Long> getMallIdsByGroupId(Long groupID) {
        List<Mall> allByGroupID = mallDao.getAllByGroupID(groupID);
        return allByGroupID.stream().filter(m -> Objects.equals(m.getStatus(), 1)).map(Mall::getId).collect(Collectors.toList());
    }
}
