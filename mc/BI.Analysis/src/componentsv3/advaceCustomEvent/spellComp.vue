<template>
  <div class="row_content">
    <div class="row_text">
      <div class="rt_body" @click.stop="focusIn" v-if="reloadItem">
        <span class="des_val" v-for="(item, index) in customs" :key="index">
          <spell-item
            :item="item"
            :index="index"
            :eventList="eventList"
            @change="changeHandle"
            @spellClick="spellClick"
            @checkIsAdd="checkIsAdd"
            @deleteDesc="deleteDesc"
            @spellFoucsOut="spellFoucsOut"
            @incertSpell="getFirstCustom"
            @changeSpellIndex="changeSpellIndex"
            :ref="`spellItemRef${index}`"
          ></spell-item>
        </span>
        <span class="place_holder" v-show="!hasFocus && !customs.length">支持四则运算（加、减、乘、除、常数、括号），如：券核销.总次数 / 券发放.总次数</span>
        <el-popover placement="bottom-start" popper-class="cus-propper" width="680" trigger="manual" :visible-arrow="false" v-model="visiblePropper">
          <!-- <search-comp @getFirstCustom="getFirstCustom" :eventList="eventList" :eIndex="999" v-if="visiblePropper"></search-comp> -->
          <ul class="event-list">
            <li v-for="(evt, evtidx) in eventList" @click="checkItem(evt)">{{ evt.name }}</li>
          </ul>
          <input
            class="inner_input"
            ref="inputRef"
            v-model="values"
            v-on:keyup.delete="deleteDesc"
            @keyup.left="keyHandle(-1)"
            slot="reference"
            @blur="validateValues()"
          />
        </el-popover>
      </div>
    </div>
  </div>
</template>

