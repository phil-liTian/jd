<template>
  <span class="span_cotent" @click.stop>
    <el-popover placement="bottom-start" popper-class="cus-propper" width="680" trigger="manual" :visible-arrow="false" v-model="visiblePropperAdd">
      <!-- <search-comp @getFirstCustom="getFirstCustom" :behaviorMeta="behaviorMeta" :eIndex="`${index}_999`" v-if="visiblePropperAdd"></search-comp> -->
      <ul class="event-list">
        <li v-for="(evt, evtidx) in eventList" @click="checkItem(evt)">{{ evt.name }}</li>
      </ul>
      <span class="spell_content" contenteditable="true" slot="reference">
        <span class="spell_span" ref="spanRef">{{ values }}</span>
        <input
          class="spell_input"
          ref="spell_inputRef"
          v-model="values"
          v-on:keyup.delete="deleteHandle"
          @blur="spellFoucsOut"
          @click.stop="spellFoucsIn"
          @keyup.left="keyHandle(-1)"
          @keyup.right="keyHandle(1)"
        />
      </span>
    </el-popover>

    <el-popover placement="bottom-start" popper-class="cus-propper" width="680" trigger="manual" :visible-arrow="false" v-model="visiblePropper">
      <!-- <search-comp @getEvent="getEvent" :activeEvent="itemData.eventId" :behaviorMeta="behaviorMeta" :eIndex="index" v-if="visiblePropper"></search-comp> -->
      <ul class="event-list">
        <li v-for="(evt, evtidx) in eventList" @click="checkEvent(evt)">{{ evt.name }}</li>
      </ul>
      <span class="des_bg" slot="reference" v-if="itemData.eventName" @click="showEventPop()">{{ itemData.eventName }}</span>
    </el-popover>
    <span v-if="itemData.eventName && itemData.measureName">.</span>
    <el-popover placement="bottom-start" popper-class="cus-propper" width="680" trigger="manual" :visible-arrow="false" v-model="visiblePropper2">
      <!-- <search-measures-comp
        :measures="measures"
        :eIndex="index"
        :activeMeasure="activeMeasure"
        @getMeasurData="getMeasurData"
        v-if="visiblePropper2"
        ref="measuresRef"
      ></search-measures-comp> -->
      <ul class="event-list" v-if="visiblePropper2">
        <li v-for="(evt, evtidx) in measures" @click="checkMeasure(evt)">{{ evt.name }}</li>
      </ul>
      <span class="des_bg" slot="reference" v-if="itemData.measureName" @click="showMeasurePop">{{ itemData.measureName }}</span>
    </el-popover>
    <span :class="{ des_bg: itemData.sign === 1 }" v-if="!itemData.eventName && !itemData.measureName">{{ itemData.desc }}</span>
  </span>
</template>

<script>
import searchComp from './searchComp.vue'
import searchMeasuresComp from './searchMeasuresComp.vue'
import { mapState } from 'vuex'
import comV3Js from '@/components/search/com_v3'
export default {
  props: ['item', 'index', 'eventList'],
  components: {
    searchComp,
    searchMeasuresComp,
  },
  data() {
    return {
      values: '',
      _values: '',
      visiblePropperAdd: false,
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
      activeEvent: '',
    }
  },
  mounted() {
    window.addEventListener('click', () => this.closeAllPop())
  },
  computed: {
    ...mapState({
      behaviorMeta: state => state.behaviorMeta,
    }),
  },
  watch: {
    values(val) {
      setTimeout(() => {
        this._values = val
      }, 300)
      if (val) {
        const last = val[val.length - 1]
        if (['+', '-', '*', '/', '('].includes(last)) {
          this.visiblePropperAdd = true
        } else {
          this.visiblePropperAdd = false
        }
      } else {
        this.spellFoucsIn()
      }
    },
    item: {
      handler(val) {
        this.itemData = val
      },
      immediate: true,
      deep: true,
    },
  },
  methods: {
    getFirstCustom(prop) {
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
      this.$emit('incertSpell', { ...prop, index: i })
    },
    closeAllPop() {
      this.visiblePropper = false
      this.visiblePropperAdd = false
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
      this.visiblePropperAdd = true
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
      let events = null
      for (let i = 0; i < this.eventList.length; i++) {
        const o = this.eventList.find(e => e.bookmarkID == eventId)
        if (o) {
          events = o
          break
        }
      }
      if (!events) return
      const measures = events.measures || []
      this.measures = measures
      if (measureCode) {
        this.activeMeasure = measureCode
      } else {
        const measureCode = measures[0].alias
        const measureName = measures[0].name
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
    checkEvent(item) {
      const eventId = item.bookmarkID
      const eventName = item.name
      const measureCode = item.measures[0].alias
      const measureName = item.measures[0].name
      this.visiblePropper = false
      this.getMeasures(eventId, null, false)
      this.$emit('change', {
        data: { ...this.itemData, ...{ eventId: eventId, eventName: eventName } },
        index: this.index,
      })
    },
    checkMeasure(item) {
      const measureCode = item.alias
      const measureName = item.name
      this.measurData = {
        code: measureCode,
        name: measureName,
      }
      this.$emit('change', {
        data: { ...this.itemData, ...{ measureCode, measureName } },
        index: this.index,
      })
      this.visiblePropper2 = false
    },
    getMeasurData(val) {
      this.measurData = val
      const { code, name } = val
      this.$emit('change', {
        data: { ...this.itemData, ...{ measureCode: code, measureName: name } },
        index: this.index,
      })
      this.visiblePropper2 = false
    },
    setMeasureOpen({ eventId, measureCode, isOpen }) {
      this.visiblePropperAdd = false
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
      this.getMeasures(eventId, measureCode, true)
    },
    keyHandle(t) {
      if (this._values) return
      this.$emit('changeSpellIndex', this.index + t)
    },
  },
}
</script>
