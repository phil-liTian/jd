<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>
            <customTable ref="customTab" v-model="searchData" :SearchFun="getOrderList">
                <template #SearchContent>
                    <el-form ref="form" label-width="170px" size="large">
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="用户Id">
                                    <el-input @keyup.native="UpNumber" @keydown.native="UpNumber"
                                        v-model="searchData.uid" clearable></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="手机">
                                    <el-input @keyup.native="UpNumber" @keydown.native="UpNumber"
                                        v-model="searchData.mobile" clearable></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="时间">
                                    <custom-date-time ref="orderTime" v-model="searchData" beginKey="startTime"
                                        endKey="endTime"></custom-date-time>
                                </el-form-item>
                            </el-col>
                        </el-row>
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="转出uid">
                                    <el-input @keyup.native="UpNumber" @keydown.native="UpNumber"
                                        v-model="searchData.acceptorUid" clearable></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="转出手机号">
                                    <el-input @keyup.native="UpNumber" @keydown.native="UpNumber"
                                        v-model="searchData.acceptorMobile" clearable></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="状态">
                                    <el-select v-model="searchData.status" clearable style="width:100%">
                                        <el-option v-for="item in examineStatusAll" :key="item.value"
                                            :label="item.label" :value="item.value">
                                        </el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                        </el-row>
                    </el-form>
                </template>

                <template #ActionBtn>
                    <el-button size="small" @click="Export()" type="primary">导 出</el-button>
                </template>

                <template #TableContent>
                    <el-table-column prop="ID" label="ID"></el-table-column>
                    <!-- <el-table-column prop="Uid" label="用户Id"></el-table-column> -->
                    <el-table-column prop="Mobile" label="手机号"></el-table-column>
                    <el-table-column prop="Bonus" label="积分"></el-table-column>
                    <el-table-column prop="AcceptorMobile" label="转出手机号"></el-table-column>
                    <!-- <el-table-column prop="AcceptorUid" label="转出uid"></el-table-column> -->
                    <el-table-column prop="BonusClearTime" label="积分过期时间"></el-table-column>
                    <el-table-column prop="GivingOrderNo" label="积分扣减单号"></el-table-column>
                    <el-table-column prop="AcceptOrderNo" label="积分受领单号"></el-table-column>
                    <el-table-column prop="CreateTime" label="转赠时间"></el-table-column>
                    <el-table-column prop="Status" label="状态"></el-table-column>
                    <!-- <el-table-column prop="taskName" label="任务名称"></el-table-column>
                  <el-table-column prop="taskImplementTime" width="180" label="任务执行时间"></el-table-column>
                  <el-table-column prop="finishCount" label="任务完成数（个）"></el-table-column>
                  <el-table-column prop="rewardGoldCoins" width="180" label="任务奖励金额（金币）"></el-table-column>
                  <el-table-column prop="examineStatusStr" label="状态"></el-table-column>
                  <el-table-column prop="examineName" label="审批人" show-overflow-tooltip></el-table-column>
                  <el-table-column prop="examineTime" label="审批完成时间" :formatter='dateFormat'></el-table-column> -->
                    <!-- <el-table-column prop="operation" label="操作">
                      <template slot-scope="{ row }">
                          <el-button type="text" size="small" @click="toPeopleList(row)"
                              v-if="row.examineStatus === 0 || row.examineStatus === 2">审核
                          </el-button>
                          <el-button type="text" size="small" @click="toPeopleList2(row)"
                              v-if="row.examineStatus === 1">查看审核明细</el-button>
                      </template>
                  </el-table-column> -->
                </template>
            </customTable>
        </div>
    </div>
</template>

<script>
import customTable from "@/components/customTable";
import customDateTime from "@/components/customDateTimeV2";
import { getOrderList, downloadOrderList } from "@/api/bonusTransfer";

import { exportExcelFromBase64 } from "@/utils/excel";
import { mapGetters } from "vuex";
import moment from "moment";

export default {
    components: {
        customTable,
        customDateTime
    },
    data() {
        return {
            searchData: {
                mobile: null,
                cardNo: null,
                memberId: null,
                status: null,
                startTime: moment(new Date()).add('day', -7).format('YYYY-MM-DD 00:00:00'),
                endTime: moment(new Date()).format('YYYY-MM-DD 23:59:59')
            },
            examineStatusAll: [
                {
                    value: 0,
                    label: '失败',
                },
                {
                    value: 1,
                    label: '正常',
                },
                {
                    value: 2,
                    label: '积分扣减失败',
                },
                {
                    value: 3,
                    label: '积分赠与失败',
                },
                {
                    value: 4,
                    label: '积分回滚失败',
                }
            ],
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        UpNumber(e) {
            this.searchData.taskId = e.target.value.replace(/[^\d]/g, '')
        },
        dateFormat(row, column) {
            if (row[column.property] !== null) {
                return moment(row[column.property]).format('YYYY-MM-DD HH:mm:ss')
            } else {
                return null
            }
        },
        async Export() {
            downloadOrderList(this.searchData).then(res => {
                exportExcelFromBase64(res, "积分转赠记录-" + this.$moment().format('YYYYMMDDHHmmss'));
            });
            // var name = "积分转赠记录-" + this.$moment().format('YYYYMMDDHHmmss');
            // var res = await downloadOrderList(this.searchData);
            // var bytes = window.atob(res),
            //     n = bytes.length,
            //     u8arr = new Uint8Array(n);
            // while (n--) {
            //     u8arr[n] = bytes.charCodeAt(n);
            // }
            // var blob = new Blob([u8arr], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
            // var a = document.createElement("a");
            // a.href = window.URL.createObjectURL(blob);
            // a.download = name;
            // document.body.appendChild(a);
            // a.click();
        },
        toPeopleList(row) {
            this.$router.push(`taskToPeopleList?mallID=${this.mallId}&date=${row.taskImplement}&t=${row.taskId}&status=0`);
        },
        toPeopleList2(row) {
            this.$router.push(`taskToPeopleList?mallID=${this.mallId}&date=${row.taskImplement}&t=${row.taskId}`);
        },
        getOrderList: getOrderList
    }
};
</script>
<style scoped>

</style>
