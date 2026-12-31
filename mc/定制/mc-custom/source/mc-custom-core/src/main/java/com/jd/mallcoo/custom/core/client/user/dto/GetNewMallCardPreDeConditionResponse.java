package com.jd.mallcoo.custom.core.client.user.dto;

import java.util.List;

public class GetNewMallCardPreDeConditionResponse {
            public Long UserID;
            public String CardNo;
            public String Mobile;
            public String StartTime;
            public String EndTime;
            public String RunTime;
            public Long CardTypeBeforeID;
            public String TitleBefore;
            public Long CardTypeAfterID;
            public String TitleAfter;
            public Boolean IsDe;
            public List<MallCardPreDeDetail> MallCardPreDeDetailList;
            public String Remark;
            public Long GradeChangeRuleID;
            public Long ConditionValue;
            public Double MallCardConditionValue;
            public Long DeGradeCondition;
            public String GradingPlannedSpeed;
}
