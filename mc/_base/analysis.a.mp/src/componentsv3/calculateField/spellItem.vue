<template>
  <span class="span_cotent" @click.stop>
    <!-- <el-popover placement="bottom-start" popper-class="cus-propper" width="680" trigger="manual" :visible-arrow="false" v-model="visiblePropper">
      <search-comp @getEvent="getEvent" :activeEvent="itemData.eventId" :behaviorMeta="behaviorMeta" :eIndex="index" v-if="visiblePropper"></search-comp>
      <span class="des_bg" slot="reference" v-if="itemData.eventName" @click="showEventPop()">{{ itemData.eventName }}</span>
    </el-popover> -->
    <!-- <span v-if="itemData.eventName && itemData.measureName">.</span> -->
    <el-popover placement="bottom-start" popper-class="cus-propper" width="680" trigger="manual" :visible-arrow="false" v-model="visiblePropper2">
      <search-measures-comp
        :measures="eventMeasures"
        :eIndex="index"
        :activeMeasure="activeMeasure"
        @getMeasurData="getMeasurData"
        v-if="visiblePropper2"
        ref="measuresRef"
      ></search-measures-comp>
      <span class="des_bg" slot="reference" v-if="itemData.measureName" @click="showMeasurePop">{{ itemData.measureName }}</span>
    </el-popover>
    <span :class="{ des_bg: itemData.sign === 1 }" v-if="!itemData.eventName && !itemData.measureName">{{ itemData.desc }}</span>
  </span>
</template>

<script>
import searchComp from './searchComp.vue'
import searchMeasuresComp from './searchMeasuresComp.vue'
import { mapState } from 'vuex'
export default {
  props: ['analysistype', 'item', 'index', 'eventMeasures', 'activeEvent'],
  components: {
    searchComp,
    searchMeasuresComp,
  },
  data() {
    return {
      values: '',
      _values: '',
      visiblePropper: false,
      visiblePropper2: false,
      measures: [],
      eventData: {},
      measurData: {},
      itemData: {
        label: '',
        sign: 1,
        desc: '',
        eventId: '',
        eventName: '',
        measureCode: '',
        measureName: '',
      },
      activeMeasure: '',
      isFirst: false,
    }
  },
  mounted() {
    window.addEventListener('click', () => this.closeAllPop())
  },
  computed: {
    ...mapState({
      behaviorMeta: state => state.behaviorMeta,
      attributeMeta: state => state.attributeMeta,
    }),
  },
  watch: {
    // values(val) {
    //   setTimeout(() => {
    //     this._values = val
    //   }, 300)
    //   if (val) {
    //     const last = val[val.length - 1]
    //     if (['+', '-', '*', '/', '('].includes(last)) {
    //       this.visiblePropperAdd = true
    //     } else {
    //       this.visiblePropperAdd = false
    //     }
    //   } else {
    //     this.spellFoucsIn()
    //   }
    // },
    item: {
      handler(val) {
        this.itemData = val
      },
      immediate: true,
      deep: true,
    },
  },
  methods: {
    closeAllPop() {
      this.visiblePropper = false
      this.visiblePropper2 = false
      this.$refs['measuresRef']?.clearLastIndex()
    },
    spellFoucsOut() {
      this.$emit('spellFoucsOut', { index: this.index, values: this.values })
      this.values = ''
    },
    spellFoucsIn() {
      this.$emit('spellClick')
      this.$emit('checkIsAdd', this.index)
    },
    showPropperAdd() {
      this.isFirst = true
      this.visiblePropper2 = true
    },
    deleteHandle() {
      if (this._values) return
      this.$emit('deleteDesc', this.index)
    },
    setFocus() {
      this.$refs['spell_inputRef'].focus()
      this.spellFoucsIn()
    },
    clearHandle() {
      this.values = ''
    },
    getMeasures(eventId, measureCode, isOpen) {
      this.measures = this.eventMeasures
      if (measureCode) {
        this.activeMeasure = measureCode
      } else {
        const { code: measureCode, name: measureName } = this.measures[0].list[0]
        this.activeMeasure = measureCode
        Object.assign(this.itemData, { measureCode, measureName })
      }
      this.visiblePropper2 = isOpen
    },
    getEvent(val) {
      this.eventData = val
      const { id, name } = val
      this.visiblePropper = false
      this.getMeasures(id, null, false)
      this.$emit('change', {
        data: { ...this.itemData, ...{ eventId: id, eventName: name } },
        index: this.index,
      })
    },
    getMeasurData(val) {
      if (this.isFirst) {
        let i = this.index
        if (this._values) {
          let _values = this._values
            .replace(/（/g, '(')
            .replace(/）/g, ')')
            .replace(/[^0-9+\-\*\/.()]/g, '')
            .toString()
          const p = ['+', '-', '*', '/', '(', ')']
          let arr = []
          for (let i = 0; i < _values.length; i++) {
            const pi = p.find(f => f === _values[i])
            if (pi) {
              arr.push(pi)
            } else if (!arr.length) {
              arr.push(_values[i])
            } else {
              if (p.find(f => f === arr[arr.length - 1])) arr.push(_values[i])
              else arr[arr.length - 1] += _values[i]
            }
          }
          i += arr.length
        }

        const item = { eventId: this.activeEvent.id, eventName: this.activeEvent.groupName, measureCode: val.code, measureName: val.name }
        this.$emit('incertSpell', { ...item, index: i })
        this.isFirst = false
        return
      }
      this.measurData = val
      const { code, name } = val
      this.$emit('change', {
        data: { ...this.itemData, ...{ eventId: this.activeEvent.id, eventName: this.activeEvent.groupName, measureCode: code, measureName: name } },
        index: this.index,
      })
      this.visiblePropper2 = false
    },
    setMeasureOpen({ eventId, measureCode, isOpen }) {
      this.getMeasures(eventId, measureCode, isOpen)
    },
    showEventPop() {
      this.$emit('spellClick')
      this.visiblePropper = true
      this.visiblePropper2 = false
    },
    showMeasurePop() {
      this.$emit('spellClick')
      this.visiblePropper = false
      const { eventId, measureCode } = this.itemData
      this.visiblePropper2 = true
      this.getMeasures(eventId, measureCode, true)
    },
    keyHandle(t) {
      if (this._values) return
      this.$emit('changeSpellIndex', this.index + t)
    },
  },
}
</script>
