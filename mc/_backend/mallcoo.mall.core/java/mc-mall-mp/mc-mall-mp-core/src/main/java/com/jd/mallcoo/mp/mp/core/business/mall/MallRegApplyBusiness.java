package com.jd.mallcoo.mp.mp.core.business.mall;

import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

@Slf4j
@Service
public class MallRegApplyBusiness {

    @Autowired
    private MallInitHelper mallInitHelper;

    @Autowired
    private MallConfigHelper mallConfigHelper;

    @Autowired
    private MallGroupHelper mallGroupHelper;

    public static final String BONUS_GUIDE_CONST = MallInitHelper.BONUS_GUIDE_CONST;

    public MallInitResult mallInit(boolean isTest, long mid, long mallApplyId, Object pageJsonSettings, long updatorId, String updator) {
        return mallInitHelper.mallInit(isTest, mid, mallApplyId, pageJsonSettings, updatorId, updator);
    }

    public MallInitResult mallInit2(long mid, Object pageJsonSettings, boolean isTest, int crmType, long updatorId, String updator) {
        return mallInitHelper.mallInit2(mid, pageJsonSettings, isTest, crmType, updatorId, updator);
    }

    public static class MallInitResult {
        private final boolean success;
        private final String message;

        public MallInitResult(boolean success, String message) {
            this.success = success;
            this.message = message;
        }

        public static MallInitResult success() {
            return new MallInitResult(true, "");
        }

        public static MallInitResult fail(String message) {
            return new MallInitResult(false, message);
        }

        public boolean isSuccess() {
            return success;
        }

        public String getMessage() {
            return message;
        }
    }
}