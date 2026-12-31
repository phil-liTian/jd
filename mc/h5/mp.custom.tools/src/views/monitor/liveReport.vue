<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ this.$route.meta.title }}</h1>
            </div>
            <div class="mg-search-box">
                <el-form ref="form" label-width="120px" size="large">
                    <el-row :gutter="24">
                        <el-col :span="8">
                            <el-form-item label="商场">
                                <mall-select v-model="searchData.MallID"></mall-select>
                                <!-- <el-select v-model="searchData.MallID" placeholder="请选择" clearable filterable>
                                    <el-option v-for="item in mallList" :key="item.MallID"
                                        :label="'[' + item.MallID + ']' + item.MallName" :value="item.MallID">
                                    </el-option>
                                </el-select> -->
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="接口名称">
                                <el-select filterable v-model="searchData.Method" clearable allow-create
                                    placeholder="请选择">
                                    <el-option v-for="item in apiList" :key="item.ApiCode" :label="item.ApiCode"
                                        :value="item.ApiCode">
                                        <span style="float: left">{{ item.ApiCode }}</span>
                                        <span style="float: right; color: #8492a6; font-size: 13px">{{ item.ApiName
                                            }}</span>
                                    </el-option>
                                </el-select>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="接口域名">
                                <template #label>
                                接口域名
                                <el-tooltip content="访问接口的域名，不需要端口号" placement="top">
                                <i class="el-icon-question" style="cursor: pointer;"></i>
                                </el-tooltip>
                            </template>
                                <el-input v-model="searchData.ServerHost" placeholder="请输入接口域名"> </el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="时间范围">
                                <el-date-picker v-model="searchData.Times"  style="width: 100%;" type="datetimerange"
                                    :picker-options="pickerOptions" range-separator="至" start-placeholder="开始日期"
                                    end-placeholder="结束日期" align="right">
                                </el-date-picker>
                            </el-form-item>
                        </el-col>
                    </el-row>
                    <el-form-item>
                        <el-button size="small" icon="el-icon-search" @click="getList" type="primary" plain>查询</el-button>
                    </el-form-item>
                </el-form>
            </div>
            <div class="mg-operation-box">
                <el-button plain size="small" icon="el-icon-sort" type="primary" @click="switchView">切换视图</el-button>
            </div>
            <div class="mg-result-box">
                <div v-if="viewChart" :style="{ height: chartHeight + 'px' }" id="echart"></div>
                <div v-else>
                    <el-row style="width:60%;margin: 20px auto;font-size: 16px;">
                        <el-col :span="4"><span><em class="tag tag3"></em>100ms以内</span></el-col>
                        <el-col :span="4"><span><em class="tag tag4"></em>101~200ms</span></el-col>
                        <el-col :span="4"><span><em class="tag tag5"></em>201~500ms</span></el-col>
                        <el-col :span="4"><span><em class="tag tag6"></em>501～1000ms</span></el-col>
                        <el-col :span="4"><span><em class="tag tag7"></em>1000ms以上</span></el-col>
                    </el-row>
                    <el-table v-loading="listLoading" :data="tableData" stripe>
                        <el-table-column prop="MallID" label="商场ID" width="80"></el-table-column>
                        <el-table-column prop="Method" label="接口名称"></el-table-column>
                        <el-table-column label="平均响应时间(毫秒)">
                            <template slot-scope="{ row }">
                               <span style="color: white;text-align: center;width:56px;" :class="showMiss(row.AvgTime)">{{ row.AvgTime }}</span>
                            </template>
                        </el-table-column>
                        <el-table-column label="最大响应时间(毫秒)">
                            <template slot-scope="{ row }">
                               <span style="color: white;text-align: center;width:56px;" :class="showMiss(row.MaxTime)">{{ row.MaxTime }}</span>
                            </template>
                        </el-table-column>
                        <el-table-column label="最小响应时间(毫秒)">
                            <template slot-scope="{ row }">
                               <span style="color: white;text-align: center;width:56px;" :class="showMiss(row.MinTime)">{{ row.MinTime }}</span>
                            </template>
                        </el-table-column>
                        <el-table-column prop="Count" label="总调用次数" ></el-table-column>
                        <el-table-column prop="SuccessCount" label="正常次数"></el-table-column>
                        <el-table-column prop="TimeOutCount" label="超时次数"></el-table-column>
                        <el-table-column prop="TotalErrorCount" label="异常次数"></el-table-column>
                        <el-table-column label="超时率(%)">
                            <template slot-scope="{ row }">
                               <span >{{ (parseFloat(row.TimeOutCount*100) / parseFloat(row.Count)).toFixed(0) }}%</span>
                            </template>
                        </el-table-column>
                    </el-table>
                </div>
            </div>
            <div v-if="reportMsg" style="padding: 20px 40px;">
                <span v-html="reportMsg" style="font-size: 18px;font-weight: bold;"></span>
            </div>
        </div>
    </div>
</template>

