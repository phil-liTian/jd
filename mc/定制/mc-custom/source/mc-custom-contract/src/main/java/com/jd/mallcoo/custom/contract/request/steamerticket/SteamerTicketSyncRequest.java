package com.jd.mallcoo.custom.contract.request.steamerticket;

import com.jd.mallcoo.custom.contract.base.ICustomValidate;
import com.jdd.mallcoo.user.login.BaseRequest;
import java.util.List;

public class SteamerTicketSyncRequest extends BaseRequest implements ICustomValidate
{

    public String AppKey;

    public String ADDate;

    public String IeFlag;

    public String IePort;

    public String ShipCode;

    public String ShipType;

    public String Voyage;

    public List<Leader> Leaders;

    public List<Visitor> Visitors;

    @Override
    public String validate() {
        return null;
    }

    public static class Leader
    {
        public String TeamNo;

        public String Name;

        public String CardNo;

        public String Mobile;
    }

    public static class Visitor
    {
        public String CardNo;

        public String NameCh;

        public String Birthday;

        public String RoomNo;

        public String TeamNo;

        public String CardType;

        public String Mobile;

        public String NameEn;

        public String Remark;

        public String IdNum;

        public String Nationality;

        public String TicketCode;

        public String BookingNo;

        public String QrCode;

        public String AdTime;

        public String IeFlag;

        public String ShipCode;

        public String BarCode;
    }
}



