<template>
  <div class="search">
    <div class="condition">
      <div class="adasd"></div>
      <div class="label">事件指标：</div>
      <div class="eventbox">
        <div class="rowlist" v-show="conditionTemp.length > 0" v-for="(item, rowidx) in conditionTemp" :key="item.id">
          <div class="index">{{ rowidx + 1 }}.</div>
          <div v-if="item.type === 'Expression'" class="rowitem">
            <extFourope
              :ref="'fourope' + rowidx"
              :conditiondata="conditionData"
              :paramfour="item"
              @change-row="v => changeRow(rowidx, v)"
              @del-row="delFouropeRow(rowidx)"
            ></extFourope>
          </div>
          <div v-if="!item.type" class="rowitem">
            <div class="grouptit">
              <el-popover popper-class="eventpopover" placement="bottom-start" width="680" trigger="click" v-model="item.popVisible">
                <PanelIndicator
                  v-if="item.popVisible"
                  :conditiondata="conditionData"
                  @add-eventName="addEventName"
                  :rowindex="rowidx"
                  :conditionTemp="conditionTemp"
                />
                <el-input
                  class="eventName"
                  placeholder="请选择"
                  suffix-icon="el-icon-caret-bottom"
                  v-model="item.name"
                  readonly
                  slot="reference"
                  size="small"
                />
              </el-popover>
            </div>
            <span>的</span>
            <div class="colitem" v-for="(measure, colidx) in item.measures" :key="colidx">
              <measurePopper
                :key="measure.code + measure.aggregation"
                :propevent="item"
                :propmeasure="measure"
                @changeMeasure="meacode => changeMeasure(meacode, rowidx, colidx)"
              />
              <span class="colitemtip">
                <b v-if="colidx + 1 < item.measures.length">和</b>
                <i v-if="item.measures.length > 1" class="el-icon-close" @click="delEventColum(rowidx, colidx)"></i>
                <i
                  v-if="
                    (conditionTemp.length > 1 && colidx == 0 && item.measures.length == 1) ||
                      (conditionTemp.length > 1 && colidx == 0 && item.measures.length == 1)
                  "
                  class="el-icon-close"
                  @click="delEventRow(rowidx)"
                ></i>
              </span>
            </div>
            <el-button class="addcol" v-if="item.measures.length < item.options.length" @click="addcolum(rowidx)">+</el-button>
          </div>
        </div>
        <el-button class="addbtn" v-if="conditionTemp.length < alleventsLen" type="text" @click="addEventRow" size="small"
          ><i class="plusicon">+</i>新增指标</el-button
        >
        <el-button class="addbtn" type="text" @click="addCustomEventRow" size="small"><i class="plusicon">+</i>新增自定义指标</el-button>
      </div>
    </div>
    <div class="condition">
      <div class="label">分组方式：</div>
      <group-com ref="groupref" class="groupcontent" :paramgroup="getparamgroup()" :eventlist="conditionTemp" @getgroup="getgroup" :key="groupkey" />
    </div>
    <div class="condition" v-if="searchOpt.groups && searchOpt.groups.length > 0 && conditionTemp.length === 1 && searchOpt.contrastType == 'Current'">
      <div class="label">分组排序：</div>
      <div class="pagingcontent">
        <div class="event-col">
          <el-select size="small" class="operator" placeholder="请选择" v-model="paging.mode" @change="onTopmodeSelected">
            <el-option v-for="ope in topOperators" :key="ope.code" :label="ope.name" :value="ope.code"></el-option>
          </el-select>
        </div>
        <div class="event-col">
          <el-input
            v-if="paging.mode == 'TOP'"
            type="number"
            size="small"
            class="values"
            placeholder="请输入数值"
            v-model.number="paging.top"
            @input="checkTop"
          ></el-input>
          <el-input
            v-if="paging.mode != 'TOP'"
            type="number"
            size="small"
            class="values"
            placeholder="请输入数值"
            v-model.number="paging.value[0]"
            @input="value => onNumberInput(0, paging.mode)"
          ></el-input>
          <template v-if="['PERCENT_RANGE', 'TOP_RANGE'].includes(paging.mode)">
            <span class="dash">-</span>
            <el-input
              type="number"
              size="small"
              class="values"
              placeholder="请输入数值"
              v-model.number="paging.value[1]"
              @input="value => onNumberInput(1, paging.mode)"
            ></el-input>
          </template>
          <span class="percent" v-if="['PERCENT_RANGE', 'PERCENT'].includes(paging.mode)">%</span>
        </div>
        <div class="event-col">
          <el-select size="small" class="direction" v-model="paging.direction">
            <el-option value="asc" label="升序"></el-option>
            <el-option value="desc" label="降序"></el-option>
          </el-select>
        </div>
      </div>
    </div>
    <div class="condition">
      <div class="label">筛选条件：</div>
      <filter-com ref="filterref" class="filtercontent" :paramfilter="getparamfilter()" :eventlist="conditionTemp" :key="groupkey" />
    </div>
    <div class="searchbtn" v-if="system == 'bi'">
      <el-button type="primary" size="small" @click="searchClick">查询</el-button>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import PanelIndicator from '@/components/search/PanelIndicator'
