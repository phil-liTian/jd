<template>
  <div class="search">
    <div class="condition">
      <div class="label">基础信息：</div>
      <ul v-if="basicinfors">
        <li>
          <label> <i class="red-icon">*</i>选择模板： </label>
          <div class="label-r">
            <el-select size="small" v-model="curTempVal" placeholder="请选择" :disabled="system == 'me'" @change="changeTemp">
              <el-option v-for="option in tempList" :key="option.id" :label="option.name" :value="option.id"></el-option>
            </el-select>
            <div class="tips">{{ curTemp.content }}</div>
          </div>
        </li>
        <li>
          <label> <i class="red-icon">*</i>中文标题： </label>
          <el-input size="small" v-model="basicinfors.nameCN" @input="onNameChanged" />
        </li>
        <li>
          <label>英文标题：</label>
          <el-input size="small" v-model="basicinfors.nameEN" @input="onNameChanged" />
        </li>
      </ul>
    </div>
    <div class="condition tempRule" v-if="ruleList" :key="rulekey">
      <div class="label">模板规则：</div>
      <div class="temps">
        <component
          :is="temp.type + 'Temp'"
          :ref="'tempref' + i"
          v-for="(temp, i) in ruleList"
          :tempitem="temp"
          :alltemp="ruleList"
          :tempCode="curTemp.code"
          @temp-change="item => tempchange(item, i)"
          :key="i"
          class="temp"
        ></component>
      </div>
    </div>
    <div class="searchbtn" v-if="system == 'bi'">
      <el-button type="primary" size="small" @click="searchClick">查询</el-button>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import metadataJs from '@/script/metadataModules/index.js'

import {
  EventTemp,
  GroupTemp,
  FilterTemp,
  TimePickerTemp,
  NumberPickerTemp,
  WindowTemp,
  FunnelTemp,
  ScatterTemp,
  PathTemp,
  AssociationTemp,
} from '@/components/templates'
import templateJS from './templatejs.js'

