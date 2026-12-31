<template>
  <div class="numberPicker">
    <div class="role">
      <label v-text="setting.countName ? setting.countName + '：' : ''"></label>
      <div class="role-con">
        <el-input v-if="setting.countType == '1'" v-model.number="countVal" type="number" size="small" @change="inputchange" />

        <template v-if="setting.countType == '2'">
          <el-input v-model.number="countVal" type="number" size="small" />
          <span class="spacetip">~</span>
          <el-input v-model.number="countVal2" type="number" size="small" />
        </template>
      </div>
    </div>
  </div>
</template>

<script>
import _ from 'lodash'
export default {
  props: ['tempitem'],
  data() {
    return {
      countVal: null,
      countVal2: null,
      setting: null,
    }
  },
  components: {},
  created() {
    this.setting = _.cloneDeep(this.tempitem.settings)
    if (this.tempitem.tempparam.numbers) {
      this.countVal = this.tempitem.tempparam.numbers[0]
      this.countVal2 = this.tempitem.tempparam.numbers.length == 1 ? this.tempitem.tempparam.numbers[0] : this.tempitem.tempparam.numbers[1]
    } else {
      if (this.setting.countDefaultValue) {
        this.countVal = this.setting.countDefaultValue[0]
        if (this.setting.countType == '2') {
          this.countVal2 = this.setting.countDefaultValue[1]
        }
      }
    }
    if (!this.setting.threshold) {
      this.setting.threshold = []
    } else {
      if (this.setting.threshold.length == 1) {
        this.setting.threshold[1] = this.setting.threshold[0]
      }
    }
  },
  methods: {
    inputfun(item) {
      const threshold = this.setting.threshold
      if (threshold && threshold.length == 0) {
        return
      }
      if (item === '' || item === '0') {
      } else {
        if (Number(item) > Number(threshold[1])) {
          this.countVal = threshold[1]
        } else if (Number(item) < Number(threshold[0])) {
          this.countVal = threshold[0]
        }
      }
    },
    inputchange(item) {
      const threshold = this.setting.threshold
      if (threshold && threshold.length == 0) {
        return
      }
      if (Number(item) > Number(threshold[1])) {
        this.countVal = threshold[1]
      } else if (Number(item) < Number(threshold[0])) {
        this.countVal = threshold[0]
      }
    },
    exportParam() {
      let num = {}
      const countVal = this.countVal || this.countVal === 0 ? this.countVal : null
      const countVal2 = this.countVal2 || this.countVal2 === 0 ? this.countVal2 : null
      // if (countVal === null || (this.setting.countType == '2' && countVal2 === null)) {
      //   this.$alert(`${this.setting.countName}不能为空`, '提示', {
      //     confirmButtonText: '确定',
      //     type: 'warning',
      //   })
      //   return
      // }
      if (this.setting.countType == '2') {
        num.numbers = [countVal, countVal2]
        if (countVal > countVal2) {
          this.$alert(`${this.setting.countName}数值输入有误，请重新的输入！`, '提示', {
            confirmButtonText: '确定',
            type: 'warning',
          })
          return
        }
      } else {
        num.numbers = [countVal]
      }
      return num
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.numberPicker {
  padding-bottom: 10px;
  .role-con {
    .el-input {
      width: 100px;
    }
    .spacetip {
      margin: 0 10px;
    }
  }
}
</style>
