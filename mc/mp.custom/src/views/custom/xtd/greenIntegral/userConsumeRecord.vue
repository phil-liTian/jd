<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>
            <div class="mg-con-box">
                <div class="mg-search-box">
                    <el-form ref="form" label-width="170px" size="large">
                        <el-row>
                            <el-col :span="8">
                                <el-form-item label="交易流水号">
                                    <el-input v-model="searchData.TradeSerialNo" clearable></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="商户名称">
                                    <el-input v-model="searchData.ShopName" clearable></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="状态">
                                    <el-select v-model="searchData.Status" placeholder="请选择" clearable>
                                        <el-option label="领取失败" :value="-1">
                                        </el-option>
                                        <el-option label="待领取" :value="0">
                                        </el-option>
                                        <el-option label="已领取" :value="1">
                                        </el-option>
                                        <el-option label="自动领取" :value="2">
                                        </el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                        </el-row>
                        <el-row>

                            <el-col :span="8">
                                <el-form-item label="会员卡号">
                                    <el-input v-model="searchData.CardNo" clearable></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="手机号">
                                    <el-input v-model="searchData.Mobile" clearable></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="创建时间">
                                    <custom-date-time ref="showTimeStr" v-model="searchData" beginKey="CreateTimeStart"
                                        endKey="CreateTimeEnd"></custom-date-time>
                                </el-form-item>
                            </el-col>
                        </el-row>
                        <el-form-item>
                            <el-button size="small" icon="el-icon-search" round @click="getList(1)">查询</el-button>
                        </el-form-item>
                    </el-form>
                </div>
                <!-- <div class="mg-operation-box">
                    <el-button size="small" type="primary" plain @click="addActivity()">新增规则</el-button>
                    <el-button size="small" type="primary" plain @click="donationRecord()">捐赠记录</el-button>
                </div> -->
                <div class="mg-result-box">
                    <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
                        <el-table-column label="交易流水号" prop="TradeSerialNo"></el-table-column>
                        <el-table-column label="会员卡号" prop="CardNo" width="160"></el-table-column>
                        <el-table-column label="手机号" prop="Mobile" width="120"></el-table-column>
                        <el-table-column label="创建时间" prop="CreateTime" width="150">
                            <template slot-scope="{ row }">
                                {{ `${$moment(row.CreateTime).format("YYYY-MM-DD HH:mm:ss")}` }}
                            </template>
                        </el-table-column>
                        <el-table-column label="业态" prop="CommercialTypeName" width="120"></el-table-column>
                        <el-table-column label="商户" prop="ShopName"></el-table-column>
                        <el-table-column label="消费时间" prop="TradeTime" width="150">
                            <template slot-scope="{ row }">
                                {{ `${$moment(row.TradeTime).format("YYYY-MM-DD HH:mm:ss")}` }}
                            </template>
                        </el-table-column>
                        <el-table-column label="获得绿心" prop="Integral"></el-table-column>
                        <el-table-column label="状态" fixed="right">
                            <template slot-scope="{ row }">
                                {{ statusEnum[row.Status] }}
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
    </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import customDateTime from "@/components/customDateTimeV2";
import {
    getUserConsumeRecord
} from "@/api/xtd-api";
import { mapGetters } from "vuex";
import moment from "moment";
export default {
    components: { Pagination, customDateTime },
    data() {
        return {
            searchData: {
                pageIndex: 1,
                pageSize: 10,
                CardNo: "",
                Mobile: "",
                ShopName: "",
                TradeSerialNo: "",
                Status: "",
                CreateTimeStart:moment(new Date()).subtract(1, 'month').format('YYYY-MM-DD 00:00:00'),
                CreateTimeEnd:moment(new Date()).add(1, 'day').format('YYYY-MM-DD 00:00:00'),
            },
            table: {
                pageIndex: 1,
                pageSize: 10,
                total: 0,
                listLoading: true
            },
            tableData: [],
            statusEnum: {
                "-1": "领取失败",
                0: "待领取",
                1: "已领取",
                2: "自动领取"
            },
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {
        this.getList();
    },
    methods: {
        getList(c) {
            if (c) {
                this.searchData.pageIndex = 1;
                this.searchData.pageSize = 10;
            }

            getUserConsumeRecord(this.searchData).then(response => {
                if (response.m == 1 && response.d) {
                    if (response.d.bizCode == 1) {
                        this.tableData = response.d.data.data;
                        this.table.total = response.d.data.totalCount;
                        if (c) {
                            this.table.pageIndex = 1;
                            this.table.pageSize = 10;
                        }
                    } else {
                        this.$message.error(response.d.msg || "网络异常，请稍后重试");
                    }
                } else {
                    this.$message.error(response.e || "网络异常，请稍后重试");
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
        },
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

.upload-demo {
    display: inline-block;
    margin-left: 10px;
}

.demo-table-expand {
    font-size: 0;
}

.demo-table-expand /deep/ .el-form-item__label {
    width: 70px;
}

.demo-table-expand .el-form-item {
    margin-right: 0;
    margin-bottom: 0;
    width: 100%;
}
</style>
