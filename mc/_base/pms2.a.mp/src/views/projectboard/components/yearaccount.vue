<template>
  <div class="p_title">项目年度贡献金额</div>
  <div id="ec_year" class="ec_year"></div>
</template>

<script lang="ts" setup>
import * as echarts from 'echarts'
import { onMounted, nextTick, ref } from 'vue'
import { GetYearAmount } from '@/api/applys'
import { useRoute } from "vue-router";

const route = useRoute()

const getYearAmount = async () => {
  const mallId = route.query.mallId
  if (!mallId) return
  const res: any = await GetYearAmount({ mallId })
  if (res.m === 1 && res?.d?.data) {
    const list = ((res.d.data || []).map(m => ({ timestr: new Date(m.year).getTime(), ...m }))).sort((a, b) => a.timestr - b.timestr)
    const yearList = list.map(m => m.yearStr)
    const signs = list.map(m => m.signAmount)
    const signsAgain = list.map(m => m.maintAmount)
    const signsNumber = list.map(m => m.signCount)
    const signsAgainNumber = list.map(m => m.maintCount)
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
          name: '签约金额',
          itemStyle: {
            color: '#409EFF'
          }
        }, {
          name: '续约金额',
          itemStyle: {
            color: 'rgb(55, 203, 203)'
          }
        }, {
          name: '签约个数',
          itemStyle: {
            color: 'rgb(247, 201, 67)'
          }
        }, {
          name: '续约个数',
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
          axisPointer: {
            type: 'shadow'
          }
        }
      ],
      yAxis: [
        {
          type: 'value',
          name: '（元）',
          min: 0,
          max: 500000,
          interval: 100000,
          axisLabel: {
            formatter: '{value}'
          }
        },
        {
          type: 'value',
          name: '（个）',
          min: 0,
          max: 75,
          interval: 15,
          axisLabel: {
            formatter: '{value}'
          }
        }
      ],
      series: [
        {
          name: '签约金额',
          type: 'bar',
          tooltip: {
            valueFormatter: function (value) {
              return value;
            }
          },
          label: {
            show: true,
            position: 'top',
            formatter: function ({ value }) {
              return `${Math.floor(value / 10000)}w`
            }
          },
          itemStyle: {
            color: '#409EFF'
          },
          data: signs
        },
        {
          name: '续约金额',
          type: 'bar',
          tooltip: {
            valueFormatter: function (value) {
              return value;
            }
          },
          label: {
            show: true,
            position: 'top',
            formatter: function ({ value }) {
              return `${Math.floor(value / 10000)}w`
            }
          },
          itemStyle: {
            color: 'rgb(55, 203, 203)'
          },
          data: signsAgain
        },
        {
          name: '签约个数',
          type: 'line',
          yAxisIndex: 1,
          tooltip: {
            valueFormatter: function (value) {
              return value;
            }
          },
          lineStyle: {
            color: 'rgb(247, 201, 67)'
          },
          data: signsNumber
        },
        {
          name: '续约个数',
          type: 'line',
          yAxisIndex: 1,
          tooltip: {
            valueFormatter: function (value) {
              return value;
            }
          },
          lineStyle: {
            color: 'rgb(247, 140, 178)'
          },
          data: signsAgainNumber
        }
      ]
    }
    const chartDom = document.getElementById('ec_year')
    const myChart = echarts.init(chartDom);
    myChart.setOption(option)
  }
}




onMounted(() => {
  getYearAmount()
})
</script>

<style lang="scss">
.p_title {
  font-size: 16px;
  line-height: 48px;
  padding-left: 20px;
}

.ec_year {
  height: 360px;
}
</style>