//渲染组件的数据包含模板设置和search参数
export default {
  props: ['tempopts', 'basicinfors', 'propParam'],
  data() {
    return {
      tempList: null,
      curTemp: null,
      curTempVal: '',
      ruleList: null,
      rulekey: 0,
      searchParam: null,
      copybehaviorMeta: '',
      allEvents: [],
      isSearch: false,
    }
  },
  components: {
    EventTemp,
    GroupTemp,
    FilterTemp,
    TimePickerTemp,
    NumberPickerTemp,
    WindowTemp,
    FunnelTemp,
    ScatterTemp,
    PathTemp,
    AssociationTemp,
  },
  computed: {
    ...mapState({
      originTempBehaviorMeta: state => state.originTempBehaviorMeta,
      tempBehaviorMeta: state => state.tempBehaviorMeta,
      operator: state => state.operator,
      system: state => state.system,
    }),
    isShowMeasureNumber() {
      return this.propParam && this.propParam.isShowMeasureNumber
    },
  },
  created() {
    this.queryCode = this.$route.query.code
    this.copybehaviorMeta = this.filterProps([...this.originTempBehaviorMeta])
    this.$store.commit('setTempBehaviorMeta', this.copybehaviorMeta)
    this.searchParam = JSON.parse(JSON.stringify(this.propParam))
    this.tempList = this.tempopts.tempList
    this.curTemp = this.tempopts.curTemp
    this.curTempVal = this.curTemp.id
    this.definition = this.curTemp.definition

    this.tempBehaviorMeta.forEach(x => {
      this.allEvents = this.allEvents.concat(x.events)
    })
  },
  methods: {
    setIsSearch() {
      this.isSearch = true
    },
    // 判断是否有请求参数，没有则根据模板数据渲染，有则重组设置数组渲染
    async init() {
      let ids = []
      let components = await Promise.all(
        this.curTemp.definition.components.map(async (x, i) => {
          if (x.type == 'Group' || x.type == 'Filter') {
            let eventCode = x.settings.eventCode.map(f => {
              if (f.id) {
                return f.id
              } else {
                return f
              }
            })
            if (Array.isArray(eventCode[0])) {
              eventCode = eventCode[0]
            }
            x.settings.eventCode = eventCode
          }

          if (this.searchParam) {
            x.tempparam = this.searchParam.components.find(comp => {
              return comp.code == x.code
            })
            if (x.type == 'Funnel') {
              x.settings.event.eventsCode = x.tempparam.events.map(fe => {
                return fe.id
              })
            }
          } else {
            if (x.type == 'Funnel') {
              let allevents = []
              this.tempBehaviorMeta.forEach(k => {
                allevents = allevents.concat(k.events)
              })
              let funnelcodes = [allevents[0].id, allevents[1].id]
              x.settings.event.eventsCode = funnelcodes
            }
            x.tempparam = await templateJS.setToParam(x, this.tempBehaviorMeta, this.operator)
          }
          // 收集所有事件的ID并去重
          if (x.tempparam && x.tempparam.events && Array.isArray(x.tempparam.events)) {
            x.tempparam.events.forEach(event => {
              if (event.id && !ids.includes(event.id)) {
                ids.push(event.id)
              }
            })
          }

          return x
        })
      )

      // 确保所有事件都有详细信息
      const promises = ids.map(async c => {
        let findEvent = this.allEvents.find(ev => {
          return ev.id == c
        })
        if (findEvent) {
          await metadataJs.ensureHasDetail(findEvent, { source: 'scatter' })
          await metadataJs.ensureHasDetail(findEvent, { source: 'template' })
        }
      })

      // 等待所有事件详情加载完成
      await Promise.all(promises)
      this.ruleList = components
      if (this.isSearch) {
        setTimeout(() => {
          this.searchRequest('')
        }, 100)
      }
    },
    changeTemp(item) {
      this.$emit('changetempid', item)
    },
    onNameChanged() {
      this.$emit('onNameChanged', this.basicinfors)
    },
    tempchange(item, idx) {
      const _this = this
      this.searchParam = this.getparams()

      if (!this.searchParam) return

      //事件名称改变 修改分组过滤的引用事件id 指定事件不用修改
      if (this.searchParam) {
        let comp = this.searchParam.components[idx]
        comp = { ...item, code: comp.code, type: comp.type }
        this.searchParam.components[idx] = comp
        this.ruleList = this.curTemp.definition.components.map((x, i) => {
          if (['Funnel', 'Scatter', 'Path'].includes(x.type)) {
            let fids = item.events.map(x => {
              return x.id
            })
            if (x.settings.event) {
              x.settings.event.eventsCode = fids
            } else {
              x.settings.event = {}
              x.settings.event.eventsCode = fids
            }
          }
          if (x.type == 'Group' || x.type == 'Filter') {
            //事件组件
            if (x.settings.choiceEvent == 'event') {
              x.tempparam = _this.searchParam.components[i]
            } else {
              x.tempparam = _this.searchParam.components[i]
            }
          } else {
            x.tempparam = _this.searchParam.components[i]
          }
          return x
        })
      }
      this.rulekey++
      this.Event.$emit('realtimeEvent', this.searchParam)
    },
    //组件修改，
    tempupdata() {},
    searchClick() {
      this.searchRequest('init')
    },
    getparams() {
      let _this = this
      let params = {
        code: this.curTemp.code,
        usage: this.curTemp.usage,
        components: [],
        isShowMeasureNumber: this.isShowMeasureNumber,
      }
      //点击查询 调用每个组件内容的方法导出参数 拼接查询参数
      // 组件不能为空
      let isnull = true
      this.curTemp.definition.components.forEach((x, i) => {
        let exportParam = _this.$refs['tempref' + i][0].exportParam()
        let getparam = {
          ...exportParam,
          code: x.code,
          type: x.type,
        }
        if (!exportParam) {
          isnull = false
        }
        params.components.push(getparam)
      })
      if (!isnull) {
        return null
      }
      return params
    },
    searchRequest(init) {
      let exportSearch = {
        params: this.getparams(),
        init: init,
      }
      if (!exportSearch.params) return
      // top组件校验
      const findRule = this.ruleList.find(x => x.type === 'NumberPicker')
      const findNumberPicker = exportSearch.params.components.find(x => x.type === 'NumberPicker')
      const numbers = findNumberPicker && findNumberPicker.numbers
      if (numbers && (numbers[0] === null || (numbers.length == 2 && numbers[1] === null))) {
        this.$alert(`${findRule && findRule.settings.countName}不能为空`, '提示', {
          confirmButtonText: '确定',
          type: 'warning',
        })
        return
      }

      const event = exportSearch.params.components.find(x => x.type == 'Event')
      const filter = exportSearch.params.components.find(x => x.type == 'Filter')

      //关联分析分组不能为空
      if (exportSearch.params.usage == 'Association') {
        if (event.groups.length == 0) {
          this.$alert(`请选择关联属性分组！`, '提示', {
            confirmButtonText: '我知道了',
            type: 'warning',
          })
          return
        }
      }
      // 如果没有事件 且有筛选条件 筛选条件不能为空
      if (['tag_number', 'tag_number_daily'].includes(exportSearch.params.code) && !event && filter) {
        if (!filter.filter) {
          this.$alert(`筛选条件不能为空！`, '提示', {
            confirmButtonText: '我知道了',
            type: 'warning',
          })
          return
        }
      }
      this.$emit('changeres', exportSearch)
    },
    filterProps(behaviorMeta) {
      const filterProps = this.tempopts.curTemp.definition.filterProps
      if (filterProps && filterProps.length > 0) {
        let copymeta = behaviorMeta
        copymeta = copymeta.map(x => {
          x.events = x.events.map(e => {
            filterProps.forEach(fp => {
              if (fp.id == e.id) {
                if (e.fixedMeasures) {
                  e.fixedMeasures = e.fixedMeasures.filter(f => !fp.props.includes(f.code))
                }
                if (e.propertyGroups) {
                  e.propertyGroups = e.propertyGroups.map(p => {
                    p.properties = p.properties.filter(f => !fp.props.includes(f.code))
                    return p
                  })
                }
              }
            })
            return e
          })
          return x
        })
        return copymeta
      } else {
        return behaviorMeta
      }
    },
  },
  mounted() {
    this.init()
  },
}
</script>

