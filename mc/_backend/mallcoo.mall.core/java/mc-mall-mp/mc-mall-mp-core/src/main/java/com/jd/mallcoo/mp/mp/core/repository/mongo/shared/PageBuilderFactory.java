package com.jd.mallcoo.mp.mp.core.repository.mongo.shared;

import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.PageBuilderV2;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.PagePrepareHelper;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.PagePublishHelper;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.PageSaveHelper;
import com.jd.mallcoo.mp.mp.core.business.PageBuildV2.ViewModel.PageJsonSettings;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

@Service
public class PageBuilderFactory {

    @Autowired
    private PageSaveHelper pageSaveHelper;

    @Autowired
    private PagePublishHelper pagePublishHelper;

    @Autowired
    private PagePrepareHelper pagePrepareHelper;

    // 工厂方法，每次返回新的 builder
    public PageBuilderV2 create(Long mallID, Long userID, String userName,
                                PageJsonSettings settings, String appId) {
        PageBuilderV2 builder = new PageBuilderV2(mallID, userID, userName, settings, appId);

        // 手动设置 helper
        builder.setPageSaveHelper(pageSaveHelper);
        builder.setPagePublishHelper(pagePublishHelper);
        builder.setPagePrepareHelper(pagePrepareHelper);

        return builder;
    }
}
