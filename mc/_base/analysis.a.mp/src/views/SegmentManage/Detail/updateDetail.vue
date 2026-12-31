<template>
  <div class="update-detail">
    <div class="title">
      <h2>分群更新明细</h2>
    </div>
    <div class="temp-main">
      <div class="table-setting">
        <extDatetime
          :key="extDatetimeKey2"
          :proptimeidx="0"
          :propDate="chartTime"
          @timechange="
            item => {
              timechange(0, item)
            }
          "
        />
        <i class="el-icon-download" v-if="this.totalTableData.length > 0 && $commonJs._point('BI_F1008')" title="导出" @click="downExcel"></i>
      </div>
      <el-table :data="showTable" border>
        <el-table-column prop="cycleDay" label="分群数据更新截止日期"></el-table-column>
        <el-table-column label="分群明细">
          <template v-if="$commonJs._point('BI_F1005') || $commonJs._point('BI_F1006')" slot-scope="scope">
            <el-popover placement="right" width="180" trigger="click">
              <ul class="detail-btns">
                <li v-if="$commonJs._point('BI_F1005')" @click="onRedirectList(scope.row)">查看用户明细</li>
                <li v-if="$commonJs._point('BI_F1006')" @click="onRedirectionInsight(scope.row)">查看用户画像</li>
              </ul>
              <el-button slot="reference" type="text" size="medium">{{ scope.row.count }} </el-button>
            </el-popover>
          </template>
          <template v-else>
            {{ scope.row.count }}
          </template>
        </el-table-column>
        <el-table-column prop="updateTime" label="分群更新完成时间"></el-table-column>
      </el-table>
      <el-pagination
        small
        layout="total, sizes, prev, pager, next, jumper"
        :total="paging.availCnt"
        :page-size="paging.size"
        :page-sizes="sizes"
        :current-page="paging.index + 1"
        @size-change="onSizeChanged"
        @current-change="onPageChanged"
      ></el-pagination>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import BI_config from '@/utils/config'
import { downloadExcel } from '@/components/chartBox/downExcel.js'
import { postCdpSegmentMirrorList } from '@/api/cdpapi'