<style lang="scss" scoped>
.search {
  border-radius: 10px;
  padding: 20px 15px !important;
  .condition {
    display: flex;
    margin-top: 15px;
    line-height: 32px;
    > .label {
      flex-shrink: 0;
      width: 110px;
      height: 32px;
      line-height: 32px;
      font-weight: bold;
      text-align: right;
      margin-right: 25px;
      font-size: 14px;
    }
    ul {
      flex: 1;
      li {
        margin-bottom: 10px;
        display: flex;
        > label {
          width: 100px;
          line-height: 32px;
          font-size: 14px;
          position: relative;
          word-break: keep-all;
          i {
            font-weight: normal;
            position: absolute;
            top: 0;
            left: -10px;
            line-height: 38px;
            color: red;
            font-size: 20px;
            list-style: none;
            font-style: normal;
          }
        }
        .label-r {
          > .el-select {
            width: 300px;
          }
          .tips {
            font-size: 14px;
            margin-top: 8px;
            line-height: 20px;
            margin-bottom: 8px;
            color: #7b829e;
          }
        }
        > .el-input {
          width: 300px;
        }
      }
    }
  }
  .tempRule {
    padding: 5px 0 20px;
    .temps {
      flex: 1;
      .temp {
        border-bottom: 1px solid #e8ecf6;
        margin-bottom: 10px;
        padding-bottom: 10px;
        &:last-of-type {
          border-bottom: none;
          padding-bottom: 0;
          margin-bottom: 0;
        }
      }
    }
  }
  .searchbtn {
    margin-top: 15px;
    margin-bottom: 10px;
    .el-button {
      width: 64px;
      margin-left: 135px;
      border-radius: 20px;
    }
  }
}
</style>

<style lang="scss">
.tempRule {
  .temps {
    .temp {
      .role {
        display: flex;
        line-height: 32px;
        > label {
          line-height: 32px;
          font-size: 14px;
          width: 100px;
        }
        .role-con {
          flex: 1;
          .filter {
            margin-left: 24px;
          }
        }
      }
    }
  }
}
</style>
