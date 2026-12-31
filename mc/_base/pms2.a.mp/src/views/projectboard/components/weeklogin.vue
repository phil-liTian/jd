<template>
  <div class="p_title">MP后台账号每周登录次数</div>
  <div id="ec_week" class="ec_week"></div>
</template>

<script lang="ts" setup>
import * as echarts from 'echarts'
import { onMounted, nextTick, ref } from 'vue'
import { useRoute } from "vue-router";
import { GetLoginStatic } from '@/api/applys'

const route = useRoute()

const getLoginStatic = async () => {
  const mallId = route.query.mallId
  if (!mallId) return
  const res: any = await GetLoginStatic({ mallId })
  if (res.m === 1 && res?.d?.data) {
    const list = ((res.d.data || []).map(m => ({timestr: new Date(m.startTime).getTime(), ...m}))).sort((a, b) => a.timestr-b.timestr)
    const yearList = list.map(m => ({value: m.period, textStyle: {fontSize: 12}}))
    const loginNum = list.map(m => m.count)
    const maxLoginNum = loginNum.reduce((a, b) => {
      if(a > b) return a
      return b
    })
    const minLoginNum = loginNum.reduce((a, b) => {
      if(a > b) return b
      return a
    })
    const interval = Math.ceil((maxLoginNum - 0)/5)
    const chartDom = document.getElementById('ec_week')
    const myChart = echarts.init(chartDom);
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
      xAxis: [
        {
          type: 'category',
          data: yearList,
          axisLabel: {
            interval: 0
          }
        }
      ],
      yAxis: {
        type: 'value',
        name: '（次）',
        min: 0,
        max: maxLoginNum,
        interval: interval,
        axisLabel: {
          formatter: '{value}'
        }
      },
      series: [
        {
          name: '登录次数',
          type: 'line',
          label: {
            show: true,
            position: 'top'
          },
          tooltip: {
            valueFormatter: function (value) {
              return value;
            }
          },
          lineStyle: {
            color: '#409EFF'
          },
          data: loginNum
        }
      ]
    }
    myChart.setOption(option)
  }
}

onMounted(() => {
  getLoginStatic()
})
</script>

<style lang="scss">
.p_title {
  font-size: 16px;
  line-height: 48px;
  padding-left: 20px;
}

.ec_week {
  height: 360px;
}
</style>