<script>
import {
    RealTimeReport
} from "@/api/monitor";
import moment from "moment";
import MallSelect from "@/components/mallSelect";
import * as echarts from 'echarts'
import { GetMallList, GetCommonApiList } from "@/api/customtools";
export default {
    components: {MallSelect},
    data() {
        return {
            pickerOptions: {
                shortcuts: [{
                    text: '最近10分钟',
                    onClick(picker) {
                        const start = moment().subtract(10, 'minutes');
                        const end = moment();
                        picker.$emit('pick', [start, end]);
                    }
                }, {
                    text: '最近30分钟',
                    onClick(picker) {
                        const start = moment().subtract(30, 'minutes');
                        const end = moment();
                        picker.$emit('pick', [start, end]);
                    }
                },
                {
                    text: '最近1小时',
                    onClick(picker) {
                        const start = moment().subtract(60, 'minutes');
                        const end = moment();
                        picker.$emit('pick', [start, end]);
                    }
                },
                {
                    text: '今天',
                    onClick(picker) {
                        const start = moment().startOf('day');
                        const end = moment().endOf('day');
                        picker.$emit('pick', [start, end]);
                    }
                },
                {
                    text: '昨天',
                    onClick(picker) {
                        const start = moment().subtract(1, 'days').startOf('day');
                        const end = moment().subtract(1, 'days').endOf('day');
                        picker.$emit('pick', [start, end]);
                    }
                },
                {
                    text: '最近七天',
                    onClick(picker) {
                        const start = moment().subtract(7, 'days').startOf('day');
                        const end = moment().endOf('day');
                        picker.$emit('pick', [start, end]);
                    }
                }
                ]
            },
            searchData: {
                Times: [this.$moment().subtract(10, 'minutes'), this.$moment()]
            },
            apiList: [],
            mallList: [],
            myChart: null,
            chartHeight: 300,
            reportMsg: null,
            viewChart: true,
            tableData: [],
            listLoading: false
        };
    },
    mounted() {
        this.getInitData();
    },

    methods: {
        switchView() {
            this.viewChart = !this.viewChart
            if (this.viewChart && this.myChart) {
                this.myChart.dispose();
                this.myChart = null;
            }
            this.getList()
        },
        getList() {
            if(this.searchData.Times == null || this.searchData.Times.length == 0){
                this.$message.error("请输入时间范围")
                return;
            }
            if (this.searchData.Times != null && this.searchData.Times.length == 2) {
                if(!this.$moment(this.searchData.Times[0]).isSame(this.$moment(this.searchData.Times[1]), 'month')){
                    this.$message.error("不支持跨月查询")
                    return;
                }
                this.searchData.StartTime = this.$moment(this.searchData.Times[0]).format('yyyy-MM-DD HH:mm:ss')
                this.searchData.EndTime = this.$moment(this.searchData.Times[1]).format('yyyy-MM-DD HH:mm:ss')
            }
            
            this.searchData.IsCharts = this.viewChart
            this.listLoading = true
            RealTimeReport(this.searchData).then(response => {
                if (response.m == 1 && response.d) {
                    this.viewChart ? this.loadEcharts(response.d) : this.loadTable(response.d)
                    this.listLoading = false
                }
            });
        },
        loadTable(data) {
            this.tableData = data.RealTimeList
        },
        async getInitData() {
            let response = await GetMallList({})
            if (response.m == 1) {
                this.mallList = response.d;
                this.searchData.MallID=response.d[0].MallID
            }
            GetCommonApiList({}).then(response => {
                if (response.m == 1) {
                    this.apiList = response.d;
                }
            });
            this.getList();
        },
        loadEcharts(data) {
            if (!this.myChart) {
                this.myChart = echarts.init(
                    document.getElementById("echart")
                );
            }
            this.chartHeight = data.YAxislsList.length * 60 + 50;
            console.log(this.chartHeight)
            this.reportMsg = data.StatisticsMsg
            var option = {
                tooltip: {
                    trigger: 'axis',
                    axisPointer: {
                        // Use axis to trigger tooltip
                        type: 'shadow' // 'shadow' as default; can also be 'line' or 'shadow'
                    },
                    textStyle: {
                        fontSize: 15, // 提示框文字大小
                        color: 'rgb(51, 51, 51)' // 提示框文字颜色
                    },
                },
                legend: {},
                grid: {
                    left: '3%',
                    right: '4%',
                    bottom: '3%',
                    containLabel: true
                },
                xAxis: {
                    type: 'value'
                },
                yAxis: {
                    type: 'category',
                    data: data.YAxislsList,
                    axisLabel: {
                        fontSize: 16, // 字体大小
                        color: 'rgb(51, 51, 51)' // 字体颜色
                    }
                },
                series: []
            };
            var series = []
            data.SeriesDataList.forEach(element => {
                series.push({
                    name: element.SeriesType,
                    type: 'bar',
                    stack: 'total',
                    barMinWidth: 30,
                    label: {
                        show: false
                    },
                    itemStyle: {
                        color: element.Color // 自定义系列颜色
                    },
                    emphasis: {
                        focus: 'series'
                    },
                    data: element.Data
                })
            });
            option.series = series
            this.myChart.resize({
                height: this.chartHeight
            });
            this.myChart.setOption(option);
        },
        showMiss(mills){
            var cls = "tag7";
            if(mills <=100)
            {
                cls = "tag3";
            }
            else if(mills <=200)
            {
                cls = "tag4";
            }
            else if(mills <=500)
            {
                cls = "tag5";
            }
            else if(mills <=1000)
            {
                cls = "tag6";
            }
            return "tag "+cls;
        }
    },
    filters: {

    }
};
</script>
<style scoped>
#echart {
    width: 100%;
    height: 100%;
}
.tag3 {
    background-color: #20b3ab;
}

.tag4 {
    background-color: #228b22;
}

.tag5 {
    background-color: #ffd700;
}

.tag6 {
    background-color: #ffa500;
}

.tag7 {
    background-color: #f18181;
}

.tag {
    border-radius: 5px;
    display: inline-block;
    height: 20px;
    margin-right: 5px;
    vertical-align: bottom;
    width: 32px;
}
</style>