package com.jd.mallcoo.custom.contract.request.yishidan;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

import java.util.List;

public class UseByVCodesRequest extends BaseMallIDRequest {

    private List<UseInfo> useInfoList;

    public List<UseInfo> getUseInfoList() {
        return useInfoList;
    }

    public void setUseInfoList(List<UseInfo> useInfoList) {
        this.useInfoList = useInfoList;
    }

    public static class UseInfo {
        private String vCode;
        public String getvCode() {
            return vCode;
        }
        public void setvCode(String vCode){
                this.vCode = vCode;
        }
    }
}
