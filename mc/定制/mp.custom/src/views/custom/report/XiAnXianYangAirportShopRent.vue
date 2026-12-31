<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>
            <div class="mg-con-box" v-loading="isLoading">
                <div class="mg-query-box" v-if="true">
                    <el-form ref="formData" :model="formData" label-width="180px">
                        <el-row>
                            <el-col :span="6">
                                <el-form-item label="报表日期：" label-width="8em">
                                    <!-- <custom-date-time ref="custombeginEnd" v-model="formData" cType="month" cFormat="yyyy-MM-dd"
                                        beginKey="startTime" endKey="endTime"></custom-date-time> -->
                                    <el-date-picker value-format="yyyy-MM-dd" v-model="reportDate" beginKey="startTime"
                                        endKey="endTime" type="daterange" style="width: 220px">
                                    </el-date-picker>
                                </el-form-item>
                            </el-col>
                            <el-col :span="6">
                                <el-form-item label="店铺名" label-width="8em">
                                    <el-input v-model="storeName"></el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="1" class="textCenter">
                                <el-button type="primary" @click="getList()" round>查 询</el-button>
                            </el-col>
                        </el-row>
                        <el-row>
                            <el-col v-if="isFullMonth && isCanSetDays" :span="8">
                                <el-form-item label="调整经营天数：" label-width="8em">
                                    <el-input-number v-model="days_now" :min="0" :max="maxDays"></el-input-number>
                                    <!-- <el-button type="primary" @click="" round>确 定</el-button> -->
                                    <el-button type="primary" @click="saveRentDaysConfig" round
                                        class="mgl025em">确认调整天数</el-button>
                                </el-form-item>
                            </el-col>
                            <!-- <el-col v-if="isFullMonth && isCanSetDays" :span="2">
                                <el-button type="primary" @click="saveRentDaysConfig" round>确认调整天数</el-button>
                            </el-col> -->
                            <el-col :span="2" :offset="isFullMonth && isCanSetDays ? 14 : 22">
                                <el-form-item label="" label-width="0">
                                    <el-button type="primary" v-loading="isExport" :disabled="isExport"
                                        @click="exportReport" round>导出报表</el-button>
                                </el-form-item>
                            </el-col>
                        </el-row>
                    </el-form>

                </div>
                <div class="mg-report-box">
                    <el-table id="reportTable" ref="reportTable" :key="reportTableKey"
                        :data="reportData.slice((table.pageIndex - 1) * table.pageSize, table.pageIndex * table.pageSize)"
                        @row-click="tableRowClick">
                        <!-- <el-table-column prop="date" width="" label="日期"></el-table-column> -->
                        <!-- <el-table-column prop="days" width="150" label="经营天数">
                            <template slot-scope="scope">
                                <el-input-number v-model="scope.row.days"
                                    @change="(val) => { rowDaysChange(val, scope.row) }" />
                            </template>
                        </el-table-column>
                        <el-table-column prop="realStaticRentAmount_show" width="100" label="实收固租">
                            <template slot-scope="scope">
                                <div v-html="toFixed2(scope.row.realStaticRentAmount_show)"></div>
                            </template>
                        </el-table-column> -->
                        <!-- <el-table-column prop="contractNo" width="100" label="合同号"></el-table-column> -->
                        <el-table-column prop="" width="100" label="合同号">
                            <template slot-scope="scope">
                                <div v-for="(item, index) in scope.row.contractNos" :key="index">{{ item }}</div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="storeCode" width="100" label="店铺编码"></el-table-column>
                        <el-table-column prop="storeName" width="300" label="店铺名称"></el-table-column>
                        <el-table-column prop="location" width="100" label="位置"></el-table-column>
                        <el-table-column prop="areaName" width="150" label="细分区域"></el-table-column>
                        <el-table-column prop="commType1" width="80" label="一级业态"></el-table-column>
                        <el-table-column prop="commType2" width="150" label="二级业态"></el-table-column>
                        <el-table-column prop="rentType" width="100" label="租金收取方式"></el-table-column>
                        <el-table-column prop="areaSize" width="" label="面积/数量"></el-table-column>
                        <!-- <el-table-column prop="rentType" width="" label="计费模式">
                            <template slot-scope="scope">
                                <div v-if="scope.row.chargeCode.indexOf('04001') > -1">孰高</div>
                                <div v-else-if="scope.row.chargeCode.indexOf('01001') > -1">固定租金</div>
                                <div v-for="(item, index) in scope.row.chargeCode" :key="index">{{ item }}</div>
                            </template>
                        </el-table-column> -->
                        <!-- <el-table-column prop="xF_SETTLEAMTBASE" width="" label="XF_SETTLEAMTBASE">
                            <template slot-scope="scope">
                                <div v-for="(item, index) in scope.row.xF_SETTLEAMTBASE" :key="index">{{ item }}</div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="xF_CHARGEDEDUCTAMTBASE" width="" label="XF_CHARGEDEDUCTAMTBASE">
                            <template slot-scope="scope">
                                <div v-for="(item, index) in scope.row.xF_CHARGEDEDUCTAMTBASE" :key="index">{{ item }}
                                </div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="xF_DEDUCTAMTBASE" width="" label="XF_DEDUCTAMTBASE">
                            <template slot-scope="scope">
                                <div v-for="(item, index) in scope.row.xF_DEDUCTAMTBASE" :key="index">{{ item }}</div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="xF_COMMIRATE" width="" label="XF_COMMIRATE">
                            <template slot-scope="scope">
                                <div v-for="(item, index) in scope.row.xF_COMMIRATE" :key="index">{{ item }}</div>
                            </template>
                        </el-table-column> -->
                        <!-- <el-table-column prop="" width="120" label="资源使用费标准">
                            <template slot-scope="scope">
                                <div v-html="toFixed2(scope.row.resourcesAmount)"></div>
                            </template>
                        </el-table-column> -->
                        <!-- <el-table-column prop="" width="110" label="场地租金标准">
                            <template slot-scope="scope">
                                <div v-html="toFixed2(scope.row.staticRentAmount)"></div>
                            </template>
                        </el-table-column> -->
                        <el-table-column prop="" width="110" label="租金标准合计">
                            <template slot-scope="scope">
                                <!-- <div v-html="toFixed2(scope.row.resourcesAmount + scope.row.staticRentAmount)"></div> -->
                                <div v-html="toFixed2(scope.row.rentAmountPrice)"></div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="" width="100" label="月租金">
                            <template slot-scope="scope">
                                <div v-html="toFixed2(scope.row.rentAmountMontly)"></div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="" width="" label="提成比例(%)">
                            <template slot-scope="scope">
                                <div v-html="toPercent(scope.row.commissionsPercent)"></div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="salesAmount" width="" label="营业额(非航)"></el-table-column>
                        <!-- <el-table-column prop="shopSalesAmount" width="" label="营业额(店铺)"></el-table-column> -->
                        <el-table-column prop="amount" width="110" label="营业额(店铺)">
                            <template slot-scope="scope">
                                <div v-html="toFixed2(scope.row.amount)"></div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="ringRate" width="" label="环比变动">
                            <template slot-scope="scope">
                                <div v-html="toPercent(scope.row.ringRate)"></div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="yoy" width="" label="同比变动">
                            <template slot-scope="scope">
                                <div v-html="toPercent(scope.row.yoy)"></div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="" width="100" label="坪效">
                            <template slot-scope="scope">
                                <div v-html="toFixed2(scope.row.areaEffect)"></div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="" width="" label="调整比例">
                            <template slot-scope="scope">
                                <div v-if="scope.row.isFullMonth" v-html="toPercent(scope.row.trapAdjustmentRatio)"></div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="days" width="150" label="经营天数">
                            <template slot-scope="scope">
                                <div v-if="scope.row.isFullMonth && scope.row.isSetDays">{{ scope.row.days }}</div>
                                <el-input-number v-if="scope.row.isFullMonth && !scope.row.isSetDays"
                                    v-model="scope.row.days" :min="0" :max="maxDays"
                                    @change="(val) => { rowDaysChange(val, scope.row) }" />
                            </template>
                        </el-table-column>
                        <el-table-column prop="realStaticRentAmount_show" width="100" label="实收固租">
                            <template slot-scope="scope">
                                <div v-if="scope.row.isFullMonth" v-html="toFixed2(scope.row.realStaticRentAmount_show)">
                                </div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="commissionsRentAmount" width="100" label="提成">
                            <template slot-scope="scope">
                                <div v-html="toFixed2(scope.row.commissionsRentAmount)"></div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="" width="100" label="实收租金">
                            <template slot-scope="scope">
                                <div v-if="scope.row.isFullMonth" v-html="toFixed2(scope.row.rentAmount_show)"></div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="rentSalesRatio" width="100" label="租售比">
                            <template slot-scope="scope">
                                <div v-if="scope.row.isFullMonth"
                                    v-html="toPercent(getRate(scope.row.rentAmount_show, scope.row.amount))"></div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="count" width="" label="交易笔数"></el-table-column>
                        <el-table-column prop="salePrice" width="100" label="客单价">
                            <template slot-scope="scope">
                                <div v-html="toFixed2(scope.row.salePrice)"></div>
                            </template>
                        </el-table-column>
                    </el-table>
                    <el-pagination layout="total, sizes, prev, pager, next, jumper" :total="reportData.length"
                        :page-sizes="[5, 10, 15, 20]" :page-size="table.pageSize" :current-page="table.pageIndex"
                        @current-change="tablePageChange" @size-change="tableSizeChange"></el-pagination>
                    <!-- @current-change="changePage(table, $event)"
                        @size-change="changePageSize(table, $event)" -->

                    <el-table v-show="false" v-if="isExport" id="exportTable" :data="reportData">
                        <!-- <el-table-column prop="contractNo" width="100" label="合同号"></el-table-column> -->
                        <el-table-column prop="" width="100" label="合同号">
                            <template slot-scope="scope">
                                <div>{{ scope.row.contractNos.join() }}</div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="storeCode" width="100" label="店铺编码"></el-table-column>
                        <el-table-column prop="storeName" width="300" label="店铺名称"></el-table-column>
                        <el-table-column prop="location" width="100" label="位置"></el-table-column>
                        <el-table-column prop="areaName" width="150" label="细分区域"></el-table-column>
                        <el-table-column prop="commType1" width="80" label="一级业态"></el-table-column>
                        <el-table-column prop="commType2" width="150" label="二级业态"></el-table-column>
                        <el-table-column prop="rentType" width="100" label="租金收取方式"></el-table-column>
                        <el-table-column prop="areaSize" width="" label="面积/数量"></el-table-column>
                        <el-table-column prop="" width="110" label="租金标准合计">
                            <template slot-scope="scope">
                                <div v-html="toFixed2(scope.row.rentAmountPrice)"></div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="" width="100" label="月租金">
                            <template slot-scope="scope">
                                <div v-html="toFixed2(scope.row.rentAmountMontly)"></div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="" width="" label="提成比例(%)">
                            <template slot-scope="scope">
                                <div v-html="toPercent(scope.row.commissionsPercent)"></div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="salesAmount" width="" label="营业额(非航)"></el-table-column>
                        <el-table-column prop="amount" width="110" label="营业额(店铺)">
                            <template slot-scope="scope">
                                <div v-html="toFixed2(scope.row.amount)"></div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="ringRate" width="" label="环比变动">
                            <template slot-scope="scope">
                                <div v-html="toPercent(scope.row.ringRate)"></div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="yoy" width="" label="同比变动">
                            <template slot-scope="scope">
                                <div v-html="toPercent(scope.row.yoy)"></div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="" width="100" label="坪效">
                            <template slot-scope="scope">
                                <div v-html="toFixed2(scope.row.areaEffect)"></div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="" width="" label="调整比例">
                            <template slot-scope="scope">
                                <div v-if="scope.row.isFullMonth" v-html="toPercent(scope.row.trapAdjustmentRatio)"></div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="days" width="150" label="经营天数">
                        </el-table-column>
                        <el-table-column prop="realStaticRentAmount_show" width="100" label="实收固租">
                            <template slot-scope="scope">
                                <div v-if="scope.row.isFullMonth" v-html="toFixed2(scope.row.realStaticRentAmount_show)">
                                </div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="commissionsRentAmount" width="100" label="提成">
                            <template slot-scope="scope">
                                <div v-html="toFixed2(scope.row.commissionsRentAmount)"></div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="" width="100" label="实收租金">
                            <template slot-scope="scope">
                                <div v-if="scope.row.isFullMonth" v-html="toFixed2(scope.row.rentAmount_show)"></div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="rentSalesRatio" width="100" label="租售比">
                            <template slot-scope="scope">
                                <div v-if="scope.row.isFullMonth"
                                    v-html="toPercent(getRate(scope.row.rentAmount_show, scope.row.amount))"></div>
                            </template>
                        </el-table-column>
                        <el-table-column prop="count" width="" label="交易笔数"></el-table-column>
                        <el-table-column prop="salePrice" width="100" label="客单价">
                            <template slot-scope="scope">
                                <div v-html="toFixed2(scope.row.salePrice)"></div>
                            </template>
                        </el-table-column>
                    </el-table>
                </div>
            </div>
        </div>
    </div>
