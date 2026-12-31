package com.jd.mallcoo.invoicecenter.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/19 14:42
 * @desc : 文件描述
 */
public class TaygCreateInvoiceRequest {
    @JsonProperty("interface")
    public InterfaceStructure _interface;

    public TaygCreateInvoiceRequest(InterfaceStructure _interface) {
        this._interface = _interface;
    }

    public static class InterfaceStructure {
        @JsonProperty("globalInfo")
        public  GlobalInfoStructure globalInfo;
        @JsonProperty("returnStateInfo")
        public  ReturnStateInfoStructure returnStateInfo;
        @JsonProperty("Data")
        public  DataInfoStructure Data;

        public InterfaceStructure(GlobalInfoStructure globalInfo,
                                  ReturnStateInfoStructure returnStateInfo,
                                  DataInfoStructure data) {
            this.globalInfo = globalInfo;
            this.returnStateInfo = returnStateInfo;
            this.Data = data;
        }
    }

    public static class GlobalInfoStructure {
        @JsonProperty("appId")
        public String appId;
        @JsonProperty("interfaceId")
        public String interfaceId;
        @JsonProperty("interfaceCode")
        public  String interfaceCode;
        @JsonProperty("requestCode")
        public String requestCode;
        @JsonProperty("requestTime")
        public String requestTime;
        @JsonProperty("responseCode")
        public String responseCode;
        @JsonProperty("dataExchangeId")
        public String dataExchangeId;

        public GlobalInfoStructure(String appId, String interfaceId, String interfaceCode, String requestCode, String requestTime, String responseCode, String dataExchangeId) {
            this.appId = appId;
            this.interfaceId = interfaceId;
            this.interfaceCode = interfaceCode;
            this.requestCode = requestCode;
            this.requestTime = requestTime;
            this.responseCode = responseCode;
            this.dataExchangeId = dataExchangeId;
        }
    }

    public static class ReturnStateInfoStructure {
        @JsonProperty("returnCode")
        public  String returnCode;
        @JsonProperty("returnMessage")
        public  String returnMessage;

        public ReturnStateInfoStructure(String returnCode, String returnMessage) {
            this.returnCode = returnCode;
            this.returnMessage = returnMessage;
        }
    }

    public static class DataInfoStructure {
        @JsonProperty("dataDescription")
        public DataDescriptionStructure dataDescription;
        @JsonProperty("content")
        public  String content;
        @JsonProperty("contentKey")
        public String contentKey;

        public DataInfoStructure(DataDescriptionStructure dataDescription, String content, String contentKey) {
            this.dataDescription = dataDescription;
            this.content = content;
            this.contentKey = contentKey;
        }
    }

    public static class DataDescriptionStructure {
        @JsonProperty("zipCode")
        public String zipCode;

        public DataDescriptionStructure(String zipCode) {
            this.zipCode = zipCode;
        }
    }
}
