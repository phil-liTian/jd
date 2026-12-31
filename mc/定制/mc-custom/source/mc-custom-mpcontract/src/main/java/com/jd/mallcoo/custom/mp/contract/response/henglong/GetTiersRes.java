package com.jd.mallcoo.custom.mp.contract.response.henglong;
import java.util.List;

public class GetTiersRes {
    public int RecordCount;
    public List<Tier> TierList;
    public int ReturnCode;
    public String ReturnMessage;
    public String ReturnTime;

    public int getRecordCount() {
        return RecordCount;
    }

    public void setRecordCount(int recordCount) {
        RecordCount = recordCount;
    }

    public List<Tier> getTierList() {
        return TierList;
    }

    public void setTierList(List<Tier> tierList) {
        TierList = tierList;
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

    public static class Tier {
        public String TierCode;
        public String TierName;

        public String getTierCode() {
            return TierCode;
        }

        public void setTierCode(String tierCode) {
            TierCode = tierCode;
        }

        public String getTierName() {
            return TierName;
        }

        public void setTierName(String tierName) {
            TierName = tierName;
        }
    }
    
}



