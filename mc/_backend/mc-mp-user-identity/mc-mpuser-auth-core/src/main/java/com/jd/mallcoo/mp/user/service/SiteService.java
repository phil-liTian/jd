package com.jd.mallcoo.mp.user.service;

import com.jd.mallcoo.mp.user.dao.SiteDao;
import com.jd.mallcoo.mp.user.domain.SiteSimple;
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
}
