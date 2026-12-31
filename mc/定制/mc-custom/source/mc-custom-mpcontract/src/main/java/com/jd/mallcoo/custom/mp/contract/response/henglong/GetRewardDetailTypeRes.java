package com.jd.mallcoo.custom.mp.contract.response.henglong;
import java.util.List;

public class GetRewardDetailTypeRes {
    public int RecordCount;
    public List<RewardDetailType> RewardDetailTypeList;
    public int ReturnCode;
    public String ReturnMessage;
    public String ReturnTime;

    public int getRecordCount() {
        return RecordCount;
    }

    public void setRecordCount(int recordCount) {
        RecordCount = recordCount;
    }

    public List<RewardDetailType> getRewardDetailTypeList() {
        return RewardDetailTypeList;
    }

    public void setRewardDetailTypeList(List<RewardDetailType> rewardDetailTypeList) {
        RewardDetailTypeList = rewardDetailTypeList;
    }

    public int getReturnCode() {
        return ReturnCode;
    }

    public void setReturnCode(int returnCode) {
        ReturnCode = returnCode;
    }

    public String getReturnMessage() {
        return ReturnMessage;
    }

    public void setReturnMessage(String returnMessage) {
        ReturnMessage = returnMessage;
    }

    public String getReturnTime() {
        return ReturnTime;
    }

    public void setReturnTime(String returnTime) {
        ReturnTime = returnTime;
    }

    public static class RewardDetailType {
        public String RewardDetailTypeName;

        public String getRewardDetailTypeName() {
            return RewardDetailTypeName;
        }

        public void setRewardDetailTypeName(String rewardDetailTypeName) {
            RewardDetailTypeName = rewardDetailTypeName;
        }
    }
}


