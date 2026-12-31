<template>
  <div class="funnel" :key="funnelKey">
    <div class="rowlist" v-for="(item, index) in stepTemp" :key="index">
      <div class="index" v-text="getStepTip(index)"></div>
      <div class="role-con">
        <div>
          <el-popover popper-class="eventpopover" placement="bottom-start" width="660" trigger="click" v-model="item.events[0].popVisible" :key="index">
            <PanelIndicator
              v-if="item.events[0].popVisible"
              :conditionTemp="item.events"
              :conditiondata="copybehaviorMeta"
              @add-eventName="addEventName"
              :rowindex="index"
              modeType="unlimit"
              :key="index"
            />
            <el-input
              class="eventName"
              placeholder="请选择"
              suffix-icon="el-icon-caret-bottom"
              v-model="item.events[0].name"
              readonly
              slot="reference"
              size="small"
            >
            </el-input>
          </el-popover>
          <funnelProps :ref="'funnerprop' + index" :paramevent="item" />
          <i v-if="stepTemp.length > 2" @click="delStep(index)" class="el-icon-close"></i>
        </div>

        <filterCom :ref="'filter' + index" :importfilter="item.importfilter" :paramfilter="item.filter" :settings="setting" class="funnelFilter" />
      </div>
    </div>
    <el-button v-if="stepTemp.length < setting.step && stepTemp.length <= 5" class="addbtn" type="text" size="small" @click="addStep">
      <i class="plusicon">+</i>添加步骤
    </el-button>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import filterCom from './models/filterCom2'
import groupCom from './models/groupCom2'
import funnelProps from './models/funnelProps'
import PanelIndicator from './models/PanelIndicatorTemplate'
export default {
  components: { PanelIndicator, filterCom, groupCom, funnelProps },
  props: ['tempitem'],
  data() {
    return {
      setting: null,
      tempparam: [],
      funnelKey: 0,
      stepTemp: [],
      allEvents: [],
      copybehaviorMeta: [],
    }
  },
  computed: {
    ...mapState({
      tempBehaviorMeta: state => state.tempBehaviorMeta,
    }),
  },
  created() {
    this.copybehaviorMeta = [...this.tempBehaviorMeta]
    this.setting = this.tempitem.settings
    this.tempparam = this.tempitem.tempparam

    this.init()
  },
  methods: {
    init() {
      // 初始化 根据组件的参数 组装显示的数据
      // 分为模板和 卡片2种情况 如果是模板组装参数
      if (this.setting) {
        this.copybehaviorMeta.forEach(x => {
          this.allEvents = this.allEvents.concat(x.events)
        })
        //循环读取步骤 拿到每个步骤的数据添加到 stepTemp
        if (!this.tempparam.events || this.tempparam.events.length == 0) {
          let list1 = {
            events: [this.allEvents[0]],
            importfilter: {
              type: 'behavior',
              eventID: [this.allEvents[0].id],
            },
            filter: {
              id: this.allEvents[0].id,
              filter: null,
            },
          }
          let list2 = {
            events: [this.allEvents[1]],
            importfilter: {
              type: 'behavior',
              eventID: [this.allEvents[1].id],
            },
            filter: {
              id: this.allEvents[1].id,
              filter: null,
            },
          }
          this.stepTemp.push(_.cloneDeep(list1))
          this.stepTemp.push(_.cloneDeep(list2))
        } else {
          this.tempparam.events.forEach(x => {
            let curEvent = this.allEvents.filter(ev => {
              return ev.id == x.id
            })
            let list = {
              events: curEvent,
              importfilter: {
                type: 'behavior',
                eventID: [x.id],
              },
              groups: x.groups || [],
              filter: {
                id: x.id,
                filter: x.filter,
              },
            }
            this.stepTemp.push(_.cloneDeep(list))
          })
        }
      }
    },
    getStepTip(i) {
      let step = ''
      switch (i) {
        case 0:
          step = '一'
          break
        case 1:
          step = '二'
          break
        case 2:
          step = '三'
          break
        case 3:
          step = '四'
          break
        case 4:
          step = '五'
          break
        default:
          break
      }

      return '步骤' + step + '：'
    },
    changeset() {},
    addStep() {
      let newEvent = this.allEvents[1]
      let newlist = {
        events: [newEvent],
        importfilter: {
          type: 'behavior',
          eventID: [newEvent.id],
        },
        filter: {
          id: newEvent.id,
          filter: null,
        },
      }
      this.stepTemp.push(_.cloneDeep(newlist))
    },
    delStep(idx) {
      this.stepTemp.splice(idx, 1)
    },
    // 选定事件回调 事件修改对应的分组和过滤也要同步
    addEventName(item) {
      let curEvent = this.allEvents.find(ev => ev.id == item.event.id)
      let event = {
        ...item.event,
      }
      let filter = {
        filter: null,
        id: item.event.id,
      }
      let importfilter = {
        eventID: [item.event.id],
        type: 'behavior',
      }
      this.stepTemp[item.index].events[0] = JSON.parse(JSON.stringify({ ...curEvent, popVisible: false }))
      this.stepTemp[item.index].filter = filter
      this.stepTemp[item.index].importfilter = JSON.parse(JSON.stringify(importfilter))

      let allProps = []
      curEvent.propertyGroups.forEach(x => {
        const properties = x.properties.filter(p => p.dataType === 'String')
        allProps = allProps.concat(properties)
      })
      const findusermid = allProps.find(x => x.code === 'user_mid') || allProps[0]
      const groups = [
        {
          ...findusermid,
          showname: findusermid.name,
        },
      ]
      this.stepTemp[item.index].groups = groups
      this.funnelKey++
      setTimeout(() => {
        this.$emit('temp-change', this.exportParam())
      }, 200)
    },
    exportParam() {
      let _this = this
      let param = {
        events: [],
      }
      let ispropok = true
      this.stepTemp.forEach((x, i) => {
        let funnerprop = _this.$refs['funnerprop' + i][0].exportprop()
        if (!funnerprop) {
          this.$message.error('事件属性不能为空！')
          ispropok = false
        }
        x.groups = funnerprop
        let exportfilter = _this.$refs['filter' + i][0].exportfilter()
        x.filter = exportfilter
        let param_filter = {
          id: x.events[0].id,
          groups: x.groups,
          filter: x.filter,
        }
        param.events.push(param_filter)
      })
      return ispropok ? param : null
    },
  },
  mounted() {},
  destroyed() {
    this.allEvents = []
    this.copybehaviorMeta = []
  },
}
</script>

<style lang="scss" scoped>
.funnel {
  padding-bottom: 10px;
  .rowlist {
    display: flex;
    margin-bottom: 10px;
    .index {
      width: 100px;
      // padding-top: 5px;
    }
    .role-con {
      .eventName {
        width: 200px;
      }
      .el-icon-close {
        display: inline-block;
        line-height: 32px;
        font-size: 14px;
        margin-left: 10px;
        cursor: pointer;
        @include high_color1($highcolor-cheng);
      }
      .funnelFilter {
        margin-top: 5px;
        margin-left: 24px;
      }
    }
  }
  .addbtn {
    font-size: 14px;
    margin-left: 100px;
  }
}
</style>
