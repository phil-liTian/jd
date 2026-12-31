<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>
                    {{ this.$route.meta.title }}
                </h1>
            </div>
            <customTable ref="customTab" v-model="searchData" :SearchFun="getLeaseOrderList" :ResetFun="resetFun">
                <template #SearchContent>
                    <el-form ref="form" label-width="170px" size="large">
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="物品名称">
                                    <el-input placeholder="物品名称" v-model="searchData.itemTitle" clearable></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="设备编号">
                                    <el-input placeholder="设备编号" v-model="searchData.deviceNo" clearable></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="订单编号">
                                    <el-input placeholder="订单编号" v-model="searchData.orderNo" clearable></el-input>
                                </el-form-item>
                            </el-col>
                        </el-row>
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="手机号">
                                    <el-input placeholder="手机号" v-model="searchData.mobile" clearable></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="订单状态">
                                    <el-select v-model="searchData.orderStatus" clearable placeholder="订单状态"
                                        style="width: 100%">
                                        <el-option v-for="item in orderStatusType" :key="item.value" :label="item.label"
                                            :value="item.value">
                                        </el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="租借时间">
                                    <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="timeStart"
                                        endKey="timeEnd"></custom-date-time>
                                </el-form-item>
                            </el-col>
                        </el-row>
                    </el-form>
                </template>

                <template #ActionBtn>
                    <el-button plain size="small" v-if="checkPermission('HJLeaseItemOrderExport')" @click="Export()"
                        type="primary">订单导出</el-button>
                </template>

                <template #TableContent>
                    <el-table-column prop="orderNo" width="160" label="订单编号"></el-table-column>
                    <el-table-column prop="refOrderNo" width="160" label="外部单号"></el-table-column>
                    <el-table-column prop="itemTitle" width="160" label="物品名称"></el-table-column>
                    <el-table-column prop="deviceType" width="130" label="物品类型">
                        <template slot-scope="{ row }">
                            <el-tag effect="plain" :type="deviceTypeCssInit(row.deviceType)">{{
                        row.deviceTypeStr
                    }}</el-tag>
                        </template>
                    </el-table-column>
                    <el-table-column prop="deviceNo" width="150" label="设备编号"></el-table-column>
                    <el-table-column prop="subDeviceNo" width="150" label="设备ID">
                        <template slot-scope="{ row }">
                            <span> {{ row.deviceType == 4 ? row.cabinetNo : row.subDeviceNo }}</span>
                        </template>
                    </el-table-column>
                    <el-table-column prop="mobile" width="120" label="会员手机号"></el-table-column>
                    <el-table-column prop="cardTitle" width="120" label="会员卡等级"></el-table-column>
                    <el-table-column prop="startTime" width="160" label="租借时间"></el-table-column>
                    <el-table-column prop="payAmount" width="100" label="押金金额">
                        <template slot-scope="{ row }">
                            <span> {{ row.payAmount }}</span>
                        </template>
                    </el-table-column>
                    <el-table-column prop="payTime" width="160" label="押金支付时间"></el-table-column>

                    <el-table-column prop="endTime" width="160" label="归还时间"></el-table-column>
                    <el-table-column prop="useMinutes" width="100" label="使用时长"></el-table-column>
                    <el-table-column prop="ufOrderAmount" width="100" label="应付金额"></el-table-column>
                    <el-table-column prop="hasMemberDiscount" width="100" label="权益抵扣">
                        <template slot-scope="{ row }">
                            <span> {{ row.hasMemberDiscount ? (row.discountDuration > 0 ? row.discountDuration + "分钟" : row.discountAmount + "元") : "-" }}</span>
                        </template>
                    </el-table-column>
                    <el-table-column prop="bonusDeductionAmount" width="100" label="积分抵扣金额"></el-table-column>
                    <el-table-column prop="totalDeductionAmount" width="100" label="总优惠金额"></el-table-column>
                    <el-table-column prop="ufPayAmount" width="100" label="实缴金额"></el-table-column>
                    <el-table-column prop="remarks" width="100" label="备注"></el-table-column>

                    <el-table-column prop="orderStatus" width="160" label="状态">
                        <template slot-scope="{ row }">
                            <el-tag :type="orderStatusCssInit(row.orderStatus)">{{
                        row.orderStatusStr
                    }}</el-tag>
                        </template>
                    </el-table-column>

                    <el-table-column prop="operation" width="140" label="操作" fixed="right">
                        <template slot-scope="{ row }">
                            <el-button type="text" size="small" @click="showLogs(row.id)">查看日志 </el-button>
                            <el-button type="text" size="small"
                                v-if="row.orderStatus == 6 && checkPermission('HJLeaseItemOrderLoss')"
                                @click="lossItem(row.id)">标记遗失
                            </el-button>
                            <el-button type="text" size="small"
                                v-if="row.orderStatus == 6 && checkPermission('HJLeaseItemOrderRemand')"
                                @click="showRemandOrderDialog(row.id)">订单完结
                            </el-button>
                            <el-button type="text" size="small"
                                v-if="row.orderStatus == 7 && checkPermission('HJLeaseItemOrderRemand')"
                                @click="showRemandOrderDialog(row.id)">订单完结
                            </el-button>
                            <el-button type="text" size="small"
                                v-if="row.orderStatus == 5 && checkPermission('HJLeaseItemOrderRemand')"
                                @click="finishItem(row.id)">订单完结
                            </el-button>
                        </template>
                    </el-table-column>

                </template>

            </customTable>
        </div>


        <el-dialog title="日志记录" :visible.sync="dialogLogVisible">
            <el-table :data="logsData">
                <el-table-column property="operatorTime" label="操作时间" width="200">
                    <template slot-scope="{ row }">
                        {{ $moment(row.operatorTime).format("YYYY-MM-DD HH:mm:ss") }}
                    </template>
                </el-table-column>
                <el-table-column property="operatorName" label="操作人" width="200"></el-table-column>
                <el-table-column property="remarks" label="操作内容"></el-table-column>
            </el-table>
        </el-dialog>

        <el-dialog :visible.sync="dialogFormVisible" title="手动完结">
            <el-form :model="dialogForm" label-position="right" label-width="190px" ref="dialogForm" :rules="rules">

                <el-form-item label="归还时间：" prop="endTime" style="width: 700px">
                    <el-date-picker v-model="dialogForm.endTime" value-format="yyyy-MM-dd HH:mm:ss" type="datetime" placeholder="选择日期时间">
                    </el-date-picker>
                </el-form-item>



                <el-form-item>
                    <el-button type="primary" @click="remandItem()">保存</el-button>
                    <el-button @click="dialogFormVisible = false">取消</el-button>
                </el-form-item>
            </el-form>
        </el-dialog>

    </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";

