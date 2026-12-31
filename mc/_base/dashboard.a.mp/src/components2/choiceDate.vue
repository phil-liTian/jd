<template>
  <div class="choiceDate">
    <!-- 日 周 月 选择-->
    <el-select v-model="triggerType" size="small" placeholder="请选择" @change="typeSelected">
      <el-option v-for="item in triggerDates" :key="item.code" :value="item.code" :label="item.value"></el-option>
    </el-select>

    <!-- 周 -->
    <el-select v-if="triggerType == 'week'" v-model="dayval" size="small" placeholder="请选择">
      <el-option v-for="item in weeksList" :key="item.code" :value="item.code" :label="item.value"></el-option>
    </el-select>
    <!-- 日 -->
    <el-select v-if="triggerType == 'month'" v-model="dayval" size="small" placeholder="请选择">
      <el-option v-for="item in daysList" :key="item.code" :value="item.code" :label="item.value"></el-option>
    </el-select>

    <!-- 时间 -->
    <el-select v-model="hourVal" size="small" placeholder="请选择">
      <el-option v-for="item in hoursList" :key="item.code" :value="item.code" :label="item.value"></el-option>
    </el-select>
  </div>
</template>

<script>
export default {
  name: 'choicedate',
  props: ['triggerRule'],
  data() {
    return {
      triggerType: 'day',
      triggerDates: [],

      dayval: '',
      weeksList: [],
      daysList: [],

      hourVal: '09:00',
      hoursList: [],
    }
  },
  created() {
    this.init()
    this.initDate()
  },
  methods: {
    init() {
      if (this.triggerRule) {
        this.triggerType = this.triggerRule.unit || 'day'
        this.dayval = this.triggerRule.dayOfMonth || this.triggerRule.dayOfWeek || 1
        this.hourVal = this.triggerRule.time || '09:00'
      }
    },
    initDate() {
      this.triggerDates = [
        {
          code: 'month',
          value: '每月',
        },
        {
          code: 'week',
          value: '每周',
        },
        {
          code: 'day',
          value: '每日',
        },
      ]
      // 周
      let nubs = ['一', '二', '三', '四', '五', '六', '日']
      this.weeksList = Array.from({ length: 7 }).map((item, i) => {
        return {
          code: i + 1,
          value: '周' + nubs[i],
        }
      })
      // 日
      this.daysList = Array.from({ length: 28 }).map((item, i) => {
        return {
          code: i + 1,
          value: i + 1 + '日',
        }
      })
      // 小时
      this.hoursList = Array.from({ length: 13 }).map((v, k) => {
        return {
          code: k + 9 > 9 ? k + 9 + ':00' : '0' + (k + 9) + ':00',
          value: k + 9 > 9 ? k + 9 + ':00' : '0' + (k + 9) + ':00',
        }
      })
    },
    typeSelected() {
      if (this.triggerType == 'month') {
        this.dayval = 1
      }
      if (this.triggerType == 'week') {
        this.dayval = 1
      }
    },
    exportParam() {
      let rule = {
        unit: this.triggerType,
        time: this.hourVal,
      }
      if (this.triggerType == 'month') {
        rule.dayOfMonth = this.dayval
      }
      if (this.triggerType == 'week') {
        rule.dayOfWeek = this.dayval
      }
      return rule
    },
  },
}
</script>

<style lang="scss" scoped>
.choiceDate {
  .el-select {
    width: 100px;
    margin-right: 10px;
  }
}
</style>
