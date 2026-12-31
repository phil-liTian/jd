<template>
  <div class="chartpart clearfix">
    <div class="chart-l">
      <div class="chart-top">
        <h3>{{ settings.name }}</h3>
        <span>注：预览数据仅显示50条</span>
      </div>
      <div class="chart-box">
        <el-table :data="showTableDate" :max-height="rowheight - 130" size="small" border class="tableitem">
          <el-table-column v-for="(column, index) in columns" :key="index" :prop="column.alias" :label="column.title">
            <template v-slot="props">
              <span>{{ td_val(props.row[column.alias], props) }}</span>
            </template>
          </el-table-column>
        </el-table>
        <el-pagination
          v-if="showTableDate && showTableDate.length > 0"
          @size-change="onSizeChanged"
          @current-change="onPageChanged"
          :total="paging.total"
          :page-size="paging.size"
          :page-sizes="paging.sizes"
          :current-page="paging.index"
          layout="total, sizes, prev, pager, next"
        ></el-pagination>
      </div>
    </div>
    <div class="chart-r">
      <div class="chartset">
        <div class="appearstyle" v-if="backupID">
          <h4>任务名称</h4>
          <el-input v-model="taskName" size="small" disabled placeholder="请输入任务名称"></el-input>
        </div>
        <div class="appearstyle">
          <h4>报表名称</h4>
          <el-input v-model="settings.name" size="small" placeholder="请输入报表名称"></el-input>
        </div>
        <div class="appearstyle" v-if="backupID">
          <h4>报表主键</h4>
          <el-select v-model="mainKey" multiple size="small" placeholder="请选择">
            <el-option v-for="item in keyList" :key="item.fullAlias" :label="item.tableField + '(' + item.title + ')'" :value="item.fullAlias" />
          </el-select>
        </div>
        <div class="appearstyle">
          <h4>备注说明</h4>
          <el-input
            :rows="5"
            size="small"
            type="textarea"
            class="textarea"
            maxlength="300"
            placeholder="300字以内，非必填"
            v-model="settings.content"
          ></el-input>
        </div>
        <div class="appearstyle" v-if="!backupID">
          <h4>实体信息</h4>
          <template v-for="(item, index) in columns">
            <el-input v-if="item.target == 'Entity'" :key="index" v-model="item.title" size="small"></el-input>
          </template>
          <h4 v-if="chartoption.searchParam.target == 'EventProperty'">事件信息</h4>
          <template v-for="(item, index) in columns">
            <el-input v-if="item.target == 'Event'" :key="index" v-model="item.title" size="small"></el-input>
          </template>
          <h4 v-if="chartoption.searchParam.target == 'EventMeasuresGroupByEntity'">事件指标</h4>
          <template v-for="(item, index) in columns">
            <div :key="index" v-if="item.target == 'EventMeasures'" class="prop dis_flex">
              <el-input v-model="item.title" size="small"></el-input>
              <ul class="prop-r dis_flex">
                <el-tooltip class="item" effect="dark" content="千分位" placement="top-start">
                  <li @click="propclick(index, 'thousands')" :class="{ active: item.format.thousands }">
                    <span>,</span>
                  </li>
                </el-tooltip>
                <el-tooltip class="item" effect="dark" content="增加小数位数" placement="top-start">
                  <li @click="decpointlick(index, 'add')">
                    <a href="javascript:;"
                      ><span><i class="iconfont  iconjiantouarrow506"></i>.0 .00</span></a
                    >
                  </li>
                </el-tooltip>
                <el-tooltip class="item" effect="dark" content="减少小数位数" placement="top-start">
                  <li @click="decpointlick(index, 'sub')">
                    <a href="javascript:;"
                      ><span>.00 <i class="iconfont iconjiantouarrow484"></i>.0</span></a
                    >
                  </li>
                </el-tooltip>
                <el-tooltip class="item" effect="dark" content="百分比" placement="top-start">
                  <li @click="propclick(index, 'percent')" :class="{ active: item.format.percent }">
                    <span>%</span>
                  </li>
                </el-tooltip>
              </ul>
            </div>
          </template>
        </div>
        <div class="appearstyle" v-if="backupID">
          <h4>实体信息</h4>
          <el-table :data="columns" size="mini" border style="width: 100%">
            <el-table-column prop="tableField" label="字段名称">
              <template slot-scope="scope">
                <el-input v-model="scope.row.tableField" size="small" @input="fetchKeyList(scope.row)"></el-input>
              </template>
            </el-table-column>
            <el-table-column prop="title" label="中文描述">
              <template slot-scope="scope">
                <el-input v-model="scope.row.title" size="small" @input="fetchKeyList(scope.row)"></el-input>
              </template>
            </el-table-column>
          </el-table>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import _ from 'lodash'
import { getDatabackupTask } from '@/api/details'

// 报表主键 页面显示用 fullAlias 保存时候用 tableField