import filterCom from '@/components/search/filter'
import groupCom from '@/components/search/groupCom'
import measurePopper from './measurePopper.vue'
import { extFourope } from 'bi_common'
// import { stringify } from 'querystring'
/**
 * 查询
 * groupName|eventsId|measureType|groupCode|code|aggregationsCode
 */

export default {
  props: ['searchOption'],
  data() {
    return {
      searchOpt: null,
      // 事件中文名(对应搜索条件)
      conditionData: [], //事件指标 总数据
      conditionTemp: [], //事件指标 展示数据
      paging: null,
      allevents: [],
      alleventsLen: null,
      groupkey: 0,
      measurekey: 0,
      topOperators: [
        { code: 'TOP', name: 'TOP' },
        { code: 'TOP_RANGE', name: 'TOP区间' },
        { code: 'PERCENT', name: 'TOP占比' },
        { code: 'PERCENT_RANGE', name: 'TOP占比区间' },
      ],
    }
  },
  components: {
    PanelIndicator,
    groupCom,
    filterCom,
    measurePopper,
    extFourope,
  },
  watch: {
    conditionTemp: function() {
      this.updataGroup()
    },
  },
  computed: {
    ...mapState({
      behaviorMeta: state => state.behaviorMeta,
      system: state => state.system,
    }),
  },
  async created() {
    //初始化 获取筛选
    const self = this
    self.searchOpt = _.cloneDeep(this.searchOption)
    self.paging = self.searchOpt.paging ? self.searchOpt.paging : { top: '', direction: 'desc', value: [], mode: 'TOP' }
    self.paging.value ||= []
    self.paging.mode ||= 'TOP'
    self.conditionData = [...self.behaviorMeta]
    self.init()
  },
  destroyed() {
    this.Event.$off('cardchange')
  },
  methods: {
    init() {
      //初始化 如果有target改变code 给事件指标第一条，根据选中的事件得到分析维度展示数据，
      this.conditionData.forEach(x => {
        this.allevents = this.allevents.concat(x.events)
        x.events.forEach(e => {
          e.propertyGroups.forEach(pg => {
            pg.properties.forEach(p => {
              p.aggregations.forEach(ag => {
                if (ag.target && !ag.code.includes('_target_')) {
                  ag.code += '_target_' + ag.target
                }
              })
            })
          })
        })
      })
      this.initFirstEvent()
    },
    onNumberInput(index, mode) {
      if (!this.paging.value[index]) return
      if (['TOP_RANGE'].includes(mode)) {
        this.paging.value[index] = this.paging.value[index].toString().replace(/[^\d]/g, '')
      }
    },
    onTopmodeSelected() {
      this.paging.value = []
      this.paging.top = ''
    },
    //初始默认添加第一项
    //初始默认获取url里的参数得到 searchOpt.events 来添加查询数据
    initFirstEvent() {
      let len = 0
      this.conditionData.forEach(x => {
        len += x.events.length
      })
      this.alleventsLen = len
      //根据events 得到显示的数据 conditionTemp
      this.searchOpt.events.map((e, idx) => {
        let list = {}
        if (e.type === 'Expression') {
          list = e
        } else {
          this.conditionData.forEach(cond => {
            let l = cond.events.find(m => {
              return m.id == e.id
            })
            if (l) {
              l = _.cloneDeep(l)
              let Options = l.fixedMeasures
              if (l.targetMeasures) {
                const tgt = [
                  {
                    code: 'targetmeasure',
                    name: '',
                    showname: '经营目标值',
                    aggregations: l.targetMeasures,
                  },
                ]
                Options = Options.concat(tgt)
              }
              let groupProp = l.propertyGroups
                .filter(p => {
                  return p.groupCode == 'event'
                })[0]
                .properties.filter(x => x.usages && x.usages.includes('Measure'))
              Options = Options.length > 0 ? Options.concat(groupProp) : groupProp

              let entityProp = l.propertyGroups
                .find(p => {
                  return p.groupCode == 'entity'
                })
                .properties.filter(x => x.aggregations && x.aggregations.length > 0 && x.usages && x.usages.includes('Measure'))
              Options = Options.concat(entityProp)
              Options.forEach(x => {
                if (x.aggregations && x.aggregations.length == 0) {
                  x.aggregations = null
                }
              })

              let measurs = []
              e.measures.map(s => {
                if (s.target) {
                  s.aggregation = s.aggregation + '_target_' + s.target
                }
                let curmea = Options.find(mea => {
                  if (s.code.includes('targetmeasure')) {
                    return mea.code == 'targetmeasure'
                  } else {
                    return mea.code == s.code
                  }
                })
                //如果有 target 改变code 拼接 target 并且增加 target字段
                if (curmea && curmea.aggregations && curmea.code.includes('targetmeasure')) {
                  curmea = curmea.aggregations.find(x => x.code === s.code)
                }
                let measurList = {}
                if (curmea) {
                  let showname = curmea.name
                  if (s.aggregation) {
                    const findAgg = curmea.aggregations.find(agg => agg.code === s.aggregation)
                    showname = curmea.name + '的' + findAgg.name
                  }
                  measurList = {
                    code: s.code,
                    showname,
                    dataType: s.dataType,
                    category: s.category,
                    aggregation: s.aggregation,
                  }
                } else {
                  let scode = s.code
                  let showname = s.name
                  if (s.aggregations && s.aggregations.length > 0) {
                    const findAgg = s.aggregations[0]
                    showname = s.name + '的' + findAgg.name
                  }
                  if (s.code.includes('targetmeasure')) {
                    scode = ['targetmeasure', scode]
                  }
                  measurList = {
                    code: s.code,
                    showname,
                    dataType: s.dataType,
                    category: s.category,
                    aggregation: s.aggregation,
                  }
                }
                //根据code 查询是否有 target 如果有 增加 target 字段
                let codeObj = null
                if (s.aggregation && curmea) {
                  codeObj = curmea.aggregations.find(c => {
                    return c.code == s.aggregation
                  })
                }
                if (codeObj && codeObj.target) {
                  measurList.target = codeObj.target
                }
                measurs.push(measurList)
              })

              list['id'] = l.id
              list['name'] = l.name
              list['options'] = Options
              list['measures'] = measurs
              list['propertyGroups'] = l.propertyGroups
              list['popVisible'] = false
            }
          })
        }
        this.conditionTemp.push(list)
        this.formatMeasure(idx)
      })
    },
    //事件指标
    addEventRow() {
      let allselected = this.conditionTemp.map(x => {
        return x.id
      })
      let notchoice = null
      notchoice = this.allevents.find(k => {
        return !allselected.includes(k.id)
      })
      let rowoptions = notchoice.fixedMeasures
      if (notchoice.targetMeasures) {
        const tgt = [
          {
            code: 'targetmeasure',
            name: '',
            showname: '经营目标值',
            aggregations: notchoice.targetMeasures,
          },
        ]
        rowoptions = rowoptions.concat(tgt)
      }

      let groupProp = notchoice.propertyGroups.find(p => {
        return p.groupCode == 'event'
      }).properties
      rowoptions = rowoptions.length > 0 ? rowoptions.concat(groupProp) : groupProp

      let entityProp = notchoice.propertyGroups.find(p => {
        return p.groupCode == 'entity'
      }).properties
      rowoptions = rowoptions.concat(entityProp)

      //第一项添加空
      let fixedMeasures = rowoptions[0]
      if (!fixedMeasures) return
      let aggregations = fixedMeasures.aggregations
      let showname = fixedMeasures.name
      if (aggregations && aggregations.length > 0) {
        const findAgg = aggregations[0]
        showname = fixedMeasures.name + '的' + findAgg.name
      }
      let list = {
        id: notchoice.id,
        name: notchoice.name,
        measures: [
          {
            code: fixedMeasures.code,
            showname,
            dataType: fixedMeasures.dataType,
            category: fixedMeasures.category,
            aggregation: aggregations && aggregations[0] && aggregations[0].code,
          },
        ],
        options: rowoptions,
        propertyGroups: notchoice.propertyGroups,
        popVisible: false,
      }
      this.conditionTemp.push(list)

      //导出 事件指标名称
      this.$emit('changeporp', this.conditionTemp)
      this.getQuery()
    },
    // 选定事件回调
    addEventName(item) {
      this.conditionTemp = item
      this.updataGroup()
      this.$emit('namechangeporp', this.conditionTemp)
      this.$emit('changeporp', this.conditionTemp)
      this.getQuery()
    },
    addcolum(rowidx) {
      let codes = this.conditionTemp[rowidx].measures.map(k => {
        return k.code
      })
      let findmea = this.conditionTemp[rowidx].options.find(x => {
        return !codes.includes(x.code)
      })
      if (findmea.code === 'targetmeasure') {
        const findtarget = findmea.aggregations.find(x => {
          return !codes.includes(x.code)
        })
        if (!findtarget) {
          findmea = this.conditionTemp[rowidx].options.find(x => {
            return !codes.includes(x.code) && x.code !== 'targetmeasure'
          })
        } else {
          findmea = findtarget
        }
      }
      let aggregations = findmea.aggregations
      let newmeasure = {
        code: findmea.code,
        showname: aggregations ? findmea.name + '的' + aggregations[0].name : findmea.name,
        dataType: findmea.dataType,
        category: findmea.category,
        aggregation: aggregations ? aggregations[0].code : null,
      }
      this.conditionTemp[rowidx].measures.push(newmeasure)
      this.formatMeasure(rowidx)

      //导出 事件指标名称
      this.$emit('changeporp', this.conditionTemp)
    },
    changeMeasure(meacode, rowidx, colidx) {
      let meas = this.conditionTemp[rowidx].measures
      this.$set(meas, colidx, meacode)
      this.$emit('changeporp', this.conditionTemp)
    },
    delEventRow(rowidx) {
      this.conditionTemp.splice(rowidx, 1)
      //导出 事件指标名称
      setTimeout(() => {
        this.$emit('changeporp', this.conditionTemp)
        this.getQuery()
      }, 1)
    },
    delEventColum(rowidx, colidx) {
      this.conditionTemp[rowidx].measures.splice(colidx, 1)
      this.formatMeasure(rowidx)

      //导出 事件指标名称
      this.$emit('changeporp', this.conditionTemp)
    },
    changeRow(rowidx, item) {
      this.$set(this.conditionTemp, rowidx, item)
      this.updataGroup()
      setTimeout(() => {
        this.$emit('changeporp', this.conditionTemp)
        this.getQuery()
      }, 1)
    },
    delFouropeRow(rowidx) {
      this.conditionTemp.splice(rowidx, 1)
      //导出 事件指标名称
      setTimeout(() => {
        this.$emit('changeporp', this.conditionTemp)
        this.getQuery()
      }, 1)
    },
    //查询是否已选择 选择则禁用
    formatMeasure(idx) {
      let temp = this.conditionTemp[idx]
      if (temp && temp.type === 'Expression') return
      const allSelected =
        (temp.measures &&
          temp.measures.map(x => {
            return x.code
          })) ||
        []
      const firstSelectedCode =
        allSelected.map(x => {
          return x[0]
        }) || []
      const t =
        temp.options &&
        temp.options.map(x => {
          if (firstSelectedCode.includes(x.code)) {
            if (x.aggregations) {
              const selectagg = allSelected.filter(all => {
                return all[0] == x.code
              })
              const selectcode = selectagg.map(ag => {
                return ag[1]
              })
              x.aggregations.forEach(g => {
                if (selectcode.includes(g.code)) {
                  if (g.aggregations) {
                    const selecttagg2 = selectagg.filter(ag => {
                      return ag[1] == g.code
                    })
                    const selectcode2 = selecttagg2.map(ag => {
                      return ag[2]
                    })
                    g.aggregations.forEach(gg => {
                      if (selectcode2.includes(gg.code)) {
                        gg.disabled = true
                      } else {
                        gg.disabled = false
                      }
                    })
                  } else {
                    g.disabled = true
                  }
                } else {
                  g.disabled = false
                  if (g.aggregations) {
                    g.aggregations.forEach(gg => {
                      gg.disabled = false
                    })
                  }
                }
              })
            } else {
              x.disabled = true
            }
          } else {
            x.disabled = false
            if (x.aggregations) {
              x.aggregations.forEach(g => {
                g.disabled = false
              })
            }
          }
          return x
        })
      this.$set(this.conditionTemp[idx], 'options', t)
      this.$emit('changeporp', this.conditionTemp)
    },
    // 根据事件指标变化更新分析维度弹框 根据url里的参数得到 searchOpt.groups 显示分析维度
    updataGroup() {
      this.groupkey++
    },
    getgroup(item) {
      this.searchOpt.groups = item
    },
    isNumber(x) {
      return !isNaN(parseFloat(x)) && isFinite(x)
    },
    getQuery() {
      const _this = this
      if (!this.$refs['groupref'] || !this.$refs['filterref']) return
      //分析维度
      let groups = (this.$refs['groupref'] && this.$refs['groupref'].exportgroup()) || []
      // TOP 排序
      // 只有一个指标且有分析维度 无对比时有排序
      let paging = null
      if (groups.length > 0 && this.conditionTemp.length == 1 && this.searchOpt.contrastType == 'Current') {
        if (this.paging.mode == 'TOP') {
          paging = this.paging.top ? this.paging : null
        } else if (this.paging.mode == 'PERCENT') {
          paging = this.paging.value && this.paging.value.filter(x => this.isNumber(x)).length == 1 ? this.paging : null
        } else if (['TOP_RANGE', 'PERCENT_RANGE'].includes(this.paging.mode)) {
          paging = this.paging.value && this.paging.value.filter(x => this.isNumber(x)).length == 2 ? this.paging : null
        }
      }
      //事件指标
      let events = this.conditionTemp.map((x, i) => {
        if (x.type === 'Expression') {
          return _this.$refs['fourope' + i][0].exportfourope()
        } else {
          let measures = x.measures.map(m => {
            let mea = {
              code: m.code,
              text: x.name,
              dataType: m.dataType,
              category: m.category,
              aggregation: m.aggregation,
            }
            if (m.target && mea.aggregation) {
              mea.target = m.target
              let aggs = mea.aggregation.split('_target_')
              mea.aggregation = aggs[0]
            }
            return mea
          })
          return {
            id: x.id,
            measures: measures,
          }
        }
      })
      // 筛选条件
      let filter = this.$refs['filterref'].exportfilter()
      let searchParam = {
        paging: paging,
        filter: filter,
        events: events,
        groups: groups,
      }
      this.searchOpt = searchParam
      this.searchOpt.contrastType = this.searchOption.contrastType
      this.groupkey++
      return searchParam
    },
    //查询 根据指标，维度和筛选条件 组合请求参数
    searchClick() {
      const _this = this
      let searchParam = this.getQuery()
      let isformulaOK = true
      if (searchParam.events.length == 0) {
        _this.$message.error(`事件指标不能为空！`)
        return
      }
      searchParam.events.forEach((x, i) => {
        if (x.type === 'Expression') {
          if (!x.expression.title) {
            _this.$message.error(`自定义指标显示名称不能为空！`)
            isformulaOK = false
            return
          }
          const result = _this.$refs['fourope' + i][0].checkfourope(x && x.expression && x.expression.formula)
          if (!(result || result === 0 || result === Infinity)) {
            _this.$message.error(`自定义指标格式错误！`)
            isformulaOK = false
            return
          }
        }
      })
      if (!isformulaOK) {
        return
      }
      this.$emit('changeres', searchParam)
    },
    checkTop() {
      if (this.paging.top) this.paging.top = this.paging.top.toString().replace(/[^0-9]+/g, '')
    },
    getparamgroup() {
      let param = {}
      param.groups = this.searchOpt.groups
      param.source = 'behavior'
      let eventIds = new Set()
      const operators = ['+', '-', '*', '/', '(', ')']
      this.searchOpt.events.map(x => {
        if (x.type === 'Expression') {
          let formula = x.expression.formula
          operators.forEach(x => {
            formula = formula.replace(x, '[_]' + x + '[_]')
          })
          const arrfouropecode = formula.split('[_]').filter(x => x)
          arrfouropecode.forEach(x => {
            if (x.includes('$')) {
              const codes = x.split('$')
              eventIds.add(Number(codes[0]))
            }
          })
        } else {
          if (x && x.id) {
            eventIds.add(x.id)
          }
        }
      })
      param.eventIds = [...eventIds]
      return param
    },
    getparamfilter() {
      let param = {}
      param.filter = this.searchOpt.filter
      param.source = 'behavior'
      let eventIds = new Set()
      const operators = ['+', '-', '*', '/', '(', ')']
      this.searchOpt.events.map(x => {
        if (x.type === 'Expression') {
          let formula = x.expression.formula
          let newformula = ''
          for (let i = 0; i < formula.length; i++) {
            if (operators.includes(formula[i])) {
              newformula += '[_]' + formula[i] + '[_]'
            } else {
              newformula += formula[i]
            }
          }

          const arrfouropecode = newformula.split('[_]').filter(x => x)
          arrfouropecode.forEach(x => {
            if (x.includes('$')) {
              const codes = x.split('$')
              eventIds.add(Number(codes[0]))
            }
          })
        } else {
          if (x && x.id) {
            eventIds.add(x.id)
          }
        }
      })
      param.eventIds = [...eventIds]
      return param
    },
    addCustomEventRow() {
      const list = {
        type: 'Expression',
      }
      this.conditionTemp.push(list)
    },
  },
  mounted() {
    const self = this
    self.Event &&
      self.Event.$on('behaviorSearch', function() {
        if (self.$refs['groupref'] && self.$refs['filterref']) {
          self.searchClick()
        }
      })
  },
  destroyed() {
    this.Event.$off('behaviorSearch')
  },
}
</script>

<style lang="scss">
.condition .eventName {
  width: 180px;
  input {
    cursor: pointer;
  }
}
.cascaderul {
  .cascaderSearch {
    position: absolute;
    top: 5px;
    left: 0;
    width: 100%;
    background: #fff;
    text-align: center;
    input {
      line-height: 28px;
      border: 1px solid #e9ecef;
      width: 100%;
    }
  }
}
</style>
<style lang="scss" scoped>
@import '@/assets/style/pages/eventMeasure.scss';
</style>
