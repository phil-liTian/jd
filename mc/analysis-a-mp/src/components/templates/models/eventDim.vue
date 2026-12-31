<template>
  <div v-if="loadOK">
    <label v-text="sets.eventName ? sets.eventName + '：' : ''"></label>
    <div class="role-con" v-if="conditionTemp.length > 0" :key="keynum">
      <div class="roletit">
        <el-button v-if="sets.isChange" size="small" class="common_btn">{{ conditionTemp[0].name }}</el-button>
        <el-popover v-else popper-class="eventpopover" placement="bottom-start" width="660" trigger="click" v-model="popVisible">
          <PanelIndicator
            v-if="popVisible"
            source="template"
            :conditiondata="conditionData"
            @add-eventName="addEventName"
            :rowindex="rowindex"
            :conditionTemp="conditionTemp"
          />
          <el-input
            class="eventName"
            placeholder="请选择"
            suffix-icon="el-icon-caret-bottom"
            v-model="conditionTemp[0].name"
            readonly
            slot="reference"
            size="small"
          >
          </el-input>
        </el-popover>
      </div>
      <span v-if="sets.openTarget && conditionTemp[0].measures.length > 0">的</span>
      <div class="colitem" v-for="(col, colidx) in conditionTemp[0].measures" :key="colidx">
        <measurePopper
          v-if="sets.openTarget"
          :key="col.code + col.aggregation"
          :propevent="conditionTemp[0]"
          :propmeasure="col"
          modeltype="eventdim"
          @changeMeasure="meacode => eventCascadChange(meacode, colidx)"
        />
        <span class="colitemtip">
          <b v-if="colidx + 1 < conditionTemp[0].measures.length">和</b>
          <i class="el-icon-close" v-if="sets.moreTarget" @click="delEventColum(rowindex, colidx)"></i>
        </span>
      </div>
      <el-button
        class="addcol"
        v-if="conditionTemp[0].id && conditionTemp[0].measures.length < conditionTemp[0].options.length && sets.openTarget && sets.moreTarget"
        @click="addcolum(rowindex)"
        >+</el-button
      >
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import PanelIndicator from '@/components/search/PanelIndicator'
import measurePopper from './measurePopper.vue'
import tempjs from '../temp.js'

export default {
  props: ['sets', 'tempparam'],
  components: {
    PanelIndicator,
    measurePopper,
  },
  data() {
    return {
      popVisible: false,
      conditionData: null,
      conditionTemp: [],
      rowindex: 0,
      keynum: 0,
      showRemarkFlag: null,
      setprop: {
        value: 'code',
        label: 'name',
        children: 'aggregations',
      },
      loadOK: false,
    }
  },
  computed: {
    ...mapState({
      tempBehaviorMeta: state => state.tempBehaviorMeta,
    }),
  },
  created() {},
  async mounted() {
    let metadate = this.$commJs2.initMetaData(this.sets.actor, this.tempBehaviorMeta)
    this.conditionData = JSON.parse(JSON.stringify(metadate))
    this.conditionData.forEach(x => {
      x.events.forEach(e => {
        if (e.propertyGroups) {
          e.propertyGroups.forEach(pg => {
            pg.properties.forEach(p => {
              p.aggregations.forEach(ag => {
                if (ag.target) {
                  ag.code += '_target_' + ag.target
                }
              })
            })
          })
        }
      })
    })

    let allevents = []
    this.conditionData.forEach(k => {
      allevents = allevents.concat(k.events)
    })
    let list = await tempjs.eventtemp(this, allevents, this.tempparam)

    this.conditionTemp.push(list)
    this.loadOK = true
  },
  methods: {
    //指标模糊匹配
    matchSoftly(node, keyword) {
      return this.$commonJs.matchSoftly(node.text, keyword)
    },
    // 选定事件回调
    addEventName(item) {
      this.popVisible = false
      this.sets.eventsCode = item[0].id
      this.conditionTemp = item
      setTimeout(() => {
        this.$emit('temp-change', item)
      }, 10)
    },
    eventCascadChange(item, colidx) {
      this.$set(this.conditionTemp[0].measures[colidx], 'code', item.code)
      this.$set(this.conditionTemp[0].measures[colidx], 'showname', item.showname)
      this.$set(this.conditionTemp[0].measures[colidx], 'dataType', item.dataType)
      this.$set(this.conditionTemp[0].measures[colidx], 'category', item.category)
      this.$set(this.conditionTemp[0].measures[colidx], 'aggregation', item.aggregation)
      this.$set(this.conditionTemp[0].measures[colidx], 'target', item.target)
    },
    addcolum(idx) {
      let codes = this.conditionTemp[idx].measures.map(k => {
        let c = k.code
        return c
      })
      let findmea = this.conditionTemp[idx].options.find(x => {
        return !codes.includes(x.code)
      })
      let showname = findmea.name
      if (findmea.aggregations && findmea.aggregations.length > 0) {
        const findAgg = findmea.aggregations[0]
        showname = findmea.name + '的' + findAgg.name
        findmea.target = findAgg.target
      }

      let newmeasure = {
        code: findmea.code,
        showname,
        dataType: findmea.dataType,
        category: findmea.category,
        aggregation: findmea.aggregations && findmea.aggregations[0] && findmea.aggregations[0].code,
        target: findmea.target,
        swatchdom: 0,
      }
      this.conditionTemp[idx].measures.push(newmeasure)

      //导出 事件指标名称
      this.$emit('changeporp', this.conditionTemp)
    },
    delEventColum(rowidx, colidx) {
      this.conditionTemp[rowidx].measures.splice(colidx, 1)
      //导出 事件指标名称
      this.$emit('changeporp', this.conditionTemp)
    },
    exportevent() {
      let event = {}
      let conditionTemp = this.conditionTemp[0] || this.tempparam[0]

      let measures =
        conditionTemp &&
        conditionTemp.measures.map(m => {
          let mea = {
            code: m.code,
            text: conditionTemp && conditionTemp.name,
            dataType: m.dataType,
            category: m.category,
            aggregation: m.aggregation,
          }
          if (m.target) {
            mea.target = m.target
            let aggs = mea.aggregation.split('_target_')
            mea.aggregation = aggs[0]
          }
          return mea
        })
      event = [
        {
          id: conditionTemp && conditionTemp.id,
          measures: this.sets.openTarget ? measures : [],
        },
      ]
      return event
    },
  },
}
</script>

<style lang="scss" scoped>
.wehhaoicon {
  margin-left: 5px;
  cursor: pointer;
}
.role-con {
  display: flex;
  flex-wrap: wrap;
  line-height: 32px;
  > span {
    margin: 0 10px;
  }
  .roletit {
    margin-bottom: 10px;
  }
  .colitem {
    display: flex;
    margin-bottom: 10px;
    .el-cascader {
      width: 180px;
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
    &:last-of-type {
      .colitemtip {
        margin-right: 0;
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
    margin-left: 10px;
  }
}
</style>
