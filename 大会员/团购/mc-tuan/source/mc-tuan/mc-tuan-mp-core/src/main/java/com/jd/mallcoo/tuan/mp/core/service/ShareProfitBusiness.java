package com.jd.mallcoo.tuan.mp.core.service;

import com.jd.mallcoo.tuan.common.Pager;
import com.jd.mallcoo.tuan.mp.contract.request.ShareProfitListRequest;
import com.jd.mallcoo.tuan.mp.core.repository.mongo.TuanShareDetailRepository;
import com.jd.mallcoo.tuan.pojo.mongo.TuanShareDetail;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

@Service
public class ShareProfitBusiness {

    @Autowired
    private TuanShareDetailRepository tuanShareDetailRep;

    public Pager<TuanShareDetail> getShareList(ShareProfitListRequest request) {
        return tuanShareDetailRep.getShareList(request);
    }
}
