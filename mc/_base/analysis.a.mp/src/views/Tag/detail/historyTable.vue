<template>
  <div class="history-table">
    <h3>标签更新明细</h3>
    <div class="temp-main">
      <div class="table-setting">
        <extDatetime :proptimeidx="0" :propDate="chartTime" :isdisabled="true" />
        <i class="el-icon-download" v-if="this.totalTableData.length > 0 && $commonJs._point('BI_F1008')" title="导出" @click="downExcel"></i>
      </div>
      <el-table :data="showTableData" border>
        <el-table-column v-for="tag in showColumns" :key="tag.prop" :prop="tag.prop" :label="tag.label">
          <template slot-scope="scope">
            <el-popover v-if="tag.prop == 'count'" placement="right" width="180" trigger="click">
              <ul class="detail-btns">
                <li v-if="$commonJs._point('BI_F1005')" @click="onRedirectList(scope.row)">查看用户明细</li>
                <li v-if="$commonJs._point('BI_F1006')" @click="onRedirectionInsight(scope.row)">查看用户画像</li>
                <li v-if="$commonJs._point('BI_F1040')" @click="onSaveSegment(scope.row)">保存为分群</li>
              </ul>
              <el-button slot="reference" type="text" size="medium"> {{ scope.row[tag.prop] }} </el-button>
            </el-popover>
            <span v-else-if="tag.prop != 'count'">
              {{ scope.row[tag.prop] }}
            </span>
          </template>
        </el-table-column>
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

    <!-- 保存为分群 -->
    <el-dialog
      class="dialogTheme thmemBottomMenu"
      title="保存为分群"
      :visible.sync="segmentVisible"
      width="500px"
      :close-on-click-modal="false"
      :append-to-body="true"
    >
      <div class="dialog-body">
        <el-form v-if="segmentVisible" :model="segmentForm" :rules="segmentRules" ref="titleFormref" label-width="90px" size="small">
          <el-form-item label="分群名称" prop="name">
            <el-input v-model="segmentForm.name" size="small" />
          </el-form-item>
          <el-form-item label="分群描述" prop="content">
            <el-input v-model="segmentForm.content" type="textarea" size="small" />
          </el-form-item>
        </el-form>
        <div class="popover-btns" style="text-align: right"></div>
      </div>
      <div class="dialog-footer">
        <el-button class="cancel" size="small" @click="segmentVisible = false">取 消</el-button>
        <el-button type="primary" size="small" @click="saveSegmentBtn('titleFormref')">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import BI_config from '@/utils/config'
import { downloadExcel_tagDetail } from '@/components/chartBox/downExcel.js'
import { getTagHistoryResults } from '@/api/bi'
import { postLabelMirrorDistribution } from '@/api/tagtree'
import { postCdpSegment } from '@/api/common'