export default {
  props: ['chartoption', 'rowheight'],
  data() {
    return {
      columns: [],
      originTableData: [],
      showTableDate: [],
      settings: {
        name: '',
        content: '',
        propSet: [],
      },
      paging: {
        size: 10,
        index: 1,
        total: 0,
        sizes: [10, 20, 30, 50],
      },

      // 数据备份
      backupID: '',
      taskInfo: '',
      taskName: '',
      keyList: [],
      mainKey: [],
    }
  },
  created() {
    this.backupID = this.$route.query.backupID || ''
    if (this.backupID) {
      this.getTaskDetail()
    }
    this.initTableData()
  },
  methods: {
    getTaskDetail() {
      getDatabackupTask(this.backupID).then(v => {
        this.taskInfo = v.data
        this.taskName = this.taskInfo.name
      })
    },
    initTableData() {
      // 如果传入 chartSetting 取 chartSetting的名称 否则 取数据里的
      const chartSetting = this.chartoption.chartSetting
      const columns = this.getcolumns()
      this.originTableData = this.chartoption.searchRes.rows
      this.paging.total = this.originTableData.length
      this.getShowTableData()
      if (chartSetting && chartSetting.propSet) {
        this.columns = columns.map(x => {
          const findProp = chartSetting.propSet.props.find(p => p.fullAlias == x.fullAlias)
          if (findProp) {
            x.title = findProp.title
            x.tableField = findProp.tableField
          }
          return x
        })
      } else {
        this.columns = columns
      }
      this.settings.name = (this.chartoption.chartResponse && this.chartoption.chartResponse.nameCN) || (chartSetting && chartSetting.name) || ''
      this.settings.content = (this.chartoption.chartResponse && this.chartoption.chartResponse.content) || (chartSetting && chartSetting.content) || ''
      this.settings.propSet = { props: this.columns }

      // 明细备份
      if (this.backupID) {
        this.keyList = this.getKeyList()
        if (chartSetting && chartSetting.propSet && chartSetting.propSet.primaryKeys) {
          this.mainKey = chartSetting.propSet.primaryKeys.map(x => {
            const findlist = this.keyList.find(m => m.tableField == x)
            return findlist && findlist.fullAlias
          })
        } else {
          this.mainKey = [this.keyList[0].fullAlias]
        }
      }
    },
    getKeyList() {
      return this.columns.map(x => {
        return {
          tableField: x.tableField,
          fullAlias: x.fullAlias,
          title: x.title,
        }
      })
    },
    fetchKeyList(row) {
      // 同步修改
      const findcur = this.keyList.find(x => this.mainKey.includes(x.fullAlias))
      if (findcur.fullAlias == row.fullAlias) {
        this.keyList = this.getKeyList()
      }
    },
    getcolumns() {
      const searchParam = this.chartoption.searchParam
      const propSet = this.chartoption.chartSetting?.propSet?.props ?? []
      const target = searchParam.target
      let userinfoscodes = []
      let eventinfoscodes = []
      let eventtargetscodes = []
      userinfoscodes = searchParam.groups.filter(x => x.category == 'user').map(x => x.code)
      // if (target == 'EntityProperty') {}
      if (target == 'EventProperty') {
        eventinfoscodes = searchParam.groups.filter(x => x.category == 'event').map(x => x.code)
      }
      if (target == 'EventMeasuresGroupByEntity') {
        searchParam.events.forEach(x => {
          const codes = x.measures.map(x => x.code)
          eventtargetscodes = eventtargetscodes.concat(codes)
        })
      }
      let columns = this.chartoption.searchRes.columns.map(x => {
        const findprop = propSet.find(p => p.fullAlias == x.fullAlias)
        let list = {
          alias: x.alias,
          fullAlias: x.fullAlias,
          title: findprop ? findprop.title : x.title,
        }
        if (userinfoscodes.includes(x.code)) {
          list.target = 'Entity'
        }
        if (eventinfoscodes.includes(x.code)) {
          list.target = 'Event'
        }
        if (eventtargetscodes.includes(x.code)) {
          list.target = 'EventMeasures'
          if (findprop && findprop.format) {
            list.format = findprop.format
          } else {
            list.format = {
              thousands: true,
              percent: x.displayType === 'PERCENTAGE', // 百分比
              digit: x.displayType === 'PERCENTAGE' ? 2 : null,
            }
          }
        }

        if (this.backupID) {
          list.tableField = x.fullAlias
        }
        return list
      })
      return columns
    },
    onSizeChanged(size) {
      this.paging.index = 1
      this.paging.size = size
      this.getShowTableData()
    },
    onPageChanged(index) {
      this.paging.index = index
      this.getShowTableData()
    },
    getShowTableData() {
      const copyDate = _.cloneDeep(this.originTableData)
      this.showTableDate = copyDate.slice((this.paging.index - 1) * this.paging.size, this.paging.index * this.paging.size)
    },
    propclick(idx, type) {
      this.$set(this.columns[idx].format, type, !this.columns[idx].format[type])
      this.setChange()
    },
    decpointlick(idx, type) {
      // format.digit 位数null 时根据值的最大小数位数来加减 位数有值时根据当前位数加减
      let format = this.columns[idx].format
      if (!format.digit && format.digit !== 0) {
        const max_pointlen = this.getres_pointlen(this.columns[idx].alias)
        format.digit = max_pointlen
      }
      if (type === 'add') {
        format.digit++
      } else {
        format.digit = format.digit > 0 ? format.digit - 1 : 0
      }
      this.setChange()
    },
    getres_pointlen(alias) {
      const res = this.chartoption?.searchRes?.rows ?? []
      let maxlen = 0
      res.forEach(item => {
        const value = item[alias]
        if (value && String(value).includes('.')) {
          const point = String(value).split('.')[1]
          maxlen = maxlen > point.length ? maxlen : point.length
        }
      })
      return maxlen > 2 ? 2 : maxlen
    },
    setChange() {
      const setting = this.exportParam()
      this.$emit('changeset', setting)
    },

    td_val(v, item) {
      const code = item.column.property
      const findprop = this.columns.find(x => x.alias == code)
      if (findprop && findprop.format) {
        const formatobj = findprop.format
        v = this.$commonJs.formatDisplay2(v, '', formatobj)
        return v
      } else {
        return v
      }
    },

    exportParam() {
      const setting = this.settings
      let copycolumns = _.cloneDeep(this.columns)
      const columns = copycolumns.map(x => {
        delete x.target
        return x
      })
      setting.propSet = { props: columns }
      if (this.backupID) {
        setting.propSet.primaryKeys = this.keyList.filter(x => this.mainKey.includes(x.fullAlias)).map(x => x.tableField)
      }
      return setting
    },
  },
  mounted() {
    this.$emit('onLoaded')
  },
}
</script>

