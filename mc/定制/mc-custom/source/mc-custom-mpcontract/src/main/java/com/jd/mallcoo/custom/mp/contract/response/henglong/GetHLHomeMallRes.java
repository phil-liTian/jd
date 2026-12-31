package com.jd.mallcoo.custom.mp.contract.response.henglong;
import java.util.List;

public class GetHLHomeMallRes {
    private String TicketPictureCert;
    private List<HengLongGroup> HengLongGroup;
    private List<TierModel> TierList;

    public String getTicketPictureCert() {
        return TicketPictureCert;
    }

    public void setTicketPictureCert(String ticketPictureCert) {
        TicketPictureCert = ticketPictureCert;
    }

    public List<HengLongGroup> getHengLongGroup() {
        return HengLongGroup;
    }

    public void setHengLongGroup(List<HengLongGroup> hengLongGroup) {
        HengLongGroup = hengLongGroup;
    }

    public List<TierModel> getTierList() {
        return TierList;
    }

    public void setTierList(List<TierModel> tierList) {
        TierList = tierList;
    }

    public static class HengLongGroup {
        private int MallID;
        private String MallName;
        private Integer MallCode;

        public int getMallID() {
            return MallID;
        }

        public void setMallID(int mallID) {
            MallID = mallID;
        }

        public String getMallName() {
            return MallName;
        }

        public void setMallName(String mallName) {
            MallName = mallName;
        }

        public Integer getMallCode() {
            return MallCode;
        }

        public void setMallCode(Integer mallCode) {
            MallCode = mallCode;
        }
    }

    public static class TierModel {
        private String TierCode;
        private String TierName;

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

