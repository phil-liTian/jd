<template>
  <div class="tag-detail">
    <div class="tag-detail-top">
      <h3>{{ propinfo.labelName }}</h3>
      <p>{{ propinfo.content }}</p>
      <ul class="tag-fields">
        <li v-for="(item, index) in tagFields" :key="index">
          <label>{{ item.name }}：</label>
          <span>{{ item.value }}</span>
        </li>
      </ul>
    </div>
    <el-tabs v-model="tabName" @tab-click="onTabChanged">
      <el-tab-pane label="用户人数分布" name="userDistribution"> </el-tab-pane>
      <el-tab-pane label="查看历史数据" name="historyData"> </el-tab-pane>
    </el-tabs>
    <div class="detail-main distribution-main" v-if="tabName == 'userDistribution'">
      <!-- 覆盖用户数 -->
      <div class="detail-item detail-distribution-pie">
        <distributionPie :propinfo="propinfo" :chartColor="chartColor" />
      </div>
      <!-- 标签用户分布 -->
      <div class="detail-item detail-distribution-bar">
        <distributionBar :propinfo="propinfo" :chartColor="chartColor" />
      </div>
    </div>
    <div class="detail-main" v-if="tabName == 'historyData'">
      <!-- 标签更新趋势 -->
      <div class="detail-item detail-history-bar">
        <historyBar :propinfo="propinfo" :chartColor="chartColor" @time-change="timeChange" />
      </div>
      <!-- 标签更新明细-->
      <div class="detail-item detail-history-table">
        <historyTable :key="JSON.stringify(chartTime)" v-if="chartTime.length" :propinfo="propinfo" :propChart="propChart" />
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import BI_config from '@/utils/config'
import _ from 'lodash'
import distributionPie from './distributionPie.vue'
import distributionBar from './distributionBar.vue'
import historyBar from './historyBar.vue'
import historyTable from './historyTable.vue'
import jsondata from '@/jsondatas/staticdata.js'

export default {
  name: 'tagdetail',
  components: {
    distributionPie,
    distributionBar,
    historyBar,
    historyTable,
  },
  props: ['propinfo', 'labelDicts', 'labelInfo', 'labelSources'],
  data() {
    return {
      tagFields: [],
      tabName: 'userDistribution',
      allColor: jsondata.allColor,
      chartColor: [],
      chartTime: [],
      propChart: '',
    }
  },
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
    }),
  },
  async created() {
    this.init()
    this.initTagFields()

    console.log(this.propinfo)
  },
  methods: {
    init() {
      this.getcolor()
    },
    getcolor() {
      let mainColor = this.basicInfo.project.mainColor
      this.chartColor = this.allColor['color' + mainColor][0]
    },
    initTagFields() {
      let tagCategoryName = ''
      this.labelDicts[this.labelInfo.code][this.propinfo.labelCategoryID].forEach((x, i) => {
        if (i < this.labelDicts[this.labelInfo.code][this.propinfo.labelCategoryID].length - 1) {
          tagCategoryName += x + ' / '
        } else {
          tagCategoryName += x
        }
      })
      this.tagFields = [
        {
          name: '标签ID',
          value: this.propinfo.id,
        },
        {
          name: '所属分类',
          value: tagCategoryName,
        },
        {
          name: '标签属性',
          value: this.propinfo.isGroupLabel ? '集团标签' : '项目标签',
        },
        {
          name: '创建方式',
          value: this.labelSources[this.propinfo.labelSource] || (this.labelInfo.code == 'Default' && '规则创建') || '手动打标',
        },
        {
          name: '更新人',
          value: this.propinfo.updater,
        },
        {
          name: '更新时间',
          value: this.propinfo.updateTime,
        },
      ]
    },

    onTabChanged() {},
    timeChange(item) {
      this.chartTime = item.chartTime
      this.propChart = item
    },
  },
}
</script>

<style lang="scss" scoped>
.tag-detail {
  height: 100%;
  padding: 0 20px 20px;
  .tag-detail-top {
    h3 {
      font-size: 16px;
      margin-bottom: 10px;
    }
    p {
      color: #666;
      margin-bottom: 10px;
    }
    .tag-fields {
      display: flex;
      li {
        margin-right: 30px;
      }
    }
  }
  .el-tabs {
    margin-top: 10px;
  }
  .detail-main {
    padding-bottom: 10px;
    .detail-item {
      margin: 10px;
      border: 1px solid #e8ecf6;
      border-radius: 8px;
    }
    &.distribution-main {
      display: flex;
      margin-left: -10px;
      margin-right: -10px;
      height: calc(100% - 110px);
      min-height: 600px;
      .detail-distribution-pie {
        width: calc(30% - 20px);
        min-width: 310px;
        padding: 15px;
      }
      .detail-distribution-bar {
        width: calc(70% - 20px);
        padding: 15px;
      }
    }
  }
}
</style>