<script>
import spellItem from './spellItem.vue'
import searchComp from './searchComp.vue'
import { mapState } from 'vuex'
export default {
  name: 'spellComp',
  props: ['customsData', 'eventList'],
  components: {
    spellItem,
    searchComp,
  },
  data() {
    return {
      customs: [],
      values: '',
      _values: '',
      hasFocus: false,
      currentIpt: -1,
      visiblePropper: false,
      reloadItem: true,
    }
  },
  computed: {
    ...mapState({}),
  },
  watch: {
    values(val) {
      setTimeout(() => {
        this._values = val
      }, 300)
      if (val) {
        const last = val[val.length - 1]
        if (['+', '-', '*', '/', '('].includes(last)) {
          this.visiblePropper = true
        } else {
          this.visiblePropper = false
        }
      } else {
        if (!this.customs.length) {
          this.visiblePropper = true
        } else {
          const sign = this.customs[this.customs.length - 1].sign
          if (sign !== 1 && sign !== 3) {
            this.visiblePropper = true
          } else {
            this.visiblePropper = false
          }
        }
      }
    },
    customsData: {
      handler(val) {
        this.customs = val
      },
      deep: true,
      immediate: true,
    },
  },
  methods: {
    getCustoms() {
      return this.customs
    },
    spellClick() {
      this.closeAllPop()
      this.closePops()
    },
    checkIsAdd(index) {
      if (index === 0) {
        this.$refs[`spellItemRef${index}`][0].showPropperAdd()
      } else {
        const sign = this.customs[index - 1].sign
        if (sign !== 1 && sign !== 3) {
          this.$refs[`spellItemRef${index}`][0].showPropperAdd()
        }
      }
    },
    closeAllPop() {
      this.foucsOut()
    },
    closePops() {
      this.customs.forEach((f, index) => {
        this.$refs[`spellItemRef${index}`][0].closeAllPop()
      })
    },
    getFirstCustom({ eventId, eventName, measureCode, measureName, index }) {
      const i = index > -1 ? index : this.customs.length
      this.customs.splice(i, 0, {
        label: `${eventId}$${measureCode}`,
        sign: 1,
        desc: `${eventName} ${measureName}`,
        eventId,
        eventName,
        measureCode,
        measureName,
      })
      this.visiblePropper = false
      this.$nextTick(() => {
        this.$refs['spellItemRef' + i][0].setMeasureOpen({
          eventId,
          measureCode,
          isOpen: false,
        })
        if (i + 1 === this.customs.length) {
          this.focusIn()
        } else {
          this.spellFocus(i + 1)
        }
      })
    },
    checkItem(item) {
      const eventId = item.bookmarkID
      const eventName = item.name
      const measureCode = item.measures[0].alias
      const measureName = item.measures[0].name
      const i = this.customs.length
      this.customs.splice(i, 0, {
        label: `${eventId}$${measureCode}`,
        sign: 1,
        desc: `${eventName} ${measureName}`,
        eventId,
        eventName,
        measureCode,
        measureName,
      })
      this.visiblePropper = false
      this.$nextTick(() => {
        this.$refs['spellItemRef' + i][0].setMeasureOpen({
          eventId,
          measureCode,
          isOpen: false,
        })
        if (i + 1 === this.customs.length) {
          this.focusIn()
        } else {
          this.spellFocus(i + 1)
        }
      })
    },
    changeHandle(val) {
      this.reloadItem = false
      const {
        data: { eventId, eventName, measureCode, measureName },
        index,
      } = val
      this.customs[index] = {
        label: `${eventId}$${measureCode}`,
        sign: 1,
        desc: `${eventName} ${measureName}`,
        eventId,
        eventName,
        measureCode,
        measureName,
      }
      this.reloadItem = true
    },
    focusIn() {
      this.$refs['inputRef'].focus()
      this.hasFocus = true
      this.currentIpt = -1
      this.closePops()
      if (!this.customs.length) {
        this.visiblePropper = true
      } else {
        const sign = this.customs[this.customs.length - 1].sign
        if (sign !== 1 && sign !== 3) {
          this.visiblePropper = true
        } else {
          this.visiblePropper = false
        }
      }
    },
    foucsOut() {
      this.hasFocus = false
      this.visiblePropper = false
    },
    spellFoucsOut(spellData) {
      this.validateValues(spellData)
    },
    validateValues(spellData) {
      let _values = ''
      if (spellData) {
        _values = spellData.values
      } else {
        _values = this.values
      }
      if (_values) {
        _values = _values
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
        this.values = ''
        if (!arr.length) return
        const _arr = arr.map(m => {
          let sign = 1
          if (m === '(') sign = 2
          if (m === ')') sign = 3
          if (['+', '-', '*', '/'].includes(m)) sign = 0
          return {
            desc: m,
            sign,
            label: m,
          }
        })
        if (spellData?.index > -1) {
          this.customs.splice(spellData.index, 0, ..._arr)
        } else {
          this.customs = this.customs.concat(_arr)
        }
      }
    },
    numberCheck(item, index) {
      let flag = true
      const l = index >= 0 ? index : this.customs.length
      if (l === 0) {
        if (item.sign === 0 || item.sign === 3) flag = false
      } else {
        const bsign = this.customs[l - 1].sign
        if (bsign === 1 && (item.sign === 2 || item.sign === 1)) flag = false
        if (bsign === 2 && (item.sign === 0 || item.sign === 3)) flag = false
        if (bsign === 0 && (item.sign === 0 || item.sign === 3)) flag = false
        if (bsign === 3 && item.sign === 2) flag = false
        const b2 = this.customs.filter(f => f.sign === 2).length
        const b3 = this.customs.filter(f => f.sign === 3).length
        if (item.sign === 3 && b2 <= b3) flag = false
      }
      return flag
    },
    deleteDesc(index) {
      if (this._values) return
      if (index === 0) return
      if (index > 0) {
        this.customs.splice(index - 1, 1)
        this.$nextTick(() => this.spellFocus(index - 1))
      } else {
        this.customs.pop()
      }
      this.focusIn()
    },
    spellFocus(index) {
      this.$refs[`spellItemRef${index}`][0].setFocus()
      this.currentIpt = index
    },
    keyHandle(type) {
      if (this._values) return
      if (!this.customs.length) return
      this.$refs['inputRef'].blur()
      this.$refs[`spellItemRef${this.customs.length - 1}`][0].setFocus()
    },
    changeSpellIndex(i) {
      if (i > this.customs.length - 1) {
        this.focusIn()
        return
      }
      if (i < 0) i = 0
      this.$refs[`spellItemRef${i}`][0].setFocus()
    },
  },
}
</script>
<style lang="scss">
.cus-propper {
  .event-list {
    padding: 15px;
    li {
      line-height: 24px;
      cursor: pointer;
      &:hover {
        @include high_color1($highcolor-cheng);
      }
    }
  }
}
</style>
<style lang="scss">
.spell_content {
  position: relative;
  display: inline-block;
  min-width: 5px;
  margin-right: 2px;
}
.spell_input {
  border: none;
  padding: 0;
  width: 100%;
  position: absolute;
  z-index: 1;
  top: 0;
  left: 0;
  height: 100%;
}
.spell_span {
  display: inline-block;
}
</style>
