<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>
                    {{ this.$route.meta.title }}
                </h1>
            </div>
            <customTable ref="customTab" v-model="searchData" :SearchFun="getVenueOrderList" :ResetFun="resetFun">
                <template #SearchContent>
                    <el-form ref="form" label-width="170px" size="large">
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="场馆编号">
                                    <el-input placeholder="场馆编号" v-model="searchData.venueNo" clearable></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="用户手机号">
                                    <el-input placeholder="用户手机号" v-model="searchData.mobile" clearable></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="订单状态">
                                    <el-select placeholder="订单状态" v-model="searchData.status" style="width:100%"
                                        clearable>
                                        <el-option v-for="item in statusTypes" :key="item.value" :label="item.label"
                                            :value="item.value"></el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                        </el-row>
                    </el-form>
                </template>

                <template #ActionBtn>
                    <el-button plain size="small" v-if="checkPermission('IFC_VenueOrderExport')" @click="Export()"
                        type="primary">订单导出</el-button>
                </template>


                <template #TableContent>
                    <el-table-column prop="recordNo" label="订单编号"></el-table-column>
                    <el-table-column prop="venueNo" label="场馆编号"></el-table-column>
                    <el-table-column prop="venueTitle" width="200" label="场馆名称"></el-table-column>
                    <el-table-column prop="userID" label="用户ID"></el-table-column>
                    <el-table-column prop="cardNo" label="用户卡号"></el-table-column>
                    <el-table-column prop="mobile" label="用户手机号"></el-table-column>
                    <el-table-column prop="bonus" width="80" label="使用积分"></el-table-column>
                    <el-table-column prop="time" width="200" label="预约时间">
                        <template slot-scope="{ row }">
                            <span>{{ $moment(row.appointmentDate).format("YYYY-MM-DD") }} {{
                        appointmentTimeToString(row.appointmentStartTime) }}-{{
                        appointmentTimeToString(row.appointmentEndTime) }}</span>
                        </template>
                    </el-table-column>
                    <el-table-column prop="status" label="订单状态">
                        <template slot-scope="{ row }">
                            <el-tag :type="orderStatusCssInit(row.status)">{{ orderStatusStrInit(row.status) }}</el-tag>
                        </template>
                    </el-table-column>
                    <el-table-column prop="operation" label="操作" fixed="right">
                        <template slot-scope="{ row }">
                            <el-button v-if="row.status == 0" type="text" size="small"
                                @click="showEditDialog(row.id)">管理员审核
                            </el-button>
                            <el-button v-if="row.status == 2 || row.status == 1" type="text" size="small"
                                @click="showRemark(row.id)">查看审核记录 </el-button>
                        </template>
                    </el-table-column>
                </template>
            </customTable>
        </div>

        <el-dialog title="审核记录" :visible.sync="dialogLogVisible">
            <el-form :model="dialogLogFormData" label-width="180px" ref="dialogLogFormData">
                <el-form-item label="审核人ID：" prop="updatorId" class="wd-700">
                    {{ dialogLogFormData.updatorId }}
                </el-form-item>
                <el-form-item label="审核人：" prop="updator" class="wd-700">
                    {{ dialogLogFormData.updator }}
                </el-form-item>
                <el-form-item label="审核时间：" prop="updateTime" class="wd-700">
                    {{ $moment(dialogLogFormData.updateTime).format("YYYY-MM-DD HH:mm:ss") }}
                </el-form-item>
                <el-form-item label="审核结果：" prop="remark" class="wd-700">
                    {{ dialogLogFormData.status == 1 ? "通过" : "驳回" }}
                </el-form-item>

                <el-form-item v-if="dialogLogFormData.status != 1" label="驳回原因：" prop="remark" class="wd-700">
                    {{ dialogLogFormData.remark }}
                </el-form-item>
            </el-form>
        </el-dialog>

        <el-dialog title="审核管理" :visible.sync="isShowEditDialog" width="60%" v-if="isShowEditDialog">
            <el-form :model="dialogFormData" label-width="180px" ref="dialogFormData">
                <el-form-item label="审核结果：">
                    <el-radio-group v-model="dialogFormData.status">
                        <el-radio :label="1">通过</el-radio>
                        <el-radio :label="2">驳回</el-radio>
                    </el-radio-group>
                </el-form-item>
                <el-form-item label="驳回原因：" v-if="dialogFormData.status == 2" prop="remark"
                    :rules="[{ required: true, message: '请填写驳回原因', trigger: 'blur' }]">
                    <el-input type="textarea" :rows="5" placeholder="请填写驳回原因" v-model="dialogFormData.remark">
                    </el-input>
                </el-form-item>
            </el-form>
            <div slot="footer" class="dialog-footer">
                <el-button @click="isShowEditDialog = false">取 消</el-button>
                <el-button type="primary" @click="submitForm()">确认</el-button>
            </div>
        </el-dialog>

    </div>
