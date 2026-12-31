<template>
  <div class="report">
    <div class="report-top">
      <ul>
        <li>
          <label>诊断时间:</label><span>{{ diagTime }}</span>
        </li>
        <li><label>项目名称:</label><span v-text="['1', '2'].includes(querytype) ? '全部' : diagCondition[0]"></span></li>
        <li>
          <label>组合事件:</label><span>{{ diagCondition[1] }}</span>
        </li>
        <li>
          <label>时间范围:</label><span>{{ diagCondition[2] }}</span>
        </li>
      </ul>
    </div>

    <div class="reporttabs">
      <el-tabs v-model="curcode" class="event-tabs" @tab-click="tabcheck">
        <el-tab-pane v-for="(item, index) in showReportTabs" :key="index" :label="item.name" :name="item.code"> </el-tab-pane>
        <div class="eventlist">
          <div class="event-item" v-for="(item, index) in reportData[curcode]" :key="item.dataSources">
            <h3 v-text="`基础事件${index + 1}: ${item.baseEvent.id} (${item.baseEvent.name})`"></h3>
            <div class="event-item-main dis_flex_center">
              <div class="event-info">
                <!-- 数据源  odsMP =》 数仓 dwMP =》 BI biApi-->
                <template v-for="(r, ridx) in item.comparseResult" :key="r.name">
                  <i v-if="ridx > 0" class="iconfont icon-youjiantou"></i>
                  <div class="info-item" :class="{ 'err-info': ridx > 0 && !r.equal && item.detectResult }">
                    <span>{{ r.name }}（{{ r.value }}）</span>

                    <!-- <span class="err-hover"></span> -->
                    <el-popover popper-class="result-popper" placement="bottom" :width="300" trigger="click">
                      <div class="info-popover">
                        <div class="result-item" v-for="(l, lidx) in item.detectResult" :key="lidx">
                          <span v-if="l.status == 1 || l.status == 2" class="loading">
                            <el-icon> <Loading /> </el-icon>{{ l.checkpointName }}
                          </span>
                          <span v-if="l.status == 9" class="error">
                            <el-icon> <Close /> </el-icon>{{ l.checkpointName }}
                            <b @click="toDetail(l)">查看异常数据>></b>
                          </span>
                          <span v-if="l.status == 10" class="success">
                            <el-icon> <Check /> </el-icon>{{ l.checkpointName }}
                          </span>
                        </div>
                      </div>
                      <template #reference>
                        <b v-if="ridx > 0 && !r.equal && item.detectResult && item.detectResult.length > 0">查看详情</b>
                      </template>
                    </el-popover>
                  </div>
                </template>
              </div>
            </div>
          </div>
        </div>
      </el-tabs>
    </div>
  </div>
  <!-- 查看详情 -->
  <el-dialog v-model="detailVisible" title="查看详情" custom-class="detailDialog" append-to-body="true">
    <div class="detaillist">
      <span class="tips">该页面抽样显示50条数据</span>
      <el-table :data="detailData" :max-height="detailHeight" border style="width: 100%"
        ><el-table-column type="index" width="50"> </el-table-column> <el-table-column prop="id" label="事件ID"> </el-table-column
      ></el-table>
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button type="primary" @click="detailVisible = false">关 闭</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts">
import { defineComponent, ref, toRefs, reactive } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { getDiagnosis } from '@/api/dataQuality'