export default {
  props: ['detailInfo'],
  name: 'updateDetail',
  data() {
    return {
      totalTableData: [],
      showTable: [],
      paging: {
        index: 0,
        size: 10,
        availCnt: 0,
      },
      sizes: [10, 20, 50],
      maxHeight: 0,

      extDatetimeKey2: 0,
      chartTime: [{ start: '', end: '', mode: 'Absolute' }],
    }
  },
  computed: {
    ...mapState({}),
  },
  async created() {
    this.initChartTime()
    this.barData = await this.getTagHistoryResults(this.chartTime)
  },
  methods: {
    async timechange(idx, item) {
      this.chartTime[idx] = item
      this.extDatetimeKey2++
      await this.getTagHistoryResults(this.chartTime)
    },
    async getTagHistoryResults(chartTime) {
      const param = {
        segmentID: this.$route.params.bookmarkId,
        startDate: '',
        endDate: '',
        paging: {
          size: 10000,
          index: 0,
        },
      }

      if (chartTime[0].mode == 'Absolute') {
        param.startDate = chartTime[0].start
        param.endDate = chartTime[0].end
      } else {
        let showtime = this.$commJs1.getshowdata(this, chartTime[0]).split('~')
        param.startDate = showtime[0]
        param.endDate = showtime[1]
      }
      let res = await postCdpSegmentMirrorList(param)
      this.totalTableData = res.data.list
      this.getList()

      this.loading = false
    },
    downExcel() {
      const opts = {
        styleSet: {
          enablePivot: 'close',
          aggregation: 'none',
        },
      }
      const col = [
        {
          label: '分群数据更新截止日期',
          prop: 'cycleDay',
        },
        {
          label: '分群明细',
          prop: 'count',
        },
        {
          label: '分群更新完成时间',
          prop: 'updateTime',
        },
      ]
      const setting = {
        propSet: {
          props: [],
        },
      }
      downloadExcel('分群明细导出', opts, this.totalTableData, col, {}, setting, 1, '分群明细导出')
    },
    getList() {
      this.showTable = this.totalTableData.slice(this.paging.index * this.paging.size, (this.paging.index + 1) * this.paging.size)
    },
    initChartTime() {
      let timerange = { end: this.moment().format('YYYY-MM-DD'), mode: 'Absolute' }
      if (this.detailInfo.mirroredOn) {
        timerange.end = this.moment(this.detailInfo.mirroredOn).format('YYYY-MM-DD')
      }
      if (!this.detailInfo.triggerRule.triggerOn) {
        timerange.start = this.moment(timerange.end)
          .add(-14, 'day')
          .format('YYYY-MM-DD')
      } else if (this.detailInfo.triggerRule.triggerOn.unit == 'day') {
        timerange.start = this.moment(timerange.end)
          .add(-14, 'day')
          .format('YYYY-MM-DD')
      } else if (this.detailInfo.triggerRule.triggerOn.unit == 'week') {
        timerange.start = this.moment(timerange.end)
          .add(-3, 'month')
          .format('YYYY-MM-DD')
      } else if (this.detailInfo.triggerRule.triggerOn.unit == 'month') {
        timerange.start = this.moment(timerange.end)
          .add(-12, 'month')
          .format('YYYY-MM-DD')
      } else if (this.detailInfo.triggerRule.triggerOn.unit == 'year') {
        timerange.start = this.moment(timerange.end)
          .add(-3, 'year')
          .format('YYYY-MM-DD')
      }
      this.chartTime[0] = timerange
    },
    onSizeChanged(size) {
      this.paging.size = size
      this.getList()
    },
    onPageChanged(page) {
      this.paging.index = page - 1
      this.getList()
    },
    initHeight() {
      let height = document.documentElement.clientHeight
      this.maxHeight = height - 330
    },
    onRedirectList(row) {
      let query = {
        id: this.detailInfo.id,
        reference: 'cdp_segment_mirror',
        cycleDay: row.cycleDay,
      }
      let routes = this.$router.resolve({
        path: `${BI_config.analysisProxy}/cdp/entityList/${this.$route.params.projectID}/${this.detailInfo.actor}`,
        hash: this.$commonJs.setUrl(query),
        query: { projectID: this.$route.query.projectID },
      })
      window.open(routes.href)
    },
    onRedirectionInsight(row) {
      let query = {
        name: '',
        reference: 'cdp_segment_mirror',
        actor: 'user',
        rule: {
          id: this.detailInfo.id,
          cycleDay: row.cycleDay,
        },
      }
      let routes = this.$router.resolve({
        path: `${BI_config.analysisProxy}/insight/detail/${this.$route.params.projectID}`,
        hash: this.$commonJs.setUrl(query),
        query: { projectID: this.$route.query.projectID },
      })
      window.open(routes.href)
    },
  },
  mounted() {
    const _this = this
    this.initHeight()
    window.onresize = function() {
      _this.initHeight()
    }
  },
}
</script>

<style lang="scss" scoped>
.update-detail {
  margin-bottom: 20px;
  padding: 15px;
  border: 1px solid #d4dced;
  border-radius: 10px;
  .title {
    display: flex;
    align-items: center;
    i {
      margin-right: 5px;
      color: #999;
      font-size: 18px;
    }
    h2 {
      font-size: 18px;
      color: #244159;
    }
  }
  .temp-main {
    .table-setting {
      display: flex;
      align-items: center;
      justify-content: space-between;
      line-height: 32px;
      span {
        font-size: 12px;
      }
      i {
        background: #f4f6f9;
        border-radius: 4px;
        font-size: 14px;
        padding: 6px;
        margin-right: 5px;
        display: inline-block;
        @include high_color1($highcolor-cheng);
        cursor: pointer;
      }
    }
    .num {
      @include high_color1($highcolor-cheng);
      font-size: 20px;
      line-height: 50px;
    }
    span {
      color: #7b829e;
    }
  }
  ::v-deep .el-table {
    .el-table__cell {
      .cell {
        line-height: 32px;
      }
    }
  }
}
</style>
<style lang="scss">
.el-popper {
  .detail-btns {
    li {
      line-height: 26px;
      cursor: pointer;
      &:hover {
        @include high_color1($highcolor-cheng);
      }
    }
  }
}
</style>
