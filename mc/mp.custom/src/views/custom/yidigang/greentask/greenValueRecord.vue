<template>
    <customLayout>
        <customTable downloadUrl="/YiDiGangMp/DownloadgetGreenValueRecord" ref="customTab" v-model="searchData"
            :SearchFun="queryList">
            <template #SearchContent>
                <el-form ref="form" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="6">
                            <el-form-item label="会员手机号">
                                <el-input placeholder="会员手机号" v-model="searchData.mobile" clearable></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="6">
                            <el-form-item label="会员卡号">
                                <el-input placeholder="会员卡号" v-model="searchData.cardNo" clearable></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="6">
                            <el-form-item label="会员卡等级">
                                <el-select v-model="searchData.cardTypeID" style="width: 100%" clearable
                                    placeholder="请选择">
                                    <el-option v-for="item in cardList" :key="item.ID" :label="item.Title"
                                        :value="item.ID">
                                    </el-option>
                                </el-select>
                            </el-form-item>
                        </el-col>
                        <el-col :span="6">
                            <el-form-item label="领取时间">
                                <custom-date-time ref="orderTime" v-model="searchData" beginKey="begin"
                                    endKey="end"></custom-date-time>
                            </el-form-item>
                        </el-col>
                    </el-row>
                    <el-row>
                        <el-col :span="6">
                            <el-form-item label="任务名称">
                                <el-input placeholder="任务名称" v-model="searchData.taskName" clearable></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="6">
                            <el-form-item label="任务类型">
                                <el-select v-model="searchData.taskType" style="width: 100%" clearable
                                    placeholder="请选择">
                                    <el-option v-for="item in taskType" :key="item.id" :label="item.name"
                                        :value="item.id">
                                    </el-option>
                                </el-select>
                            </el-form-item>
                        </el-col>
                        <el-col :span="6">
                            <el-form-item label="绿意值状态">
                                <el-select v-model="searchData.status" style="width: 100%" clearable placeholder="请选择">
                                    <el-option v-for="item in StatusList" :key="item.id" :label="item.txt"
                                        :value="item.id">
                                    </el-option>
                                </el-select>
                            </el-form-item>
                        </el-col>
                        <el-col :span="6">
                            <el-form-item label="触发时间">
                                <custom-date-time ref="orderTime" v-model="searchData" beginKey="recordTimeBegin"
                                    endKey="recordTimeEnd"></custom-date-time>
                            </el-form-item>
                        </el-col>
                    </el-row>
                </el-form>
            </template>

            <template #TableContent>
                <el-table-column prop="id" label="id"></el-table-column>
                <el-table-column prop="userId" label="用户id"></el-table-column>
                <el-table-column prop="cardNo" label="会员卡号"></el-table-column>
                <el-table-column prop="mobile" label="手机号"></el-table-column>
                <el-table-column prop="cardTitle" label="卡等级"></el-table-column>
                <el-table-column prop="value" label="绿意值"></el-table-column>
                <el-table-column prop="collectionTime" label="领取时间"></el-table-column>
                <el-table-column prop="status" label="绿意值状态">
                    <template slot-scope="{ row }"> {{ row.status | Status }} </template>
                </el-table-column>
                <el-table-column prop="name" label="绿意值类型">
                    <template slot-scope="{ row }"> {{ row.taskType | task_type }} </template>
                </el-table-column>
                <el-table-column prop="taskName" label="任务名称"></el-table-column>
                <el-table-column prop="recordTime" label="触发时间"></el-table-column>

                <el-table-column prop="operation" label="操作">
                    <template slot-scope="{ row }">
                        <el-button type="text" size="small" @click="Detail(row)">详情</el-button>
                    </template>
                </el-table-column>
            </template>
        </customTable>
        <el-dialog :visible.sync="showDetail" width="40%" title="详情">
            <el-descriptions title="基本信息">
                <el-descriptions-item label="用户名">{{ DetailRow.userName }}</el-descriptions-item>
                <el-descriptions-item label="用户id">{{ DetailRow.userId }}</el-descriptions-item>
                <el-descriptions-item label="手机号">{{ DetailRow.mobile }}</el-descriptions-item>
                <el-descriptions-item label="会员卡号">{{ DetailRow.cardNo }}</el-descriptions-item>
                <el-descriptions-item label="会员卡等级">{{ DetailRow.cardTitle }}</el-descriptions-item>
            </el-descriptions>
            <el-descriptions title="任务信息">
                <el-descriptions-item label="任务名称">{{ DetailRow.taskName }}</el-descriptions-item>
                <el-descriptions-item label="任务类型">{{ DetailRow.taskType | task_type }}</el-descriptions-item>
                <el-descriptions-item label="记录时间">{{ DetailRow.recordTime }}</el-descriptions-item>
                <el-descriptions-item label="奖励绿意值">{{ DetailRow.value }}</el-descriptions-item>
                <el-descriptions-item label="状态">{{ DetailRow.status | Status }}</el-descriptions-item>
                <el-descriptions-item v-if="DetailRow.status == 1" label="领取时间">{{
            DetailRow.collectionTime
        }}</el-descriptions-item>
            </el-descriptions>
            <el-descriptions v-if="DetailRow.taskType == 1" title="员工认证">
                <el-descriptions-item label="公司id">{{ DetailRow.greenDetail.companyId }}</el-descriptions-item>
                <el-descriptions-item label="公司名称">{{ DetailRow.greenDetail.cnName }}</el-descriptions-item>
                <el-descriptions-item label="公司英文名">{{ DetailRow.greenDetail.enName }}</el-descriptions-item>
                <el-descriptions-item label="邮箱">{{ DetailRow.greenDetail.email }}</el-descriptions-item>
            </el-descriptions>
            <el-descriptions v-if="DetailRow.taskType == 2" title="助力分享">
                <el-descriptions-item label="类型">{{ DetailRow.greenDetail.type == 1 ? "分享获得" : "助力获得"
                    }}</el-descriptions-item>
                <el-descriptions-item v-if="DetailRow.greenDetail.type == 1" label="助力人id">{{
            DetailRow.greenDetail.userId
        }}</el-descriptions-item>
                <el-descriptions-item v-if="DetailRow.greenDetail.type == 1" label="助力人名称">{{
            DetailRow.greenDetail.userName
        }}</el-descriptions-item>
                <el-descriptions-item v-if="DetailRow.greenDetail.type == 2" label="被助力人id">{{
            DetailRow.greenDetail.userId
        }}</el-descriptions-item>
                <el-descriptions-item v-if="DetailRow.greenDetail.type == 2" label="被助力人名称">{{
            DetailRow.greenDetail.userName
        }}</el-descriptions-item>
            </el-descriptions>
            <el-descriptions v-if="DetailRow.taskType == 3" title="绿色步数">
                <el-descriptions-item label="完成步数">{{ DetailRow.greenDetail.step }}</el-descriptions-item>
            </el-descriptions>
            <el-descriptions v-if="DetailRow.taskType == 4" title="消费信息">
                <el-descriptions-item label="交易流水号">{{ DetailRow.greenDetail.tradeSerialNo }}</el-descriptions-item>
                <el-descriptions-item label="商户编号">{{ DetailRow.greenDetail.shopCode }}</el-descriptions-item>
                <el-descriptions-item label="商户">{{ DetailRow.greenDetail.shopInfo.name }}</el-descriptions-item>
                <el-descriptions-item label="商户ID">{{ DetailRow.greenDetail.shopInfo.id }}</el-descriptions-item>
                <el-descriptions-item label="消费金额">{{ DetailRow.greenDetail.amount }}</el-descriptions-item>
                <el-descriptions-item label="消费时间">{{ DetailRow.greenDetail.tradeTime }}</el-descriptions-item>
                <el-descriptions-item label="消费唯一标识">{{ DetailRow.greenDetail.tradeID }}</el-descriptions-item>
            </el-descriptions>
            <el-descriptions v-if="DetailRow.taskType == 5" title="打卡信息">
                <el-descriptions-item v-if="DetailRow.greenDetail.allCheck" label="完成打卡任务获得奖励">{{ DetailRow.value
                    }}</el-descriptions-item>
                <el-descriptions-item v-if="!DetailRow.greenDetail.allCheck" label="打卡点">{{
            DetailRow.greenDetail.checkpoint.pointName }}</el-descriptions-item>
                <el-descriptions-item label="描述">{{ DetailRow.description }}</el-descriptions-item>
            </el-descriptions>
            <el-descriptions v-if="DetailRow.taskType == 6" title="活动信息">
                <el-descriptions-item label="活动名称">{{ DetailRow.greenDetail.activity.Name }}</el-descriptions-item>
                <el-descriptions-item label="活动ID">{{ DetailRow.greenDetail.activity.ID }}</el-descriptions-item>
                <el-descriptions-item label="活动开始时间">{{ DetailRow.greenDetail.activity.StartTime
                    }}</el-descriptions-item>
                <el-descriptions-item label="活动结束时间">{{ DetailRow.greenDetail.activity.EndTime }}</el-descriptions-item>
            </el-descriptions>
            <el-descriptions v-if="DetailRow.taskType == 7" title="礼品信息">
                <el-descriptions-item label="礼品名称">{{ DetailRow.greenDetail.name }}</el-descriptions-item>
                <el-descriptions-item label="礼品订单号">{{ DetailRow.greenDetail.orderNo }}</el-descriptions-item>
                <el-descriptions-item label="礼品ID">{{ DetailRow.greenDetail.giftId }}</el-descriptions-item>
                <el-descriptions-item label="业务ID">{{ DetailRow.greenDetail.businessID }}</el-descriptions-item>
                <el-descriptions-item label="数量">{{ DetailRow.greenDetail.count }}</el-descriptions-item>
            </el-descriptions>
            <el-descriptions v-if="DetailRow.taskType == -1" title="兑换积分信息">
                <el-descriptions-item label="兑换积分">{{ DetailRow.greenDetail.bouns }}</el-descriptions-item>
                <el-descriptions-item label="兑换唯一标识">{{ DetailRow.greenDetail.refid }}</el-descriptions-item>
            </el-descriptions>
            <el-descriptions v-if="DetailRow.taskType == -2" title="礼品信息">
                <el-descriptions-item label="礼品名称">{{ DetailRow.greenDetail.name }}</el-descriptions-item>
                <el-descriptions-item label="礼品订单号">{{ DetailRow.greenDetail.orderNo }}</el-descriptions-item>
                <el-descriptions-item label="礼品ID">{{ DetailRow.greenDetail.giftId }}</el-descriptions-item>
                <el-descriptions-item label="业务ID">{{ DetailRow.greenDetail.businessID }}</el-descriptions-item>
                <el-descriptions-item label="数量">{{ DetailRow.greenDetail.count }}</el-descriptions-item>
            </el-descriptions>
            <el-descriptions v-if="DetailRow.taskType == -3" title="退货退积分信息">
                <el-descriptions-item label="描述">{{ DetailRow.greenDetail.msg }}</el-descriptions-item>
            </el-descriptions>
            <el-descriptions v-if="DetailRow.taskType == -4" title="退礼品信息">
                <el-descriptions-item label="描述">{{DetailRow.greenDetail.msg}}</el-descriptions-item>
            </el-descriptions>
        </el-dialog>
    </customLayout>