export default defineComponent({
  props: ['propReport', 'BaseEvents'],
  setup(props) {
    const route = useRoute()
    const querytype = route.query.type
    let reportList: any = ref([])
    reportList.value = props.propReport
    let baseEvents = ref([])
    baseEvents.value = props.BaseEvents

    let state = reactive({
      maxHeight: 0,
      diagTime: '',
      diagCondition: '',
      detailHeight: 0,
      curcode: '',
      detailData: [] as any[],
      reportCodes: [] as any[],
      iscollapse: false,
      diagnosisObj: {} as any,
      showReportTabs: [] as any[],
    })
    state.diagTime = reportList.value[0].createTime
    state.diagCondition = reportList.value[0].diagCondition
    state.reportCodes = [
      {
        code: 'MP',
        name: '应用数据',
        current: true,
      },
      {
        code: 'DP',
        name: '私有化CRM项目数据',
        current: true,
      },
      {
        code: 'DP3',
        name: '私有化CRM3.0项目数据',
        current: true,
      },
      {
        code: 'Api',
        name: 'API导入数据',
      },
      {
        code: 'Excel',
        name: 'Excel导入数据',
      },
      {
        code: 'Group',
        name: 'CRM集团数据',
      },
      {
        code: 'Kudu',
        name: '实时更新数据',
      },
    ]

    const getMaxHeight = () => {
      let height = document.documentElement.clientHeight
      state.maxHeight = height - 200
      state.detailHeight = height - 350
    }
    getMaxHeight()

    function getBaseEvents(baseEventId: number) {
      const filterbaseEvents = baseEvents.value
        .filter((x: any) => x.id == baseEventId)
        .map((x: any) => {
          return {
            id: x.id,
            name: x.name,
          }
        })
      return filterbaseEvents[0]
    }
    function getComparse(x: any, source: string) {
      const ods = x['ods' + source]
      const dw = x['dw' + source]

      const pg = x['pg' + source]
      const bi = x['bi' + source]
      let result = []
      const diagnosis = x.diagnosisList.filter((diag: any) => diag.checkpointImportSource == source.toLowerCase())
      // ods 没有Excel
      if (source !== 'Excel') {
        // result.push({
        //   equal: ods == dw && !(diagnosis && diagnosis.length > 0),
        //   values: [
        //     { name: 'ODS', value: ods },
        //     { name: 'DW', value: dw },
        //   ],
        // })
        result.push({
          name: '数据源',
          value: ods,
        })
        result.push({
          name: '数仓',
          value: dw,
          equal: ods == dw && !(diagnosis && diagnosis.length > 0),
        })
      }
      result.push({
        name: 'BI',
        value: bi,
        equal: pg == bi && !(diagnosis && diagnosis.length > 0),
      })
      return result
    }
    function isempty(source: string) {
      let isNoData = true
      reportList.value.forEach((x: any, i: number) => {
        if (i > 0 && isNoData) return
        if (!x['ods' + source] && !x['dw' + source] && !x['pg' + source] && !x['bi' + source]) {
          isNoData = false
        }
      })
      return isNoData
    }

    let reportData: any = ref({})
    const getTableData = () => {
      state.reportCodes.forEach((s: any) => {
        // 是否无数据
        s.isNoData = isempty(s.code)
        if (!reportData.value[s.code]) {
          reportData.value[s.code] = []
        }
        let list = {}
        reportList.value.forEach((x: any) => {
          const filterdiagnosis = x.diagnosisList.filter((dg: any) => dg.checkpointImportSource === s.code.toLowerCase())
          list = {
            baseEvent: getBaseEvents(x.baseEventId),
            dataSources: s.code,
            comparseResult: getComparse(x, s.code),
            detectResult: filterdiagnosis,
          }
          reportData.value[s.code].push(list)
        })
      })
      state.showReportTabs = state.reportCodes.filter((x: any) => x.isNoData)
    }
    getTableData()
    const findFirst = state.reportCodes.find((x: any) => x.isNoData)
    state.curcode = findFirst ? findFirst.code : ''

    const objectSpanMethod = ({ row, column, rowIndex, columnIndex }: any) => {
      if (columnIndex === 0) {
        if (rowIndex % 5 === 0) {
          return {
            rowspan: 5,
            colspan: 1,
          }
        } else {
          return {
            rowspan: 0,
            colspan: 0,
          }
        }
      }
      if (columnIndex === 3) {
        if (rowIndex % 5 === 0) {
          return {
            rowspan: 5,
            colspan: 1,
          }
        } else {
          return {
            rowspan: 0,
            colspan: 0,
          }
        }
      }
    }

    const isError = (item: any) => {
      let equal = false
      const curlist = reportData.value[item.code]
      curlist.forEach((c: any) => {
        c.comparseResult.forEach((x: any) => {
          if (!x.equal) {
            equal = true
          }
        })
      })
      return equal
    }
    const collapse = (curcode: string, idx: number, idx2: number) => {
      const iscollapse = reportData.value[curcode][idx].comparseResult[idx2].iscollapse
      reportData.value[curcode][idx].comparseResult[idx2].iscollapse = !iscollapse
      // state.iscollapse = !state.iscollapse
    }

    let detailVisible = ref(false)
    // 查看详情
    const toDetail = (item: any) => {
      const checkcode = getcheckcode(item)
      const diagnosisres: any = state.diagnosisObj[checkcode] && state.diagnosisObj[checkcode].find((x: any) => x.id == item.refereneId)
      if (diagnosisres && diagnosisres.abnormalRecords) {
        state.detailData = diagnosisres.abnormalRecords
          .filter((x: any) => x)
          .map((x: any) => {
            return {
              id: x,
            }
          })
      }
      detailVisible.value = true
    }
    const getcheckcode = (item: any) => {
      const codelist: any = {
        mp: 'MP',
        dp: 'DP',
        dp3: 'DP3',
        api: 'Api',
        excel: 'Excel',
        group: 'Group',
        kudu: 'Kudu',
      }
      return codelist[item.checkpointImportSource]
    }

    const tabcheck = (item: any) => {
      state.curcode = item.props.name
    }
    // 切换数据源 获取数据源下所有异常数据的详情 并暂存
    const checkicon = async (item: any) => {
      if (!item.isNoData) return
      initDiagnosis(item)
      state.curcode = item.code
      state.reportCodes.forEach((x: any) => {
        x.current = false
        if (x.code == item.code) {
          item.current = true
        }
        reportData.value[x.code].forEach((report: any) => {
          report.comparseResult.forEach((r: any) => {
            r.iscollapse = false
          })
        })
      })
      // state.iscollapse = false
    }
    const initDiagnosis = async (item: any) => {
      if (!(item && item.code)) return
      let referenceIds: any = []
      reportData.value[item.code].forEach((rep: any) => {
        rep.detectResult.forEach((r: any) => {
          referenceIds.push(r.refereneId)
        })
      })
      let diagnosisres: any = []
      if (referenceIds.length > 0 && !state.diagnosisObj[item.code]) {
        const param = {
          referenceIds,
        }
        diagnosisres = await getDiagnosis(param)
        state.diagnosisObj[item.code] = diagnosisres
      }
    }
    initDiagnosis({ code: state.curcode })

    window.onresize = function () {
      getMaxHeight()
    }

    return {
      ...toRefs(state),
      querytype,
      reportData,
      objectSpanMethod,
      toDetail,
      detailVisible,
      checkicon,
      tabcheck,
      isError,
      collapse,
    }
  },
})
</script>