<style lang="scss" scoped>
.chartpart {
  min-width: 1090px;
  margin: 0 0 20px;
  margin-bottom: 0;
  padding-bottom: 20px;
  height: fit-content !important;
  .chart-l {
    float: left;
    width: calc(100% - 325px);
    height: 100%;
    background: #fff;
    padding: 20px;
    border-right: 1px solid #e8ecf6;
    .chart-top {
      position: relative;
      min-height: 28px;
      margin-bottom: 10px;
      display: flex;
      h3 {
        flex: 1;
        font-size: 18px;
        color: #244159;
        min-height: 24px;
      }
      span {
        color: #244159;
        position: absolute;
        right: 0;
        bottom: 0;
      }
    }
    .chart-box {
      height: 90%;
      position: relative;
      .tableitem {
        max-height: 100%;
        ::v-deep  .el-table__body {
            .el-table__cell {
              padding: 7px 6px !important;
          }
        }
      }
      .el-pagination {
        margin-top: 10px;
      }
    }
  }
  .chart-r {
    float: right;
    background: #fff;
    padding: 15px;
    width: 325px;
    height: 100%;
    overflow: auto;
    &::-webkit-scrollbar {
      width: 0 !important;
      height: 0 !important;
    }
    .chartset {
      .appearstyle {
        margin-bottom: 10px;
        h4 {
          font-size: 14px;
          line-height: 30px;
          margin-bottom: 10px;
          border-bottom: 1px solid #e8ecf6;
        }
        > .el-input {
          margin-bottom: 10px;
        }
        > .el-select {
          width: 100%;
          margin-bottom: 10px;
        }

        .prop {
          margin-bottom: 10px;
          .el-input {
            ::v-deep .el-input__inner {
              border-right: 0;
              border-radius: 4px 0 0 4px;
            }
          }
          ul {
            li {
              flex-shrink: 0;
              width: 26px;
              height: 32px;
              box-sizing: border-box;
              border: 1px solid #e8ecf6;
              border-left: 0;
              cursor: pointer;
              color: #909399;
              display: flex;
              align-items: center;
              justify-content: center;
              &:first-of-type {
                border-left: 1px solid #e8ecf6;
                span {
                  font-weight: bold;
                  font-size: 18px;
                  height: 20px;
                }
              }
              &.active {
                @include high_border1($highcolor-cheng);
                @include high_color1($highcolor-cheng);
              }
              a {
                flex-shrink: 0;
                display: block;
                width: calc(100% + 1px);
                height: 32px;
                color: #909399;
                border-top: 1px solid #e8ecf6;
                border-bottom: 1px solid #e8ecf6;
                display: flex;
                align-items: center;
                justify-content: center;
                &:active {
                  @include high_border1($highcolor-cheng);
                  @include high_color1($highcolor-cheng);
                }
                i {
                  font-size: 10px;
                }
              }
              span {
                display: block;
                width: 100%;
                text-align: center;
                font-size: 12px;
                line-height: 10px;
                word-wrap: break-word;
                transform: scale(0.95);
              }
            }
          }
        }
      }
      .el-table {
        ::v-deep .el-table__header {
          th.el-table__cell {
            background: #f5f7fa;
          }
        }
      }
    }
  }
}
</style>