import { mapGetters } from "vuex";
import {
    GetLeaseOrderList,
    GetLeaseOrderLogs,
    LossByAdmin,
    RemandByAdmin
} from "@/api/hj-lease-api";

export default {
    components: {
        customTable,
        customDateTime
    },

    data() {
        return {
            logsData:[],
            dialogFormVisible: false,
            dialogForm: {
                id: 0,
                endTime: ""
            },
            rules: {
                endTime: [{ required: true, message: "请选择物品归还时间", trigger: "blur" }],
            },
            dialogLogVisible: false,
            searchData: {
                itemTitle: "",
                deviceType: null,
                orderStatus: null,
                deviceNo: "",
                orderNo: "",
                mobile: "",
                timeStart: "",
                timeEnd: ""
            },
            orderStatusType: [
                {
                    value: 1,
                    label: "交易完成"
                },
                {
                    value: 2,
                    label: "交易关闭"
                },
                {
                    value: 3,
                    label: "需归还，待支付押金"
                },
                {
                    value: 4,
                    label: "无需归还，待支付费用"
                },
                {
                    value: 5,
                    label: "待出借"
                },
                {
                    value: 6,
                    label: "已出借，待归还"
                },
                {
                    value: 7,
                    label: "已归还，待支付使用费"
                },
                {
                    value: 8,
                    label: "使用费支付中"
                },
                {
                    value: 9,
                    label: "押金退款中"
                },
                {
                    value: 10,
                    label: "押金退款失败"
                },
                {
                    value: 11,
                    label: "遗失"
                }
            ],
            deviceTypes: [
                {
                    value: 1,
                    label: "车"
                }
            ],
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {

    },
    methods: {
        getLeaseOrderList: GetLeaseOrderList,
        Export() {
            let data = { ...this.searchData };
            let dataList = Object.entries(data);
            let _resResult = dataList.map(item => {
                if (item[1]) {
                    return item[0] + "=" + item[1];
                } else {
                    return "";
                }
            });
            _resResult = _resResult.filter(item => item);
            let parm = _resResult.join("&");
            window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/HJLease/ExportLeaseOrderList?${parm}`;
        },
        deviceTypeCssInit(status) {
            switch (status) {
                case 1:
                    return "success";
                case 2:
                    return "info";
                case 3:
                    return "warning";
                case 4:
                    return "danger";
                case 5:
                    return "";
                default:
                    return "";
            }
        },
        typeCssInit(status) {
            switch (status) {
                case 1:
                    return "success";
                case 0:
                    return "info";
                default:
                    return "";
            }
        },
        returnTypeInit(status) {
            switch (status) {
                case 0:
                    return "无需归还";
                case 1:
                    return "需要归还";
                default:
                    return "-";
            }
        },
        billingTypeInit(status) {
            switch (status) {
                case 0:
                    return "免费租借";
                case 1:
                    return "收费租借";
                default:
                    return "-";
            }
        },
        orderStatusCssInit(status) {
            switch (status) {
                case 1:
                    return "success";
                case 2:
                    return "info";
                default:
                    return "";
            }
        },
        showLogs(oid) {
            GetLeaseOrderLogs({ id: oid }).then(response => {
                if (response.m == 1 && response.d) {
                    if (response.d.bizCode == 1) {
                        this.logsData = response.d.data;
                        this.dialogLogVisible = true;
                    } else {
                        this.$message.error(response.d.msg || "网络异常，请稍后重试");
                    }
                } else {
                    this.$message.error(response.e || "网络异常，请稍后重试");
                }
            });
        },
        lossItem(roid) {
            var self = this;
            self
                .$confirm("此操作会将该订单标记为遗失, 是否确认?", "提示", {
                    confirmButtonText: "确定",
                    cancelButtonText: "取消",
                    type: "warning"
                })
                .then(() => {
                    LossByAdmin({ id: roid }).then(response => {
                        if (response.m == 1) {
                            if (response.d.bizCode == 1 && response.d.data) {
                                self.$message({
                                    message: "标记遗失成功",
                                    type: "success",
                                    onClose: () => {
                                        self.$refs.customTab.getList();
                                    }
                                });
                            } else {
                                self.$message.error(response.d.msg);
                            }
                        } else {
                            self.$message.error(response.e);
                        }
                    });
                })
                .catch(() => { });
        },
        finishItem(roid) {
            var self = this;
            self
                .$confirm("此操作会将该订单手动归还完结, 是否确认?", "提示", {
                    confirmButtonText: "确定",
                    cancelButtonText: "取消",
                    type: "warning"
                })
                .then(() => {
                    RemandByAdmin({ id: roid }).then(response => {
                        if (response.m == 1) {
                            if (response.d.bizCode == 1 && response.d.data) {
                                self.$message({
                                    message: "订单归还成功",
                                    type: "success",
                                    onClose: () => {
                                        self.$refs.customTab.getList();
                                    }
                                });
                            } else {
                                self.$message.error(response.d.msg);
                            }
                        } else {
                            self.$message.error(response.e);
                        }
                    });
                })
                .catch(() => { });
        },
        remandItem() {
            var self = this;
            RemandByAdmin( self.dialogForm ).then(response => {
                        if (response.m == 1) {
                            if (response.d.bizCode == 1 && response.d.data) {
                                self.$message({
                                    message: "订单归还成功",
                                    type: "success",
                                    onClose: () => {
                                        self.dialogFormVisible = false;
                                        self.$refs.customTab.getList();
                                    }
                                });
                            } else {
                                self.$message.error(response.d.msg);
                            }
                        } else {
                            self.$message.error(response.e);
                        }
                    });
        },
        showRemandOrderDialog(roid) {
            this.dialogFormVisible = true;
            this.dialogForm = {
                id: roid,
                endTime: ""
            }
        },
        resetFun() {
            this.searchData = {
                itemTitle: "",
                deviceType: null,
                orderStatus: null,
                deviceNo: "",
                orderNo: "",
                mobile: "",
                timeStart: "",
                timeEnd: ""
            }
        },

    },

}
</script>

<style scoped></style>