</template>

<script>
import customLayout from "@/components/customLayout";
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import {
    getGreenValueRecord
} from "@/api/yidifangCompany";

import {
    mapGetters
} from "vuex";
import taskType from "./taskType.json";
import {
    MemberCardConfig
} from "@/api/common";
var StatusList = [{
    id: 0,
    txt: "待领取"
},
{
    id: 1,
    txt: "已发放"
},
{
    id: 2,
    txt: "已过期"
},
{
    id: 3,
    txt: "已作废"
},
]

export default {
    components: {
        customTable,
        customLayout,
        customDateTime
    },
    mounted: function () {
        MemberCardConfig({}).then(res => {
            this.cardList = res.d.data
        })
    },
    data() {
        return {
            searchData: {
                taskName: null,
                taskType: null,
                status: null,
                mobile: null,
                cardNo: null,
                userId: null,
                cardTypeID: null,
                begin: null,
                end: null,
                recordTimeBegin: null,
                recordTimeEnd: null,
            },
            taskType: taskType,
            showDetail: false,
            DetailRow: {},
            cardList: [],
            StatusList: StatusList
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        queryList: getGreenValueRecord,
        Detail(row) {
            this.showDetail = true;
            this.DetailRow = row;
        }
    },
    filters: {
        task_type(value) {
            let temp = taskType.find(x => x.id == value);
            if (temp) {
                return temp.name;
            }
            return "";
        },
        Status(value) {
            let temp = StatusList.find(x => x.id == value);
            if (temp) {
                return temp.txt
            }
            return "";
        }
    }
};
</script>

<style scoped>
.upload-demo {
    display: inline-block;
    margin: 0 10px;
}
</style>
