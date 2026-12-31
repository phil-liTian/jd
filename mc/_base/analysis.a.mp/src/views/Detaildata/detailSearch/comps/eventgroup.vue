<template>
  <div :key="keynum" v-if="conditionTemp.length > 0" class="eventgroup">
    <div class="rowlist" v-for="(item, rowidx) in conditionTemp" :key="item.id">
      <div class="rowitem">
        <div class="grouptit">
          <el-popover popper-class="eventpopover" placement="bottom-start" width="660" trigger="click" v-model="item.popVisible">
            <PanelIndicator
              v-if="item.popVisible"
              :key="eventkey"
              :conditiondata="conditionData"
              @add-eventName="evt => addEventName(evt, rowidx)"
              :rowindex="rowidx"
              :conditionTemp="conditionTemp"
            />
            <el-input class="eventName" placeholder="请选择" suffix-icon="el-icon-caret-bottom" v-model="item.name" readonly slot="reference" size="small">
            </el-input>
          </el-popover>
        </div>
        <span>的</span>
        <div class="colitem" v-for="(col, colidx) in item.measures" :key="colidx">
          <measurePopper
            :key="col.code"
            :propevent="item"
            :propmeasure="col"
            :detailType="detailType"
            @changeMeasure="meacode => eventCascadChange(meacode, rowidx, colidx)"
          />
          <span class="colitemtip">
            <b v-if="colidx + 1 < item.measures.length">和</b>
            <i v-if="item.measures.length > 1" class="el-icon-close" @click="delEventColum(rowidx, colidx)"></i>
            <i
              v-if="item.measures.length == 1 && ((conditionTemp.length > 1 && colidx == 0) || (conditionTemp.length > 1 && colidx == 0))"
              class="el-icon-close"
              @click="delEventRow(rowidx, colidx)"
            ></i>
          </span>
        </div>
        <el-button class="addcol" v-if="item.measures.length < item.options.length" @click="addcolum(rowidx)">+</el-button>
      </div>
    </div>

    <el-button class="addbtn" v-if="conditionTemp.length < alleventsLen" type="text" @click="addEventRow" size="small"
      ><i class="plusicon">+</i>新增指标</el-button
    >
  </div>
</template>

<script>
import { mapState } from 'vuex'
import PanelIndicator from '@/components/search/PanelIndicator'
import measurePopper from './measurePopper'
import { detailjs } from '../detaildata'
import metadataJs from '@/script/metadataModules/index.js'

