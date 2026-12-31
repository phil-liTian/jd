<template>
  <div class="distribution-pie">
    <h3>覆盖用户数</h3>
    <div class="chart-box">
      <div ref="pieChart" style="width: 100%; height: 400px;"></div>
      <div class="chart-center">
        <span>覆盖率：{{ (propinfo.userCoverage * 100).toFixed(2) }}%</span>
        <span>{{ propinfo.count }}</span>
      </div>
    </div>
    <div class="chart-foot">
      <ul>
        <li>
          <label>标签状态：</label>
          <span>{{ propinfo.labelStage == 'Success' ? '已更新' : propinfo.labelStage == 'Failure' ? '更新失败' : '更新中' }}</span>
        </li>
        <li>
          <label>最后一次执行时间：</label>
          <span>{{ propinfo.lastExecution }}</span>
        </li>
        <li>
          <label>更新方式：</label>
          <span>{{ updateModes[propinfo.updateMode] || '手动' }}</span>
        </li>
      </ul>
      <el-button type="text" size="medium" @click.native.prevent="onRedirect">
        查看用户列表 >
      </el-button>
    </div>
  </div>
</template>

<script>
import * as echarts from 'echarts'
import BI_config from '@/utils/config'
import { getValidateProjectAccess } from '@/api/tagtree'

export default {
  name: 'distributionPie',
  props: ['propinfo', 'chartColor'],
  data() {
    return {
      chart: null,
      updateModes: {
        immediate: '手动',
        regular_day: '定时_每日',
        regular_week: '定时_每周',
        regular_month: '定时_每月',
        regular_year: '定时_每年',
      },
    }
  },
  mounted() {
    this.initChart()
    window.addEventListener('resize', this.handleResize)
  },
  methods: {
    initChart() {
      this.chart = echarts.init(this.$refs.pieChart)

      const option = {
        tooltip: {
          trigger: 'item',
          show: false,
        },
        color: this.chartColor,
        legend: {
          show: false,
        },
        series: [
          {
            name: '',
            type: 'pie',
            radius: ['60%', '80%'],
            avoidLabelOverlap: false,
            itemStyle: {
              borderColor: '#fff',
              borderWidth: 2,
            },
            label: {
              show: false,
              position: 'center',
            },
            emphasis: {
              label: {
                show: false,
              },
            },
            labelLine: {
              show: false,
            },
            data: [
              { value: this.propinfo.userCoverage, name: '用户数' },
              { value: 1 - this.propinfo.userCoverage, name: '其余用户数' },
            ],
          },
        ],
      }
      this.chart.setOption(option)
    },
    handleResize() {
      if (this.chart) {
        this.chart.resize()
      }
    },
    async onRedirect() {
      const row = this.propinfo
      if (row.isGroupLabel && (await this.isProjectAccess(row))) {
      } else if (row.isGroupLabel) {
        this.$message.error('您未分配当前集团标签引用的项目权限，暂不支持查看明细')
        return
      }
      let query = {
        group: row.groupName,
        value: row.groupValue,
        tagName: row.nameCN,
        labelID: row.id,
        checkAll: true,
      }
      let routes = this.$router.resolve({
        path: `${BI_config.analysisProxy}/tag/entityList/${this.$route.params.projectID}/${this.$route.query.actorCode}`,
        hash: this.$commonJs.setUrl(query),
        query: { projectID: this.$route.query.projectID },
      })
      window.open(routes.href)
    },
    // 项目访问权限
    async isProjectAccess(row) {
      const res = await getValidateProjectAccess({ labelID: row.id })
      return res && res.data
    },
  },
  beforeUnmount() {
    if (this.chart) {
      this.chart.dispose()
    }
    window.removeEventListener('resize', this.handleResize)
  },
}
</script>

<style lang="scss" scoped>
.distribution-pie {
  width: 100%;
  height: 100%;
  .chart-box {
    width: 100%;
    position: relative;
    .chart-center {
      position: absolute;
      width: 100%;
      height: 60px;
      left: 0;
      top: calc(50% - 30px);
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      span {
        line-height: 30px;
      }
    }
  }
  .chart-foot {
    ul {
      li {
        display: flex;
        align-items: center;
        justify-content: center;
        margin-bottom: 10px;
      }
    }
    .el-button {
      display: block;
      margin: 0 auto;
    }
  }
}
</style>
