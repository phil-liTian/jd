<template>
  <div class="meaoprates">
    <div class="ope-item" v-for="(opeitem, opeidx) in meaOprateList" :class="{ active: active == opeidx }" @click="active = opeidx" :key="opeidx">
      <el-popover
        v-model="opeitem.opevisible"
        popper-class="mea-drag-ope-item"
        placement="right-start"
        :width="['groupset', 'groupformat'].includes(opeitem.code) ? 650 : opeitem.code == 'rename' ? 300 : 200"
        trigger="click"
        :close-delay="0"
        @show="showpop(opeitem)"
      >
        <!-- 分组设置 -->
        <div class="mea-ope-item" v-if="opeitem.code == 'groupset'">
          <groupset
            :item="field"
            :eventIds="field.id ? [field.id] : []"
            :timepreset="grouppreset"
            :metaEnums="metaEnums"
            @saveset="saveitem => saveset(saveitem, opeitem)"
            @cancelset="cancelset(opeitem)"
          />
        </div>
        <!-- 分组格式 -->
        <div class="mea-ope-item" v-if="opeitem.code == 'groupformat'">
          <groupformat :groupprop="field.operateObj" @namesetchange="namesetchange" @hidepopover="opeitem.opevisible = false" />
        </div>
        <!-- 分组过滤 -->
        <div class="mea-ope-item" v-if="opeitem.code == 'groupfilter'">
          <div class="datafilter-item">
            <label>隐藏未知</label>
            <el-switch v-model="operateObj.hideUnknown" @change="setChange"> </el-switch>
          </div>
        </div>
        <!-- 重命名 -->
        <div class="mea-ope-item" v-if="opeitem.code == 'rename'">
          <div class="rename-item">
            <label>重命名</label>
            <el-input v-model="operateObj.renameValue" size="small" @input="inputChange" />
          </div>
          <div class="rename-item">
            <label>原名</label>
            <span>{{ operateObj.originalValue }}</span>
          </div>
        </div>
        <div class="dis_flex" slot="reference">
          <span>{{ opeitem.name }}</span>
          <i class="el-icon-arrow-right"></i>
        </div>
      </el-popover>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import groupset from './groupset/setPopper.vue'
import groupformat from './groupformat.vue'
import datajs from '@/jsondatas/staticdata.js'

export default {
  props: ['fieldsList', 'field'],
  components: { groupset, groupformat },
  data() {
    return {
      copymeasure: '',
      operateObj: '',
      meaOprateList: [],

      unitDicts: datajs.unitDicts,
      filterDicts: datajs.filterDicts,
      active: -1,
    }
  },
  computed: {
    ...mapState({
      grouppreset: state => state.grouppreset,
      metaEnums: state => state.metaEnums,
    }),
  },
  async created() {
    this.copymeasure = _.cloneDeep(this.field)
    this.meaOprateList = this.initope(this.copymeasure)
    this.operateObj = this.copymeasure.operateObj
  },
  destroyed() {},
  methods: {
    initope(mea) {
      const allfield = this.fieldsList
        .filter(x => x.code == mea.code)
        .map(x => {
          return {
            code: x.code,
            aggregation: x.operateObj.aggregation,
            target: x.operateObj.target,
          }
        })
      let showOprates = mea.showOprates.map(x => {
        if (x.code == 'aggmethod') {
          x.aggregations = x.aggregations.map(agg => {
            allfield.forEach(s => {
              if ((s.aggregation == agg.code && !agg.target) || (agg.target && s.aggregation == agg.code && s.target == agg.target)) {
                agg.selected = true
              }
            })
            return agg
          })
        }
        return x
      })

      if (!['String', 'Tag'].includes(this.field.dataType)) {
        showOprates = showOprates.filter(x => x.code != 'groupformat')
      }

      return showOprates
    },
    showpop(item, ww) {
      this.meaOprateList.forEach(x => {
        x.opevisible = x.code == item.code
      })
    },
    // 分组设置
    cancelset(item) {
      item.opevisible = false
    },
    saveset(saveitem, opeitem) {
      opeitem.opevisible = false
      this.field.meavisible = false
    },
    // 分组格式设置
    namesetchange(item) {
      this.operateObj.groupformat = item
      this.setChange()
    },
    // 聚合方式
    changeagg(opeitem, item) {
      if (item.selected) return
      const newOperateObj = {
        ...this.field.operateObj,
        aggregation: item.code,
        aggname: item.name,
        target: item.target,
      }
      this.$emit('changemea', newOperateObj)
    },
    inputChange() {
      this.setChange()
    },
    // 设置修改 图表展示同步更新
    setChange() {
      this.$emit('changeitem', this.copymeasure)
    },

    delmea() {
      this.$emit('delmea')
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped></style>
