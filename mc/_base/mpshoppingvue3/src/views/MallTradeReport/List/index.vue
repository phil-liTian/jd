<template>
  <el-card  >
    <h3>交易趋势查询</h3>
    <el-divider />
    <el-form ref="formRef" :model="searchForm" label-width="100px">
      <el-row :gutter="20">
        <el-col :span="12">
          <el-form-item label="订单时间" prop="dateRange">
            <el-date-picker
              v-model="dateRange"
              type="daterange"
              range-separator="至"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
              value-format="YYYY-MM-DD"
              :clearable="true"
              style="width: 400px"
            />
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" :icon="Search" @click="handleSearch">交易趋势查询</el-button>
        <el-button round plain icon="RefreshLeft" @click="handleReset">重置</el-button>
      </el-form-item>
      <el-divider />
      <el-form-item label-width="0">
        <el-button type="primary" :icon="Download" @click="handleExport">导出Excel</el-button>
      </el-form-item>
    </el-form>
  </el-card>

    <el-card v-if="showCharts" style="margin: 0 12px" class="cardStyle">
      <div ref="tradeChartRef" class="chart-container"></div>
    </el-card>

    <el-card v-if="showCharts" style="margin: 0 12px" class="cardStyle">
      <div ref="amountChartRef" class="chart-container"></div>
    </el-card>

    <el-card v-if="showCharts" style="margin: 0 12px" class="cardStyle">
      <div ref="conversionChartRef" class="chart-container"></div>
    </el-card>
</template>

<script setup lang="ts">
import { ref, onMounted, onUnmounted } from 'vue';
import { Search, Download, RefreshLeft } from '@element-plus/icons-vue';
import * as echarts from 'echarts';
import store from '@/store';
import { MallTradeReportTradeReportAPI, MallTradeReportTradeReportExportAPI } from './api';
import { ElMessage, ElMessageBox } from 'element-plus';

const router = useRouter();

defineOptions({
  name: 'MallTradeReportList'
});

const searchForm = ref({
  MallID: store.getters.mallId,
  StartTime: '',
  EndTime: ''
});

const formRef = ref();
const dateRange = ref<string[]>([]);
const showCharts = ref(false);
const handling = ref(false);

// 图表引用
const tradeChartRef = ref<HTMLDivElement>();
const amountChartRef = ref<HTMLDivElement>();
const conversionChartRef = ref<HTMLDivElement>();

// 图表实例
let tradeChart: echarts.ECharts | null = null;
let amountChart: echarts.ECharts | null = null;
let conversionChart: echarts.ECharts | null = null;

// 初始化图表
const initCharts = () => {
  if (tradeChartRef.value) {
    tradeChart = echarts.init(tradeChartRef.value);
  }
  if (amountChartRef.value) {
    amountChart = echarts.init(amountChartRef.value);
  }
  if (conversionChartRef.value) {
    conversionChart = echarts.init(conversionChartRef.value);
  }
};

// 渲染交易趋势图表（订单数量）
const renderTradeChart = (categories: string[], series: any[]) => {
  if (!tradeChart) return;
  
  const option = {
    title: {
      text: '交易趋势分析'
    },
    tooltip: {
      trigger: 'axis',
      axisPointer: {
        type: 'cross'
      }
    },
    legend: {
      data: series.map(s => s.name),
      layout: 'vertical',
      left: 150,
      top: 100
    },
    xAxis: {
      type: 'category',
      data: categories,
      boundaryGap: false
    },
    yAxis: {
      type: 'value',
      name: '订单数量'
    },
    series: series.map(s => ({
      name: s.name,
      data: s.data,
      type: 'line',
      areaStyle: {
        opacity: 0.5
      },
      smooth: true,
      tooltip: {
        valueSuffix: ' 笔订单'
      }
    }))
  };
  
  tradeChart.setOption(option, true);
};

// 渲染交易金额趋势图表
const renderAmountChart = (categories: string[], series1: any[]) => {
  if (!amountChart) return;
  
  const option = {
    title: {
      text: '交易趋势分析'
    },
    tooltip: {
      trigger: 'axis',
      axisPointer: {
        type: 'cross'
      }
    },
    legend: {
      data: series1.map(s => s.name),
      layout: 'vertical',
      left: 150,
      top: 100
    },
    xAxis: {
      type: 'category',
      data: categories,
      boundaryGap: false
    },
    yAxis: {
      type: 'value',
      name: '付款金额'
    },
    series: series1.map(s => ({
      name: s.name,
      data: s.data,
      type: 'line',
      areaStyle: {
        opacity: 0.5
      },
      smooth: true,
      tooltip: {
        valueSuffix: ' 元'
      }
    }))
  };
  
  amountChart.setOption(option, true);
};

