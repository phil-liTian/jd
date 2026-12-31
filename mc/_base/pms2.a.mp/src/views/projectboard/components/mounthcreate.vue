<template>
  <div class="p_title">券、活动、团购、积分换礼每月创建数</div>
  <div id="ec_mounth" class="ec_mounth"></div>
</template>

<script lang="ts" setup>
import * as echarts from 'echarts'
import { onMounted, nextTick, ref } from 'vue'

const yearList = Array.from({length: 12}).map((m,i) => `${new Date().getFullYear() - (11-i)}-${Math.floor(Math.random()*12)}`)
const tickets = ref(Array.from({length: 12}).map(m => Math.random()*500))
const activities = ref(Array.from({length: 12}).map(m => Math.random()*500))
const tuan = ref(Array.from({length: 12}).map(m => Math.random()*500))
const points = ref(Array.from({length: 12}).map(m => Math.random()*500))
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
      name: '券',
      itemStyle: {
        color: '#409EFF'
      }
    },{
      name: '活动',
      itemStyle: {
        color: 'rgb(55, 203, 203)'
      }
    },{
      name: '团购',
      itemStyle: {
        color: 'rgb(247, 201, 67)'
      }
    },{
      name: '积分换礼',
      itemStyle: {
        color: 'rgb(247, 140, 178)'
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
    name: '（个）',
    min: 0,
    max: 500,
    interval: 100,
    axisLabel: {
      formatter: '{value}'
    }
  },
  series: [
    {
      name: '券',
      type: 'line',
      tooltip: {
        valueFormatter: function (value) {
          return value;
        }
      },
      lineStyle: {
        color: '#409EFF'
      },
      data: tickets.value
    },
    {
      name: '活动',
      type: 'line',
      tooltip: {
        valueFormatter: function (value) {
          return value;
        }
      },
      lineStyle: {
        color: 'rgb(55, 203, 203)'
      },
      data: activities.value
    },
    {
      name: '团购',
      type: 'line',
      tooltip: {
        valueFormatter: function (value) {
          return value;
        }
      },
      lineStyle: {
        color: 'rgb(247, 201, 67)'
      },
      data: tuan.value
    },
    {
      name: '积分换礼',
      type: 'line',
      tooltip: {
        valueFormatter: function (value) {
          return value;
        }
      },
      lineStyle: {
        color: 'rgb(247, 140, 178)'
      },
      data: points.value
    }
  ]
}

onMounted(() => {
  nextTick(() => {
    const chartDom = document.getElementById('ec_mounth')
    const myChart = echarts.init(chartDom);
    myChart.setOption(option)
  })
})
</script>

<style lang="scss">
.p_title {
  font-size: 16px;
  line-height: 48px;
  padding-left: 20px;
}
.ec_mounth {
  height: 360px;
}
</style>