export default {
  props: ['propinfo', 'propChart'],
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

      chartTime: [{ start: '', end: '', mode: 'Absolute' }],
      checkAll: true,
      showColumns: [],

      segmentVisible: false,
      editRow: '',
      segmentForm: {
        name: '',
        content: '',
      },
      segmentRules: {
        name: [{ required: true, message: '分群名称', trigger: 'red' }],
      },
    }
  },
  computed: {
    showTableData() {
      let list = []
      this.totalTableData.forEach(x => {
        if (x.tags) {
          x.tags.forEach(c => {
            const tagvalue = c.group == c.value || !c.value ? c.group : c.group + ':' + c.value
            let findItem = list.find(t => t.tagvalue == tagvalue)
            if (findItem) {
              findItem['labelID'] = x.labelID || this.propinfo.id
              findItem['cycleDay'] = x.cycleDay
              findItem['count'] = c.count
              findItem['userCoverage'] = (c.coverage * 100).toFixed(2) + '%'
              findItem['group'] = c.group
              findItem['value'] = c.value
            } else {
              let newItem = { tagvalue }
              newItem['labelID'] = x.labelID || this.propinfo.id
              newItem['cycleDay'] = x.cycleDay
              newItem['count'] = c.count
              newItem['userCoverage'] = (c.coverage * 100).toFixed(2) + '%'
              newItem['group'] = c.group
              newItem['value'] = c.value
              list.push(newItem)
            }
          })
        } else {
          let newItem = { tagvalue: x.value }
          newItem['labelID'] = this.propinfo.id
          newItem['cycleDay'] = this.chartTime[0].start
          newItem['group'] = this.propChart.clickRow.group
          newItem['value'] = x.value
          newItem['count'] = x.count
          newItem['userCoverage'] = x.coverage ? (x.coverage * 100).toFixed(2) + '%' : ''
          list.push(newItem)
        }
      })

      this.paging.availCnt = list.length
      return list
    },
  },
  async created() {
    this.checkAll = this.propChart.checkAll
    this.initChartTime()

    if (this.checkAll) {
      this.showColumns = [
        { prop: 'cycleDay', label: '日期' },
        { prop: 'count', label: '覆盖人数' },
      ]
      this.barData = await this.getHistoryResults(this.chartTime)
    } else {
      this.showColumns = [
        { prop: 'tagvalue', label: '标签值' },
        { prop: 'count', label: '覆盖人数' },
      ]
      if (this.chartTime[0].start == this.chartTime[0].end) {
        this.showColumns.push({ prop: 'userCoverage', label: '占比' })
      }
      this.barData = await this.getHistoryDistribution(this.chartTime)
    }
  },
  methods: {
    initChartTime() {
      this.chartTime[0].start = this.propChart.chartTime[0]
      this.chartTime[0].end = this.propChart.chartTime[1]
    },
    getTagCount(row, tagValue) {
      const tag = row.tags.find(t => t.value === tagValue)
      return tag ? tag.count : 0
    },
    async getHistoryResults(chartTime) {
      const param = {
        labelID: this.propinfo.id,
        start: '',
        end: '',
        actor: this.propinfo.actor,
        paging: this.propChart.paging,
      }

      if (chartTime[0].mode == 'Absolute') {
        param.start = chartTime[0].start
        param.end = chartTime[0].end
      } else {
        let showtime = this.$commJs1.getshowdata(this, chartTime[0]).split('~')
        param.start = showtime[0]
        param.end = showtime[1]
      }
      let res = await getTagHistoryResults(param)
      this.totalTableData = res.data
      this.getList()

      this.loading = false
    },
    async getHistoryDistribution() {
      const param = {
        labelID: this.propinfo.id,
        cycleDay: this.chartTime[0].start,
        paging: this.propChart.paging,
      }

      let res = await postLabelMirrorDistribution(param)
      this.totalTableData = res.data
      this.getList()

      this.loading = false
    },
    downExcel() {
      downloadExcel_tagDetail('标签更新明细', this.showTableData, this.showColumns, '标签更新明细')
    },
    getList() {
      this.showTable = this.totalTableData.slice(this.paging.index * this.paging.size, (this.paging.index + 1) * this.paging.size)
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

    async onRedirectList(row) {
      let query = {
        group: row.group,
        value: row.value,
        cycleDay: row.cycleDay,
        labelID: row.labelID,
        checkAll: this.checkAll,
      }
      let routes = this.$router.resolve({
        path: `${BI_config.analysisProxy}/tagmirror/entityList/${this.$route.params.projectID}/${this.$route.query.actorCode}`,
        hash: this.$commonJs.setUrl(query),
        query: { projectID: this.$route.query.projectID },
      })
      window.open(routes.href)
    },
    onRedirectionInsight(row) {
      let query = {
        name: '',
        reference: 'tagmirror',
        actor: this.propinfo.actor,
        rule: {
          group: row.group,
          value: row.value,
          cycleDay: row.cycleDay,
          labelID: row.labelID,
          checkAll: this.checkAll,
        },
      }
      let routes = this.$router.resolve({
        path: `${BI_config.analysisProxy}/insight/detail/${this.$route.params.projectID}`,
        hash: this.$commonJs.setUrl(query),
        query: { projectID: this.$route.query.projectID },
      })
      window.open(routes.href)
    },
    onSaveSegment(row) {
      this.segmentVisible = true
      this.segmentForm = {
        name: '',
        content: '',
      }
      this.editRow = row
    },
    saveSegmentBtn(formName) {
      this.$refs[formName].validate(valid => {
        if (valid) {
          const rule = {
            checkAll: this.checkAll,
            cycleDay: this.checkAll ? this.editRow.cycleDay : this.chartTime[0].start,
            group: this.editRow.group,
            labelID: this.propinfo.id,
            value: this.editRow.value,
          }
          let segmentParam = {
            source: 'List',
            actor: 'user',
            name: this.segmentForm && this.segmentForm.name,
            content: this.segmentForm && this.segmentForm.content,
            selection: {
              actor: 'user',
              reference: this.checkAll ? 'tag' : 'tagmirror',
              rule: JSON.stringify(rule),
            },
          }
          postCdpSegment(segmentParam).then(v => {
            this.$message({
              type: 'success',
              message: '保存成功!',
            })
          })

          this.segmentVisible = false
        } else {
          console.log('error submit!!')
          return false
        }
      })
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
.history-table {
  min-height: 100px;
  margin-bottom: 20px;
  padding: 15px;
  border-radius: 10px;
  .title {
    display: flex;
    align-items: center;
    h2 {
      font-size: 16px;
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
