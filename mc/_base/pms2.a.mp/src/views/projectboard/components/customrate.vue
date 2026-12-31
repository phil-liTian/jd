<template>
  <div class="p_title">客户满意度评分</div>
  <div id="ec_custom" class="ec_custom"></div>
</template>

<script lang="ts" setup>
import * as echarts from 'echarts'
import { onMounted, nextTick, ref } from 'vue'
import { useRoute } from "vue-router";
import { GetSatisfaction } from '@/api/applys'

const route = useRoute()

const getSatisfaction = async () => {
  const mallId = route.query.mallId
  if (!mallId) return
  const res: any = await GetSatisfaction({ mallId })
  if (res.m === 1 && res?.d?.data) {
    const list = ((res.d.data || []).map(m => ({timestr: new Date(m.periodTime).getTime(), ...m}))).sort((a, b) => a.timestr-b.timestr)
    const yearList = list.map(m => new Date(m.periodTime).getFullYear())
    const tickets = list.map(m => Number(m.prodScore))
    const activities = list.map(m => Number(m.operateScore))
    const option = {
      tooltip: {
        trigger: 'axis',
        axisPointer: {
          type: 'cross',
          crossStyle: {
            color: '#999'
          }
        }
      },
      toolbox: {
        feature: {}
      },
      legend: {
        data: [{
          name: '产品满意度',
          itemStyle: {
            color: '#409EFF'
          }
        },{
          name: '运营满意度',
          itemStyle: {
            color: 'rgb(55, 203, 203)'
          }
        }],
        bottom: 10
      },
      xAxis: [
        {
          type: 'category',
          data: yearList,
        }
      ],
      yAxis: {
        type: 'value',
        name: '（分）',
        min: 0,
        max: 5,
        interval: 1,
        axisLabel: {
          formatter: '{value}'
        }
      },
      series: [
        {
          name: '产品满意度',
          type: 'line',
          tooltip: {
            valueFormatter: function (value) {
              return value;
            }
          },
          label: {
            show: true,
            position: 'top'
          },
          lineStyle: {
            color: '#409EFF'
          },
          data: tickets
        },
        {
          name: '运营满意度',
          type: 'line',
          tooltip: {
            valueFormatter: function (value) {
              return value;
            }
          },
          label: {
            show: true,
            position: 'top'
          },
          lineStyle: {
            color: 'rgb(55, 203, 203)'
          },
          data: activities
        },
      ]
    }
    const chartDom = document.getElementById('ec_custom')
    const myChart = echarts.init(chartDom);
    myChart.setOption(option)
  }
}



onMounted(() => {
  getSatisfaction()
})
</script>

<style lang="scss">
.p_title {
  font-size: 16px;
  line-height: 48px;
  padding-left: 20px;
}
.ec_custom {
  height: 360px;
}
</style>