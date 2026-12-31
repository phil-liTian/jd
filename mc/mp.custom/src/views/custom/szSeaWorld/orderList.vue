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
                            <el-col :span="8">
                                <el-form-item label="会员卡号">
                                    <el-input @keyup.native="UpNumber" @keydown.native="UpNumber"
                                        v-model="searchData.cardNo" clearable></el-input>
                                </el-form-item>
                            </el-col>
                        </el-row>
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="大会员Id">
                                    <el-input @keyup.native="UpNumber" @keydown.native="UpNumber"
                                        v-model="searchData.memberId" clearable></el-input>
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
                    <el-table-column prop="MemberId" label="大会员ID"></el-table-column>
                    <el-table-column prop="Mobile" label="手机号"></el-table-column>
                    <el-table-column prop="Bonus" label="获得积分数量"></el-table-column>
                    <el-table-column prop="TrdPoint" label="消耗荟豆数量"></el-table-column>
                    <el-table-column prop="TrdOrderNo" label="订单号"></el-table-column>
                    <el-table-column prop="TrdOrderHisCode" label="流水号"></el-table-column>
                    <el-table-column prop="CreateTime" label="兑换时间"></el-table-column>
                    <el-table-column prop="Status" label="兑换状态"></el-table-column>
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
import { getBonusExchangeOrderList, downloadBonusExchangeOrderList } from "@/api/szSeaWorld-api";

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
        Export() {
            downloadBonusExchangeOrderList(this.searchData).then(res => {
                exportExcelFromBase64(res, "荟豆兑换积分-订单列表-" + this.$moment().format('YYYYMMDDHHmmss'));
            });
        },
        toPeopleList(row) {
            this.$router.push(`taskToPeopleList?mallID=${this.mallId}&date=${row.taskImplement}&t=${row.taskId}&status=0`);
        },
        toPeopleList2(row) {
            this.$router.push(`taskToPeopleList?mallID=${this.mallId}&date=${row.taskImplement}&t=${row.taskId}`);
        },
        getOrderList: getBonusExchangeOrderList
    }
};
</script>
<style scoped>

</style>