// 渲染转换趋势图表
const renderConversionChart = (categories: string[], series2: any[]) => {
  if (!conversionChart) return;
  
  const option = {
    title: {
      text: '转换趋势分析'
    },
    tooltip: {
      trigger: 'axis',
      axisPointer: {
        type: 'cross'
      }
    },
    legend: {
      data: series2.map(s => s.name),
      layout: 'vertical',
      left: 150,
      top: 100
    },
    xAxis: {
      type: 'category',
      data: categories,
      boundaryGap: false
    },
    yAxis: {
      type: 'value',
      name: '转换率'
    },
    series: series2.map(s => ({
      name: s.name,
      data: s.data,
      type: 'line',
      areaStyle: {
        opacity: 0.5
      },
      smooth: true,
      tooltip: {
        valueSuffix: ' %'
      }
    }))
  };
  
  conversionChart.setOption(option, true);
};

// 重置表单
const handleReset = () => {
  formRef.value?.resetFields();
  dateRange.value = [];
  searchForm.value.StartTime = '';
  searchForm.value.EndTime = '';
  showCharts.value = false;
};

// 查询交易趋势
const handleSearch = async () => {
  if (dateRange.value && dateRange.value.length === 2) {
    searchForm.value.StartTime = dateRange.value[0];
    searchForm.value.EndTime = dateRange.value[1];
  } else {
    searchForm.value.StartTime = '';
    searchForm.value.EndTime = '';
  }

  try {
    const res: any = await MallTradeReportTradeReportAPI(searchForm.value);
    if (res.Code === 1) {
      const orderTradeReport = res.Data.OrderTradeReport;
      const categories = orderTradeReport.Dates;
      // 按照 Controller 逻辑构造 series 数据
      // series: 下单笔数 + 付款笔数
      const series = [
        { name: '下单笔数', data: orderTradeReport.Orders },
        { name: '付款笔数', data: orderTradeReport.PayOrders }
      ];
      // series1: 付款金额
      const series1 = [
        { name: '付款金额', data: orderTradeReport.Amounts }
      ];
      // series2: 转换率
      const series2 = [
        { name: '转换率', data: orderTradeReport.Percents }
      ];

      showCharts.value = true;
      
      // 等待DOM更新后渲染图表
      setTimeout(() => {
        if (!tradeChart || !amountChart || !conversionChart) {
          initCharts();
        }
        renderTradeChart(categories, series);
        renderAmountChart(categories, series1);
        renderConversionChart(categories, series2);
      }, 100);
    } else {
      ElMessage.error(res.Message || '获取数据失败');
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '网络请求失败');
  }
};

// 导出Excel
const handleExport = async () => {
  if (handling.value) {
    ElMessage.warning('操作处理中，请稍等！');
    return;
  }
  if (!dateRange.value || dateRange.value.length !== 2) {
    ElMessage.warning('请选择时间！');
    return;
  }
  const startTime = dateRange.value[0];
  const endTime = dateRange.value[1];
  const startDate = new Date(startTime);
  const endDate = new Date(endTime);
  const diffTime = endDate.getTime() - startDate.getTime();
  const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24));
  if (diffDays > 30) {
    ElMessage.warning('最多导出31天的数据！');
    return;
  }
  const params = {
    MallID: store.getters.mallId,
    StartTime: startTime,
    EndTime: endTime
  };
  handling.value = true;
  const res: any = await MallTradeReportTradeReportExportAPI(params); 
  handlerExportCommon(res)

}

// 窗口大小变化时重新渲染图表
const handleResize = () => {
  tradeChart?.resize();
  amountChart?.resize();
  conversionChart?.resize();
};

onMounted(() => {
  initCharts();
  window.addEventListener('resize', handleResize);
});

onUnmounted(() => {
  tradeChart?.dispose();
  amountChart?.dispose();
  conversionChart?.dispose();
  window.removeEventListener('resize', handleResize);
});
</script>

<style scoped lang="scss">
.chart-container {
  min-width: 310px;
  height: 400px;
  margin: 0 auto;
}
</style>
