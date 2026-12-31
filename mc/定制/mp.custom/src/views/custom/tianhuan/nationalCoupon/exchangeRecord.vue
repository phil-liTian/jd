<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>
            <div class="mg-con-box">
                <div class="mg-search-box">
                    <el-form ref="form" label-width="100px" size="large">
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="下单日期">
                                    <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="TimeStart"
                                        endKey="TimeEnd"></custom-date-time>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="状态">
                                    <el-select v-model="searchData.Status" clearable placeholder="状态" class="wd-400">
                                        <el-option :value="2" :label="'成功'"></el-option>
                                        <el-option :value="1" :label="'失败'"></el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="关键字">
                                    <el-input placeholder="关键字" v-model="searchData.Keyword" clearable> </el-input>
                                </el-form-item>
                            </el-col>
                        </el-row>
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="支付方式">
                                    <el-select v-model="searchData.PaymentMethod" clearable placeholder="支付方式"
                                        class="wd-400">
                                        <el-option :value="1" :label="'纯积分'"></el-option>
                                        <el-option :value="3" :label="'免费'"></el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="扣积分状态">
                                    <el-select v-model="searchData.BonusStatus" clearable placeholder="扣积分状态"
                                        class="wd-400">
                                        <el-option :value="0" :label="'未扣减'"></el-option>
                                        <el-option :value="1" :label="'扣减失败'"></el-option>
                                        <el-option :value="2" :label="'扣减成功'"></el-option>
                                        <el-option :value="3" :label="'扣减超时'"></el-option>
                                        <el-option :value="4" :label="'退还失败'"></el-option>
                                        <el-option :value="5" :label="'已退还'"></el-option>
                                        <el-option :value="6" :label="'退还超时'"></el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="发券状态">
                                    <el-select v-model="searchData.SendCouponStatus" clearable placeholder="发券状态"
                                        class="wd-400">
                                        <el-option :value="2" :label="'发券成功'"></el-option>
                                        <el-option :value="1" :label="'发券失败'"></el-option>
                                        <el-option :value="3" :label="'发券超时'"></el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                        </el-row>
                        <el-form-item>
                            <el-button size="small" icon="el-icon-search" round @click="getList(1)">查询</el-button>
                        </el-form-item>
                    </el-form>
                </div>

                <div class="mg-operation-box">
                    <!-- <el-button plain size="small" @click="add()" type="primary">新增</el-button>
          <el-button plain size="small" @click="batchUpdateStatus(0)" type="primary">批量下架</el-button>
          <el-button plain size="small" @click="batchUpdateStatus(1)" type="primary">批量上架</el-button>
          <el-button plain size="small" @click="goCategory()" type="primary">活动分类管理</el-button> -->
                </div>

                <div class="mg-result-box">
                    <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
                        <el-table-column prop="Id" label="订单号" width="80"></el-table-column>
                        <el-table-column prop="ActivityName" label="券活动名称" width="200"></el-table-column>
                        <!-- <el-table-column prop="CategoryName" label="活动分类名称" width="200"></el-table-column> -->
                        <el-table-column prop="ActivityThirdId" label="券批次ID" width="150"></el-table-column>
                        <el-table-column prop="OpenId" label="OpenId" width="250"></el-table-column>
                        <el-table-column prop="Mobile" label="手机号" width="120"></el-table-column>
                        <el-table-column prop="CardNo" label="会员卡号" width="170"></el-table-column>
                        <el-table-column prop="PaymentMethodName" label="支付方式" width="100"></el-table-column>
                        <el-table-column prop="Bonus" label="支付积分" width="100"></el-table-column>
                        <el-table-column prop="CreateTime" label="下单时间" width="150"></el-table-column>
                        <el-table-column prop="BonusStatusName" label="扣积分状态" width="100"
                            fixed="right"></el-table-column>
                        <el-table-column prop="SendCouponStatusName" label="发券状态" width="100"
                            fixed="right"></el-table-column>
                        <el-table-column prop="StatusName" label="状态" width="100" fixed="right"></el-table-column>
                        <el-table-column label="操作" width="100" align="center" fixed="right">
                            <template slot-scope="{ row }">
                                <el-button type="text" size="small" @click="showLogs(row.Id)">查看日志</el-button>
                            </template>
                        </el-table-column>
                    </el-table>
                </div>
                <div class="mg-pagination-box">
                    <pagination v-show="table.total > 0" :total="table.total" :page.sync="table.pageIndex"
                        :limit.sync="table.pageSize" @pagination="paginationFunc" />
                </div>
            </div>
        </div>
        <el-dialog title="日志记录" :visible.sync="dialogLogVisible">
            <el-table :data="logsData">
                <el-table-column property="operatorTime" label="操作时间" width="200">
                    <template slot-scope="{ row }">
                        {{ $moment(row.operatorTime).format("YYYY-MM-DD HH:mm:ss") }}
                    </template>
                </el-table-column>
                <!-- <el-table-column property="operatorName" label="操作人" width="200"></el-table-column> -->
                <el-table-column property="remarks" label="操作内容"></el-table-column>
            </el-table>
        </el-dialog>
    </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import {
    getExchangeRecordPageList,
    getExchangeRecordLogs
} from "@/api/tianhuan-api";
import { mapGetters } from "vuex";
import { MemberCardConfig } from "@/api/common";
import customDateTime from "@/components/customDateTimeV2";
import moment from "moment";
export default {
    components: { Pagination, customDateTime },
    data() {
        return {
            searchData: {
                pageIndex: 1,
                pageSize: 10,
                ActivityId: this.$route.query.activityId,
                CategoryId: this.$route.query.categoryId,
                TimeStart: moment(new Date())
                    .subtract(3, "month")
                    .format("YYYY-MM-DD 00:00:00"),
                TimeEnd: moment(new Date())
                    .add(1, "day")
                    .format("YYYY-MM-DD 00:00:00"),
            },
            table: {
                pageIndex: 1,
                pageSize: 10,
                total: 20,
                listLoading: true
            },
            updateFormData: {
                Name: ""
            },
            tableData: [],
            dialogUpdateCategoryVisible: false,
            blackOrders: [],
            currentBlackID: 0,
            logsData: [],
            dialogLogVisible: false,
        };
    },
    mounted() {
        this.getList();
        this.getMemberCardConfig();
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        showLogs(id) {
            getExchangeRecordLogs({ Id: id }).then(response => {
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
        tabSort(v1) {
            let sorttype = null;
            if (v1.order == "descending") {
                sorttype = 1;
            } else if (v1.order == "ascending") {
                sorttype = 2;
            }
            this.searchData.Sort = sorttype;
            this.getList(1);
        },
        async getList(c) {
            if (c) {
                this.table.pageIndex = 1;
                this.searchData.pageIndex = 1;
                this.searchData.pageSize = 10;
            }
            this.searchData.ReserveTime_Start = null;
            this.searchData.ReserveTime_End = null;
            if (this.searchData.ReserveTime) {
                this.searchData.ReserveTime_Start = this.searchData.ReserveTime[0] + " 00:00:00";
                this.searchData.ReserveTime_End = this.searchData.ReserveTime[1] + " 23:59:59";
            }

            getExchangeRecordPageList(this.searchData).then(response => {
                if (response.m == 1) {
                    this.tableData = response.d.data.data;
                    this.table.total = response.d.data.totalCount;
                }
                this.table.listLoading = false;
            });
        },
        paginationFunc(e) {
            this.table.pageIndex = e.page;
            this.table.pageSize = e.limit;
            this.table.listLoading = true;
            this.searchData.pageIndex = this.table.pageIndex;
            this.searchData.pageSize = this.table.pageSize;
            this.getList();
        }
    }
};
</script>
<style scoped>
.top20 {
    margin-top: 20px;
}

.max {
    width: 100%;
}

.tiaozhengtip {
    margin-top: 10px;
    margin-left: 10px;
}
</style>
