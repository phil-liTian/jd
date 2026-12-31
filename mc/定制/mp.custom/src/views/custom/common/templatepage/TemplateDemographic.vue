<template>
    <customLayout>

        <el-form :inline="true" :model="searchData" class="demo-form-inline  searchbox">
            <el-form-item label="日期">
                <el-select @change="dayChange" filterable v-model="searchData.day" placeholder="请选择日期">
                    <el-option v-for="item in days" :key="item" :label="item" :value="item">
                    </el-option>
                </el-select>
            </el-form-item>
            <el-form-item label="商场">
                <el-select @change="dayChange" clearable filterable v-model="searchData.MallID" placeholder="请选择商场">
                    <el-option v-for="item in mallList" :key="item.mallId" :label="item.mallName" :value="item.mallId">
                    </el-option>
                </el-select>
            </el-form-item>
            <!-- <el-form-item label="页面配置">
                <el-select @change="dayChange" clearable filterable v-model="searchData.configId" placeholder="请选择页面配置">
                    <el-option v-for="item in configs" :key="item.configId" :label="item.configName"
                        :value="item.configId">
                    </el-option>
                </el-select>
            </el-form-item> -->
        </el-form>

        <div class="content">

            <div id="TemplateDemographic">

            </div>
        </div>


    </customLayout>
</template>
<script>
import customLayout from "@/components/customLayout"
import { mapGetters } from "vuex";
import { TemplateDemographic, getDays } from "@/api/custompage-api";
import * as echarts from 'echarts/core';
import { GridComponent, LegendComponent } from 'echarts/components';
import { BarChart } from 'echarts/charts';
import { CanvasRenderer } from 'echarts/renderers';
import { getmallList } from "@/api/common";
echarts.use([GridComponent, LegendComponent, BarChart, CanvasRenderer]);
export default {
    components: {
        customLayout
    },
    data() {
        return {
            myChart: null,
            option: {
                xAxis: {
                    max: 'dataMax'
                },
                yAxis: {
                    type: 'category',
                    data: [],
                    inverse: true,
                    animationDuration: 10,
                    animationDurationUpdate: 600,
                    max: 30, // only the largest 3 bars will be displayed
                },
                series: [
                    {
                        realtimeSort: true,
                        name: `流量统计`,
                        type: 'bar',
                        data: [],
                        label: {
                            show: true,
                            position: 'right',
                            valueAnimation: true
                        }
                    }
                ],
                legend: {
                    show: true
                },
                animationDuration: 0,
                animationDurationUpdate: 600,
                animationEasing: 'linear',
                animationEasingUpdate: 'linear'
            },
            searchData: {
                day: "20240328",
                MallID: null,
                configId: null

            },
            days: [],
            mallList: [],
            configs: null
        };
    },
    filters: {
    },
    computed: {
        ...mapGetters(["mallId"]),
        sumRequest: function () {
            return this.option.series[0].data.reduce((v1, v2) => v1 + v2, 0)
        }
    },
    watch: {
        option: {
            deep: true,
            handler: function (newVal, oldVal) {
                this.myChart.setOption(
                    {
                        yAxis: {
                            data: []
                        },
                        series: [
                            {
                                type: 'bar',
                                data: []
                            }
                        ]
                    }
                )
                this.myChart.setOption(
                    {
                        yAxis: {
                            data: this.option.yAxis.data,
                            // max:this.option.yAxis.data.length
                        },
                        series: [
                            {
                                type: 'bar',
                                data: this.option.series[0].data,
                                name: `流量统计${this.sumRequest}`
                            }
                        ]
                    }
                )
            }
        }
    },
    mounted() {
        this.myChart = echarts.init(document.getElementById('TemplateDemographic'));
        this.myChart.setOption(this.option)
        setInterval(() => {
            this.getData()
        }, 5000);
        getDays({}).then(res => {
            this.days = res.d.data
            this.searchData.day = res.d.data[res.d.data.length - 1]
            this.getData()
        })
        getmallList().then(res => {
            this.mallList = res.d.data.map(x => {
                return {
                    mallId: x.mallId,
                    mallName: `【${x.mallId}】${x.mallName}`
                }
            })
        })

    },
    methods: {
        getData() {
            TemplateDemographic(this.searchData).then(res => {
                this.option.yAxis.data = res.d.data.keys
                this.option.series[0].data = res.d.data.values
                this.configs = res.d.data.source.filter(x => x.mallid == this.searchData.MallID).map(x => {
                    return {
                        configId: x.configId,
                        configName: `【${x.mallid}】${x.configName}`,
                    }
                })
            })
        },
        dayChange() {
            this.getData()
        }
    }
};
</script>
<style lang="scss" scoped>
#TemplateDemographic {
    height: 900px;
}

.searchbox {
    height: 20px;
    padding: 15px;
}

.content {
    margin-top: 20px;
}
</style>