export default {
  name: 'eventgroup',
  props: ['conditionData', 'paramgroup', 'detailType', 'eventParam'],
  data() {
    return {
      eventparam: [],
      allevents: [],
      alleventsLen: null,
      groupData: [],
      groups: [],
      conditionTemp: [],
      setprop: {
        value: 'code',
        label: 'name',
        children: 'aggregations',
      },
      keynum: 0,
      eventkey: 0,
    }
  },
  components: { PanelIndicator, measurePopper },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
    }),
  },
  async created() {
    this.eventparam = this.paramgroup
    this.init()
  },
  methods: {
    init() {
      let len = 0
      //初始化 如果有target改变code 给事件指标第一条，根据选中的事件得到分析维度展示数据，
      this.conditionData.forEach(x => {
        this.allevents = this.allevents.concat(x.events)
        len += x.events.length
      })
      this.alleventsLen = len
      this.initFirstEvent(this.eventparam)
    },
    initFirstEvent(eventparam) {
      eventparam.forEach(x => {
        const event = this.allevents.find(e => e.id == x.id)
        if (event) {
          const list = this.getTempList(event, x)
          this.conditionTemp.push(list)
        }
      })
      if (this.conditionTemp && !this.conditionTemp.length) {
        const category = this.eventParam.usergroups[0].category
        let params = {
          target: this.eventParam.target,
          category,
          filter: null,
        }
        const eventstarget = detailjs.initTargetParam('', params, this.allevents)
        this.initFirstEvent(eventstarget)
      }
      this.eventkey++
    },
    async addEventRow() {
      const selectedids = this.conditionTemp.map(x => x.id)
      // 查到第一个没有选中的事件
      let firstevt = this.allevents.find(x => {
        return !selectedids.includes(x.id)
      })
      if (firstevt) {
        firstevt = await metadataJs.ensureHasDetail(firstevt, { source: 'behavior' })
        const list = this.getTempList(firstevt)
        this.conditionTemp.push(list)
      }
      this.$emit('change-group', this.conditionTemp)
    },
    getTempList(event, item) {
      let list = {}
      if (event) {
        const evt = JSON.parse(JSON.stringify(event))
        let groupProps = event.propertyGroups
          .filter(p => {
            return p.groupCode == 'event' && p.properties && p.properties.length > 0
          })[0]
          .properties.filter(x => x.usages.includes('Measure'))
        groupProps.forEach(p => {
          if (p.aggregations && p.aggregations.length == 0) {
            p.aggregations = null
          }
        })

        let measurs = []
        if (item) {
          item.measures.forEach(m => {
            if (m.target) {
              m.aggregation = m.aggregation.includes('_target_') ? m.aggregation : m.aggregation + '_target_' + m.target
            }
            const curmea = groupProps.find(p => p.code == m.code)
            let measurList = {}
            if (curmea) {
              const aggregations = curmea.aggregations
              let showname = curmea.name
              if (aggregations && aggregations.length > 0) {
                const findAgg =
                  aggregations.find(ag =>
                    m.aggregation.includes('_target_') ? ag.code + '_target_' + ag.target == m.aggregation : ag.code == m.aggregation
                  ) || aggregations[0]
                showname = curmea.name + '的' + findAgg.name
              }
              measurList = {
                code: m.code,
                showname,
                dataType: m.dataType,
                category: m.category,
                aggregation: m.aggregation || (aggregations && aggregations[0] && aggregations[0].code),
              }
            } else {
              measurList = {
                code: m.code,
                dataType: m.dataType,
                category: m.category,
                aggregation: m.aggregation,
                showname: m.showname,
              }
            }
            //根据code 查询是否有 target 如果有 增加 target 字段
            let codeObj = null
            if (m.aggregation && curmea) {
              codeObj = curmea.aggregations.find(c => {
                return c.code == m.aggregation
              })
            }
            if (codeObj && codeObj.target) {
              measurList.target = codeObj.target
            }
            measurs.push(measurList)
          })
        } else {
          const curmea = groupProps[0]

          let measurList = {}
          if (curmea) {
            const aggregations = curmea.aggregations
            let showname = curmea.name
            if (aggregations && aggregations.length > 0) {
              const findAgg = aggregations[0]
              showname = curmea.name + '的' + findAgg.name
            }
            measurList = {
              code: curmea.code,
              showname,
              dataType: curmea.dataType,
              category: curmea.category,
              aggregation: aggregations && aggregations[0] && aggregations[0].code,
            }
          }
          //根据code 查询是否有 target 如果有 增加 target 字段
          if (curmea.aggregations && curmea.aggregations[0].target) {
            measurList.target = curmea.aggregations[0].target
          }
          measurs.push(measurList)
        }

        list['id'] = event.id
        list['name'] = event.name
        list['options'] = groupProps
        list['measures'] = measurs
        list['propertyGroups'] = event.propertyGroups
        list['popVisible'] = false
      }
      return list
    },
    // 选定事件回调
    addEventName(item, rowidx) {
      const addevt = this.allevents.find(x => {
        return item[rowidx].id == x.id
      })
      const list = this.getTempList(addevt)
      this.conditionTemp[rowidx] = list
      this.$emit('change-group', item)
    },
    addcolum(rowidx) {
      let codes = this.conditionTemp[rowidx].measures.map(k => {
        return k.code
      })
      let findmea = this.conditionTemp[rowidx].options.find(x => {
        return !codes.includes(x.code)
      })
      let aggregations = findmea.aggregations
      let showname = findmea.name
      if (aggregations && aggregations.length > 0) {
        const findAgg = aggregations[0]
        showname = findmea.name + '的' + findAgg.name
      }

      let newmeasure = {
        code: findmea.code,
        showname,
        dataType: findmea.dataType,
        category: findmea.category,
        aggregation: aggregations && aggregations[0] && aggregations[0].code,
      }
      this.conditionTemp[rowidx].measures.push(newmeasure)
      this.formatMeasure(rowidx)
    },
    findcolum() {},
    eventCascadChange(item, rowidx, colidx) {
      let mea = this.conditionTemp[rowidx].measures[colidx]
      this.$set(mea, 'code', item.code)
      this.$set(mea, 'showname', item.showname)
      this.$set(mea, 'aggregation', item.aggregation)
      this.$set(mea, 'target', item.target)
      this.$set(mea, 'dataType', item.dataType)
      this.$set(mea, 'category', item.category)
      this.formatMeasure(rowidx)
    },
    delEventColum(rowidx, colidx) {
      this.conditionTemp[rowidx].measures.splice(colidx, 1)
      this.formatMeasure(rowidx)
    },
    delEventRow(rowidx, colidx) {
      if (this.conditionTemp[rowidx].measures.length > 1) {
        this.conditionTemp[rowidx].measures.splice(colidx, 1)
        this.formatMeasure(rowidx)
      } else {
        this.conditionTemp.splice(rowidx, 1)
      }
    },
    //查询是否已选择 选择则禁用
    formatMeasure(idx) {
      let temp = this.conditionTemp[idx]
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
      setTimeout(() => {
        this.keynum++
      }, 50)
    },
    //指标模糊匹配
    matchSoftly(node, keyword) {
      return this.$commonJs.matchSoftly(node.text, keyword)
    },
    hideCascader(v, rowidx, colidx) {
      // 关闭弹框时 清空关键字搜索恢复显示options
      if (!v) {
        this.$set(this.conditionTemp[rowidx].measures[colidx], 'showoptions', this.conditionTemp[rowidx].options)
        this.$set(this.conditionTemp[rowidx].measures[colidx], 'keywords', '')
        setTimeout(() => {
          this.keynum++
        }, 10)
      }
    },
    filterCascad(rowidx, colidx, keywords) {
      let options = this.conditionTemp[rowidx].options.filter(x => {
        return this.$commonJs.matchSoftly(x.name, keywords)
      })
      this.$set(this.conditionTemp[rowidx].measures[colidx], 'showoptions', options)
      this.$nextTick(() => {
        this.$refs['slot' + rowidx + '-' + colidx][0].$refs.input.focus()
      })
    },
    changeGroup() {},

    exportParam() {
      const params = this.conditionTemp.map(x => {
        const measures = x.measures.map(m => {
          return {
            code: m.code,
            category: m.category,
            dataType: m.dataType,
            text: x.name,
            aggregation: m.target ? m.aggregation.split('_target_')[0] : m.aggregation,
            target: m.target,
          }
        })
        return {
          id: x.id,
          measures,
        }
      })
      return params
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.rowlist {
  flex: 1;
  display: flex;
  margin-bottom: 5px;
  &:last-of-type {
    margin-bottom: 0;
  }
  .index {
    width: 24px;
    font-size: 14px;
  }
  .rowitem {
    flex: 1;
    display: flex;
    flex-wrap: wrap;
    line-height: 32px;
    > span {
      margin: 0 10px;
    }
    .colitem {
      display: flex;
      margin-bottom: 5px;
      .el-cascader {
        width: 180px;
      }
      .el-cascader ::v-deep .el-input .el-input__inner {
        padding: 0 4px;
        padding-right: 20px;
      }
      .colitemtip {
        width: 20px;
        height: 32px;
        text-align: center;
        margin: 0 8px;
        b {
          color: #444;
          font-weight: normal;
        }
        > i {
          display: none;
          cursor: pointer;
          // color: #f56c6c;
          @include high_color1($highcolor-cheng);
          font-size: 14px;
        }
      }

      &:hover {
        .colitemtip {
          b {
            display: none;
          }
          i {
            display: inline-block;
          }
        }
      }
    }
    > .addcol {
      width: 32px;
      height: 32px;
      font-size: 20px;
      @include high_color1($highcolor-cheng);
      background: #f2f6fc;
      border-radius: 4px;
      border-radius: 4px;
      border: none;
      padding: 0 0 2px;
    }
  }
  .fields {
    display: flex;
  }

  .division_txt {
    width: 50px;
    text-align: center;
  }
}
.addbtn {
  font-size: 14px;
}
</style>
