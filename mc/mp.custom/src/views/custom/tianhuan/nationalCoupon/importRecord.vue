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
                                <el-form-item label="优惠Id">
                                    <el-input placeholder="关键字" v-model="searchData.CouponNo" clearable> </el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="批次Id">
                                    <el-input placeholder="关键字" v-model="searchData.CouponId" clearable> </el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="支付单号">
                                    <el-input placeholder="关键字" v-model="searchData.SerialNo" clearable> </el-input>
                                </el-form-item>
                            </el-col>
                        </el-row>
                        <el-form-item>
                            <el-button size="small" icon="el-icon-search" round @click="getList(1)">查询</el-button>
                        </el-form-item>
                    </el-form>
                </div>

                <div class="mg-operation-box">
                    <el-upload class="upload-demo" :action="uploadUrl" :on-success="uploadFile" :show-file-list="false"
                        style="margin-left: 20px;">
                        <el-button plain size="small" type="primary">导入</el-button>
                    </el-upload>
                    <!--  <el-button plain size="small" @click="batchUpdateStatus(0)" type="primary">批量下架</el-button>
          <el-button plain size="small" @click="batchUpdateStatus(1)" type="primary">批量上架</el-button>
          <el-button plain size="small" @click="goCategory()" type="primary">活动分类管理</el-button> -->
                </div>

                <div class="mg-result-box">
                    <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
                        <el-table-column prop="CouponId" label="批次ID" width="200"></el-table-column>
                        <el-table-column prop="CouponNo" label="优惠iD" width="200"></el-table-column>
                        <el-table-column prop="DiscountAmount" label="优惠金额" width="150"></el-table-column>
                        <el-table-column prop="PayAmount" label="支付金额" width="150"></el-table-column>
                        <el-table-column prop="AllAmount" label="总金额" width="150"></el-table-column>
                        <el-table-column prop="TransactionType" label="支付类型" ></el-table-column>
                        <el-table-column prop="ConsumeMerchantNo" label="消耗商户号" ></el-table-column>
                        <el-table-column prop="SerialNo" label="支付单号" width="250"></el-table-column>
                        <el-table-column prop="Time" label="消耗时间" ></el-table-column>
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
    getImportRecordPageList,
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
                CouponNo: "",
                CouponId: "",
                SerialNo: ""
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
        //this.getMemberCardConfig();
    },
    computed: {
        ...mapGetters(["mallId"]),
        uploadUrl() {
            return process.env.VUE_APP_CustomV3 + "/TH/NationalCoupon/ImportRecord?mallId=" + this.mallId;
        }
    },
    methods: {
        async getList(c) {
            if (c) {
                this.table.pageIndex = 1;
                this.searchData.pageIndex = 1;
                this.searchData.pageSize = 10;
            }

            getImportRecordPageList(this.searchData).then(response => {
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
        },
        uploadFile(res, file, fileList) {
            if (res.d && res.d.bizCode == 1) {
                this.$confirm("导入成功，是否到下载中心下载结果?", "提示", {
                    confirmButtonText: "确定",
                    cancelButtonText: "取消",
                    type: "warning"
                })
                    .then(() => {
                        let gourl = `${process.env.VUE_APP_DownloadCenter}?mallID=${this.mallId}`;
                        window.open(gourl);
                    })
                    .catch(() => {
                        this.getList();
                    });
            } else {
                this.$message.warning(res.e || res.d.msg || "操作失败，请稍后重试");
            }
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
</style>
