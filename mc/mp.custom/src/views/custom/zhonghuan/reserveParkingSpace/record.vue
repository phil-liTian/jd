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
                                <el-form-item label="创建时间">
                                    <custom-date-time ref="custombeginEnd" v-model="searchData" beginKey="TimeStart"
                                        endKey="TimeEnd"></custom-date-time>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="状态">
                                    <el-select v-model="searchData.Status" clearable placeholder="状态" class="wd-400">
                                        <el-option :value="0" :label="'待入场'"></el-option>
                                        <el-option :value="1" :label="'已入场'"></el-option>
                                        <el-option :value="2" :label="'未入场'"></el-option>
                                        <el-option :value="3" :label="'已取消'"></el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="会员卡号">
                                    <el-input placeholder="会员卡号" v-model="searchData.CardNo" clearable> </el-input>
                                </el-form-item>
                            </el-col>
                        </el-row>
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="车牌号">
                                    <el-input placeholder="车牌号" v-model="searchData.PlateNo" clearable> </el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="联系电话">
                                    <el-input placeholder="联系电话" v-model="searchData.Mobile" clearable> </el-input>
                                </el-form-item>
                            </el-col>
                        </el-row>
                        <el-form-item>
                            <el-button size="small" icon="el-icon-search" round @click="getList(1)">查询</el-button>
                        </el-form-item>
                    </el-form>
                </div>

                <div class="mg-operation-box">
                    <el-button plain size="small" @click="goConfig()" type="primary">预约配置</el-button>
                    <!-- <el-button plain size="small" @click="add()" type="primary">新增</el-button>
          <el-button plain size="small" @click="batchUpdateStatus(0)" type="primary">批量下架</el-button>
          <el-button plain size="small" @click="batchUpdateStatus(1)" type="primary">批量上架</el-button>
          <el-button plain size="small" @click="goCategory()" type="primary">活动分类管理</el-button> -->
                </div>

                <div class="mg-result-box">
                    <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
                        <el-table-column prop="UserId" label="会员ID" width="80"></el-table-column>
                        <el-table-column prop="CardNo" label="会员卡号" width="200"></el-table-column>
                        <!-- <el-table-column prop="CategoryName" label="活动分类名称" width="200"></el-table-column> -->
                        <el-table-column prop="CardTypeTitle" label="等级" width="150"></el-table-column>
                        <el-table-column prop="OrderNo" label="预约单号" width="250">
                            <template slot-scope="{ row }">
                                {{ row.OrderNo+"_" +row.Id}}
                            </template>
                        </el-table-column>
                        <el-table-column prop="PlateNo" label="车牌号" width="120"></el-table-column>
                        <el-table-column prop="Mobile" label="联系电话" width="170"></el-table-column>
                        <el-table-column prop="AppointmentTime" label="预约时间" width="100"></el-table-column>
                        <el-table-column prop="StatusName" label="履约状态" width="100"></el-table-column>
                        <el-table-column prop="EnterTime" label="入场时间" width="150"></el-table-column>
                        <el-table-column prop="CreateTime" label="创建时间" width="150"></el-table-column>
                        <el-table-column prop="UpdateTime" label="修改时间" width="150"></el-table-column>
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
    getOrderPageList,
    getReserveOrderLogs
} from "@/api/zhonghuan-api";
import { mapGetters } from "vuex";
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
                    .subtract(1, "month")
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
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        goConfig() {
            this.$router.push(`config?mallid=${this.mallId}`);
        },
        showLogs(id) {
            getReserveOrderLogs({ Id: id }).then(response => {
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

            getOrderPageList(this.searchData).then(response => {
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
