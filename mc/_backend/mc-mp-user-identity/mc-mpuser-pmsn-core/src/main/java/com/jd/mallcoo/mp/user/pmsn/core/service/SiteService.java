package com.jd.mallcoo.mp.user.pmsn.core.service;

import com.jd.mallcoo.mp.user.pmsn.core.dao.SiteDao;
import com.jd.mallcoo.mp.user.pmsn.core.domain.SiteSimple;
import com.jd.mallcoo.mp.user.enums.StatusEnum;
import com.jd.mallcoo.mp.user.pojo.Site;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 站点服务
 *
 * @author damon
 * @date 2020-08-18
 */
@Service
public class SiteService {

    @Autowired
    private SiteDao siteDao;

    /**
     * 查询有效的站点集合
     *
     * @return
     */
    public List<Site> listSites() {
        return siteDao.listSites(null, StatusEnum.NORMAL);
    }

    /**
     * 查询有效的站点集合
     *
     * @return
     */
    public List<SiteSimple> listSimpleSites() {
        return siteDao.listSimpleSites(null, StatusEnum.NORMAL);
    }

    /**
     * 通过站点id集合查询站点，只返回站点id、站点名称，不过滤站点状态
     *
     * @param ids 站点id集合
     * @return
     */
    public List<SiteSimple> listSimpleSites(List<Integer> ids) {
        return siteDao.listSimpleSitesByIds(ids);
    }
}
