package com.jd.mallcoo.custom.mp.contract.dto.wuyue;


public class MonCardInfo {

    private String username;
    private String usergroupname ;
    private String plate;
    private String phone ;
    private String parkingspacecode ;
    private String validstarttime ;
    private String validendtime ;
    private Double price;

    public String getUsername() {
        return username;
    }

    public void setUsername(String username) {
        this.username = username;
    }

    public String getUsergroupname() {
        return usergroupname;
    }

    public void setUsergroupname(String usergroupname) {
        this.usergroupname = usergroupname;
    }

    public String getPlate() {
        return plate;
    }

    public void setPlate(String plate) {
        this.plate = plate;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getParkingspacecode() {
        return parkingspacecode;
    }

    public void setParkingspacecode(String parkingspacecode) {
        this.parkingspacecode = parkingspacecode;
    }

    public String getValidstarttime() {
        return validstarttime;
    }

    public void setValidstarttime(String validstarttime) {
        this.validstarttime = validstarttime;
    }

    public String getValidendtime() {
        return validendtime;
    }

    public void setValidendtime(String validendtime) {
        this.validendtime = validendtime;
    }

    public Double getPrice() {
        return price;
    }

    public void setPrice(Double price) {
        this.price = price;
    }
}