</template>

<script>
import customTable from '@/components/customTableV2';
import { mapGetters } from "vuex"

import {
    GetVenueOrderList,
    GetVenueOrderRemark,
    ChangeVenueOrderStatus
} from "@/api/ifc-api";
export default {
    components: {
        customTable
    },
    data() {
        return {
            dialogLogVisible: false,
            dialogLogFormData: {},
            isShowEditDialog: false,
            dialogFormData: {},
            searchData: {
                status: null,
                venueNo: "",
                mobile: "",
            },
            statusTypes: [
                {
                    value: 0,
                    label: "待审核"
                },
                {
                    value: 1,
                    label: "已审核"
                },
                {
                    value: 2,
                    label: "已驳回"
                },
                {
                    value: 3,
                    label: "已取消"
                }
            ],
        }
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {

    },
    methods: {
        getVenueOrderList: GetVenueOrderList,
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
            window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/IFC/ExportVenueOrderList?${parm}`;
        },
        insertStr(source, start, newStr) {
            return source.slice(0, start) + newStr + source.slice(start)
        },
        appointmentTimeToString(time) {
            var timeStr = time + "";
            if (timeStr.length >= 2) {
                timeStr = this.insertStr(timeStr, timeStr.length - 2, ':') // 2020:0808
                return timeStr.padStart(5, '0') // 自动前补零
            }
            return "";
        },
        orderStatusCssInit(status) {
            if (status == 1) return "success";
            else if (status == 2) return "danger";
            else return "info";
        },
        orderStatusStrInit(status) {
            var txt = "";
            this.statusTypes.forEach(e => {
                if (e.value == status) {
                    txt = e.label;
                }
            });
            return txt;
        },
        showEditDialog(oid) {
            this.dialogFormData.id = oid;
            this.isShowEditDialog = true;
        },
        submitForm() {
            this.$refs.dialogFormData.validate(valid => {
                if (valid) {
                    this.dialogFormData.mallId = this.mallId;
                    ChangeVenueOrderStatus(this.dialogFormData).then(res => {
                        if (res.m == 1) {
                            if (res.d.bizCode == 1) {
                                this.$message({
                                    message: "审核成功",
                                    type: "success",
                                    onClose: () => {
                                        window.location.reload();
                                    }
                                });
                            } else {
                                this.$message.error(res.d.msg);
                            }
                        } else {
                            this.$message.error(res.m);
                        }
                    });
                } else {
                    return false;
                }
            });
        },
        showRemark(oid) {
            GetVenueOrderRemark({ id: oid }).then(response => {
                if (response.m == 1 && response.d) {
                    if (response.d.bizCode == 1) {
                        this.dialogLogFormData = response.d.data;
                        this.dialogLogVisible = true;
                    } else {
                        this.$message.error(response.d.msg || "网络异常，请稍后重试");
                    }
                } else {
                    this.$message.error(response.e || "网络异常，请稍后重试");
                }
            });
        },
        resetFun() {
            this.searchData = {
                venueNo: "",
                mobile: "",
                status: null
            };
        }
    }
};
</script>
<style lang="scss" scoped></style>