<style lang="scss" scoped>
.report {
  height: 100%;
  padding: 0 40px;
  .report-top {
    ul {
      overflow: hidden;
      li {
        line-height: 22px;
        float: left;
        width: 50%;
        label {
          font-weight: bold;
          margin-right: 5px;
        }
      }
    }
  }
  .reportsteps {
    display: flex;
    width: 65%;
    margin: 15px auto;
    position: relative;
    > .circle {
      display: block;
      width: 10px;
      height: 10px;
      border-radius: 50%;
      background: #ccc;
      position: absolute;
      top: 28px;
      &.circle-left {
        left: -90px;
      }
      &.circle-right {
        right: 0;
      }
    }
    &::before {
      display: inline-block;
      content: '';
      width: 80px;
      height: 2px;
      top: 32px;
      left: -80px;
      position: absolute;
      border-color: inherit;
      background-color: #ccc;
    }
    .step-tips {
      margin-bottom: 5px;
      text-align: center;
      margin-left: -80%;
    }
    .step-item {
      position: relative;
      flex-shrink: 1;
      width: 20%;

      .step-main {
        position: relative;
        width: 100%;
        .step-line {
          height: 2px;
          top: 11px;
          left: 0;
          right: 0;
          position: absolute;
          border-color: inherit;
          background-color: #ccc;
        }
        .step-icon {
          position: relative;
          z-index: 1;
          display: inline-flex;
          justify-content: center;
          align-items: center;
          width: 24px;
          height: 24px;
          font-size: 14px;
          box-sizing: border-box;
          transition: 0.15s ease-out;
          border-radius: 50%;
          background: #fff;
          border: 1px solid #fff;
          cursor: pointer;
          span {
            display: inline-flex;
            justify-content: center;
            align-items: center;
            flex-shrink: 0;
            width: 20px;
            height: 20px;
            border-radius: 50%;
            background: #67c23a;
            i {
              color: #fff;
              font-weight: bold;
            }
          }
          &.nodata {
            border: 2px solid #ccc !important;
            cursor: auto;
            span {
              background: #fff;
            }
          }
          &.error {
            border: 2px solid #ccc !important;
            cursor: auto;
            span {
              background: #f56c6c;
            }
          }
        }
        &.active {
          .step-icon {
            border: 1px solid #67c23a !important;
            &.nodata {
              border: 2px solid #ccc !important;
            }
            &.error {
              border: 1px solid #f56c6c !important;
            }
          }
        }
      }
    }
  }
  .eventlist22 {
    .event-item {
      margin-bottom: 15px;
      h3 {
        margin-bottom: 8px;
      }
    }
    .infolist {
      border-bottom: 1px solid #ccc;
      width: 800px;
      .info-item {
        line-height: 32px;
        .info-top {
          display: flex;
        }
        .left-icon {
          flex-shrink: 0;
          width: 30px;
          background: #67c23a;
          text-align: center;
          font-weight: bold;
          i {
            color: #fff;
          }
          &.eleft-icon-err {
            background: #f56c6c;
          }
        }
        .right-info {
          flex: 1;
          border: 1px solid #ccc;
          border-left: none;
          border-bottom: none;
          padding-left: 10px;
          span {
            margin-right: 10px;
            b {
              color: #aaa;
              font-weight: normal;
            }
          }
          i {
            display: block;
            float: right;
            width: 24px;
            text-align: center;
            line-height: 30px;
            cursor: pointer;
          }
        }
      }
    }
  }
  .reporttabs {
    .eventlist {
      .event-item {
        border: 1px solid #ededed;
        h3 {
          line-height: 32px;
          padding-left: 10px;
          font-weight: normal;
          background: #f1f4fa;
        }
        .event-item-main {
          min-height: 150px;
        }
        .event-info {
          display: flex;
          align-items: center;
          .info-item {
            line-height: 32px;
            background: #67c23a;
            margin-left: 10px;
            margin-right: 10px;
            padding: 0 10px;
            border-radius: 4px;
            color: #fff;
            &.err-info {
              background: #f56c6c;
              cursor: pointer;
              position: relative;
              > b {
                position: absolute;
                display: none;
                font-weight: normal;
                width: 100%;
                height: 100%;
                left: 0;
                top: 0;
                background: #ccc;
                text-align: center;
                border-radius: 4px;
              }
              &:hover {
                > b {
                  display: block;
                }
              }
            }
          }
        }
      }
    }
  }
}
:deep(.el-table) {
  margin-top: 10px;
  .el-table__body {
    .isequal {
      color: red;
    }
  }
}
</style>
<style lang="scss">
.detailDialog {
  .el-dialog__body {
    padding: 10px 20px;
    .detaillist {
      .tips {
        display: block;
        margin-bottom: 10px;
      }
    }
  }
}
.result-popper {
  .info-popover {
    .result-item {
      line-height: 24px;
      span {
        display: flex;
        align-items: center;
        i {
          margin-right: 5px;
        }
        &.loading {
        }
        &.success {
          i {
            color: #67c23a;
          }
        }
        &.error {
          i {
            color: red;
            margin-right: 5px;
          }
          b {
            font-weight: normal;
            margin-left: 5px;
            color: #5f99ff;
            cursor: pointer;
          }
        }
      }
    }
  }
}
</style>