</template>
  
  
<script>

//import customDateTime from "@/components/customDateTimeV2";
import { mapGetters } from "vuex";
import { getXiAnXianYangAirportShopRent, saveXiAnXianYangAirportShopRentDays } from "@/api/report-api";
import * as XLSX from 'xlsx';

export default {
    //components: { customDateTime },
    data() {
        return {
            //reportMonth: "2022-11-01",
            //reportMonth: this.$moment(new Date()).format("yyyy-MM-01"),
            isFullMonth: false,
            isExport: false,
            isLoading: false,
            reportDate: [],
            storeName: '',
            formData: {
                startTime: "",
                endTime: "",
                // startTime: this.$moment(new Date()).format("yyyy-MM-01"),
                // endTime: this.$moment(this.$moment(new Date()).format("yyyy-MM-01")).add(1, "month").add(-1, "days").format("yyyy-MM-DD"),
                //storeCode: ['01000013','01000290'],
                storeName: "",
            },
            table: {
                pageIndex: 1,
                pageSize: 10,
                total: 0,
                data: [],
                pageData: [],
            },
            maxDays: 1,
            days: 1,
            days_now: 1,
            isCanSetDays: true,
            reportTableKey: 0,
            reportData: []
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    watch: {
        reportDate: function (newval, oldval) {
            this.setDate(newval);
        },
        days_now: function (newval, oldval) {
            //console.log(newval);
            this.reportData.forEach(o => {
                if (!o.isSetDays) {
                    o.days = newval;
                    this.tableRowCompute(o);
                }
            })
            this.reportTableKey = Math.random();
        },
        storeName: function (newval, oldval) {
            this.formData.storeName = newval;
        }
    },
    mounted() {
        // getXiAnXianYangAirportShopRent(this.formData).then(res => {
        //     //console.log(res);
        //     if (res.d != null) {
        //         this.reportData = res.d;
        //     } else {
        //         this.reportData = [];
        //     }
        // });
        this.formData.startTime = this.$moment(new Date()).format("yyyy-MM-01");
        this.formData.endTime = this.$moment(this.formData.startTime).add(1, "month").add(-1, "days").format("yyyy-MM-DD");
        this.isFullMonth = true;
        this.reportDate = [new Date(this.formData.startTime), new Date(this.formData.endTime)];
        this.getList();
    },
    methods: {
        setDate: function (val) {
            // this.formData.startTime = this.$moment(val[0]).format("yyyy-MM-DD");
            // this.formData.endTime = this.$moment(val[1]).format("yyyy-MM-DD");
            this.formData.startTime = this.$moment(val[0]).format("yyyy-MM-DD");
            this.formData.endTime = this.$moment(val[1]).format("yyyy-MM-DD");
            let startTime = this.$moment(val[0]);
            let endTime = this.$moment(val[1]);
            this.isFullMonth = (startTime.format("yyyyMM") == endTime.format("yyyyMM")) && (endTime.format("yyyyMM") != endTime.add(1, "day").format("yyyyMM"));
        },
        getList: async function () {
            this.days = (new Date(this.formData.endTime) - new Date(this.formData.startTime)) / 86400000 + 1;
            this.days_now = this.days;
            this.maxDays = this.days;
            this.reportData = [];
            this.isLoading = true;
            let that = this;
            await getXiAnXianYangAirportShopRent(this.formData).then(res => {
                //console.log(res);
                if (res.d != null) {
                    this.reportData = res.d;
                    let isCanSetDays = false;
                    this.reportData
                        // .sort((a, b) => {
                        //     return a.contractNo - b.contractNo;
                        // })
                        .forEach(o => {
                            o.realStaticRentAmount_show = o.realStaticRentAmount;
                            o.rentAmount_show = o.rentAmount;
                            if (!o.isSetDays) {
                                isCanSetDays = true;
                            }
                        });
                    that.isCanSetDays = isCanSetDays;
                } else {
                    this.reportData = [];
                }
            }, err => {
                this.reportData = [];
            });
            this.isLoading = false;
            this.tablePageChange(1);
        },
        tablePageChange: function (val) {
            this.table.pageIndex = val;
        },
        tableSizeChange: function (val) {
            this.table.pageSize = val;
        },
        tableRowClick: function (row, column, event) {
            //row.realStaticRentAmount_show = this.getDayAmount(row.realStaticRentAmount, row.days);
            // console.log(row);
            // console.log(column);
            // console.log(event);
        },
        tableCurrentChange: function (currentRow, oldCurrentRow) {
            // console.log(currentRow);
            // console.log(oldCurrentRow);
        },
        rowDaysChange: function (e, row) {
            //console.log(e);
            //console.log(row);
            //row.realStaticRentAmount_show = this.getDayAmount(row.realStaticRentAmount, row.days);
            this.tableRowCompute(row);
        },
        tableRowCompute: function (row) {
            if (!row.isSetDays) {
                row.realStaticRentAmount_show = this.getDayAmount(row.realStaticRentAmount, row.days);
                if (row.rentType.indexOf('孰高') > -1) {
                    row.rentAmount_show = Math.max(row.commissionsRentAmount, row.realStaticRentAmount_show);
                }
            }
        },
        getDayAmount: function (val, days) {
            if (val) {
                if (days > 0) {
                    return val / this.days * days;
                } else if (days == 0) {
                    return 0;
                }
            }
            return val;
        },
        toPercent: function (val, dig) {
            if (!dig && dig != 0) {
                dig = 2;
            }
            if (val) {
                return Number(val).toLocaleString(undefined, { style: 'percent', maximumFractionDigits: dig })
            }
            return val;
        },
        getRate: function (a, b) {
            let r = 0;
            if (b) {
                r = a / b;
            }
            return r;
        },
        toFixed2: function (val) {
            if (val) {
                return Number(val).toLocaleString(undefined, { maximumFractionDigits: 2 })
            }
            return val;
        },
        saveRentDaysConfig: async function () {
            let datas = this.reportData.filter(o => !o.isSetDays).map(o => { return { StoreCode: o.storeCode, ContractNo: o.contractNos.join(), StoreName: o.storeName, Days: o.days } });
            var request = { Date: this.formData.startTime, ShopInfos: datas };
            console.log(request);
            this.$confirm("此操作将会保存计租天数，不可修改，是否继续？", "提示", {
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
            }).then(async () => {
                //return;
                await saveXiAnXianYangAirportShopRentDays(request).then(async res => {
                    if (res.m == 1) {
                        this.$message.success('保存完成')
                        await this.getList();
                    } else {
                        this.$message.error('保存失败')
                    }
                });
            })
        },
        exportReport: async function () {
            //let book = XLSX.utils.table_to_book(this.$refs.reportTable);
            //console.log(book);
            //XLSX.writeFile(book, '店铺经营报表.xlsx');
            this.isExport = true;
            let that = this;
            //  声明定时器
            var timer = null
            //  检查dom是否执行完成
            async function check() {
                // onMounted 挂载完 dom 获取为空，真实 dom 在对象中
                let dom = document.getElementById('exportTable')
                if (dom) {
                    //  执行dom加载完成后的操作
                    let excelName = '店铺经营报表.xlsx';
                    var xlsxParam = { raw: true };//转换成excel时，使用原始的格式
                    // 克隆节点
                    let tables = document.getElementById("exportTable").cloneNode(true);
                    // 判断是否为固定列，解决（为固定列时，会重复生成表格）
                    if (tables.querySelector('.el-table__fixed') !== null) {
                        tables.removeChild(tables.querySelector('.el-table__fixed'))
                    }
                    let table_book = XLSX.utils.table_to_book(tables, xlsxParam);
                    XLSX.writeFile(table_book, excelName);
                    that.isExport = false;
                    if (!timer) clearTimeout(timer) //  清除定时器
                } else timer = setTimeout(check, 0) //  自我调用
            }
            //  首次执行
            await check();
        }
    }
};
</script>
<style lang="scss" scoped>
.textCenter {
    text-align: center;
}

.mgl025em {
    margin-left: 0.25em;
}
</style>