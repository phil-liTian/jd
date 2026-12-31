<template>
  <div class="condition">
    <div class="label">更新规则：</div>
    <div class="plan">
      <div class="rowlist">
        <div class="label">更新机制</div>
        <div>
          <el-radio-group v-model="plan.writeMode">
            <el-radio label="override">覆盖</el-radio>
            <el-radio label="append">追加</el-radio>
          </el-radio-group>
        </div>
      </div>
      <div class="rowlist">
        <div class="label">执行时间</div>
        <div>
          <el-select size="small" class="triggerMode" v-model="plan.triggerMode">
            <el-option value="immediate" label="立刻"></el-option>
            <el-option value="regular" label="定时"></el-option>
          </el-select>

          <template v-if="plan.triggerMode == 'regular'">
            <el-select size="small" class="unit" v-model="plan.triggerOn.unit" @change="unitChanged">
              <el-option v-for="unit in units" :key="unit.code" :label="unit.name" :value="unit.code"></el-option>
            </el-select>
            <template v-if="['week'].includes(plan.triggerOn.unit)">
              <el-select size="small" class="dayOfWeek" v-model="plan.triggerOn.dayOfWeek">
                <el-option v-for="dayOfWeek in dayOfWeeks" :key="dayOfWeek.code" :label="dayOfWeek.name" :value="dayOfWeek.code"></el-option>
              </el-select>
            </template>
            <template v-if="['year'].includes(plan.triggerOn.unit)">
              <el-select size="small" class="monthOfYear" v-model="plan.triggerOn.monthOfYear">
                <el-option v-for="monthOfYear in monthOfYears" :key="monthOfYear.code" :label="monthOfYear.name" :value="monthOfYear.code"></el-option>
              </el-select>
            </template>
            <template v-if="['year', 'month'].includes(plan.triggerOn.unit)">
              <el-select size="small" class="dayOfMonth" v-model="plan.triggerOn.dayOfMonth">
                <el-option v-for="dayOfMonth in dayOfMonths" :key="dayOfMonth.code" :label="dayOfMonth.name" :value="dayOfMonth.code"></el-option>
              </el-select>
            </template>
          </template>
        </div>
      </div>
      <div class="rowlist" v-if="plan.triggerMode == 'regular'">
        <div class="label">执行计划</div>
        <div class="trigger-term">
          <el-radio-group v-model="termMarker">
            <el-radio label="short-term">
              <span>短期计划</span>
              <el-date-picker
                size="small"
                type="daterange"
                align="right"
                format="yyyy-MM-dd"
                :editable="false"
                :clearable="false"
                value-format="yyyy-MM-dd"
                end-placeholder="结束日期"
                start-placeholder="开始日期"
                v-show="termMarker == 'short-term'"
                v-model="triggerTerm"
              ></el-date-picker>
            </el-radio>
            <el-radio label="long-term">
              <span>长期计划</span>
              <b>从</b>
              <el-date-picker
                type="date"
                size="small"
                align="center"
                format="yyyy-MM-dd"
                :editable="false"
                :clearable="false"
                placeholder="开始日期"
                value-format="yyyy-MM-dd"
                v-show="termMarker == 'long-term'"
                v-model="plan.triggerTerm.start"
              ></el-date-picker>
              <b>开始</b>
            </el-radio>
          </el-radio-group>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  props: ['parameter'],
  data() {
    return {
      plan: {
        writeMode: 'override',
        triggerOn: {
          unit: 'day',
          dayOfWeek: 0,
          dayOfMonth: 1,
          monthOfYear: 1,
        },
        triggerMode: 'immediate',
        triggerTerm: {
          start: this.moment()
            .add(1, 'days')
            .format('YYYY-MM-DD'),
          end: null,
        },
      },
      termMarker: 'long-term',
      triggerTerm: [
        this.moment()
          .add(1, 'days')
          .format('YYYY-MM-DD'),
        this.moment()
          .add(8, 'days')
          .format('YYYY-MM-DD'),
      ],
      units: [
        { code: 'day', name: '每日' },
        { code: 'week', name: '每周' },
        { code: 'month', name: '每月' },
        { code: 'year', name: '每年' },
      ],
      dateModes: [
        {
          value: 'Absolute',
          label: '固定时间',
        },
        {
          value: 'Festival',
          label: '节假日',
        },
      ],
      dayOfWeeks: [
        { code: 0, name: '日' },
        { code: 1, name: '一' },
        { code: 2, name: '二' },
        { code: 3, name: '三' },
        { code: 4, name: '四' },
        { code: 5, name: '五' },
        { code: 6, name: '六' },
      ],
      dayOfMonths: [],
      monthOfYears: [],
    }
  },
  methods: {
    getPlan() {
      let plan = {
        writeMode: this.plan.writeMode,
        triggerMode: this.plan.triggerMode,
      }
      if (plan.triggerMode == 'regular') {
        plan.triggerOn = {
          unit: this.plan.triggerOn.unit,
        }

        if (this.termMarker == 'long-term') {
          plan.triggerTerm = { start: this.plan.triggerTerm.start }
        }
        if (this.termMarker == 'short-term') {
          plan.triggerTerm = { start: this.triggerTerm[0], end: this.triggerTerm[1] }
        }
      }
      if (plan.triggerMode == 'regular' && this.plan.triggerOn.unit == 'week') {
        plan.triggerOn.dayOfWeek = this.plan.triggerOn.dayOfWeek
      }
      if (plan.triggerMode == 'regular' && this.plan.triggerOn.unit == 'month') {
        plan.triggerOn.dayOfMonth = this.plan.triggerOn.dayOfMonth
      }
      if (plan.triggerMode == 'regular' && this.plan.triggerOn.unit == 'year') {
        plan.triggerOn.dayOfMonth = this.plan.triggerOn.dayOfMonth
        plan.triggerOn.monthOfYear = this.plan.triggerOn.monthOfYear
      }
      return plan
    },
    unitChanged() {
      if (this.plan.triggerOn.unit == 'week') {
        this.$set(this.plan.triggerOn, 'dayOfWeek', this.dayOfWeeks[0].code)
      }
      if (['year', 'month'].includes(this.plan.triggerOn.unit)) {
        this.$set(this.plan.triggerOn, 'dayOfMonth', this.dayOfMonths[0].code)
      }
      if (this.plan.triggerOn.unit == 'year') {
        this.$set(this.plan.triggerOn, 'monthOfYear', this.monthOfYears[0].code)
      }
    },
  },
  created() {
    if (this.parameter) this.plan = Object.assign(this.plan, JSON.parse(JSON.stringify(this.parameter)))

    if (!this.plan.triggerOn)
      this.plan.triggerOn = {
        unit: 'day',
        dayOfWeek: 0,
        dayOfMonth: 1,
        monthOfYear: 1,
      }

    if (!this.plan.triggerTerm)
      this.plan.triggerTerm = {
        start: this.moment()
          .add(1, 'days')
          .format('YYYY-MM-DD'),
      }

    if (this.plan.triggerTerm.end) {
      this.triggerTerm = [this.plan.triggerTerm.start, this.plan.triggerTerm.end]
      this.termMarker = 'short-term'
    }
  },
  mounted() {
    this.dayOfMonths = Array.from({ length: 31 }).map((v, k) => {
      return {
        code: k + 1,
        name: k + 1 + '日',
      }
    })
    this.monthOfYears = Array.from({ length: 12 }).map((v, k) => {
      return {
        code: k + 1,
        name: k + 1 + '月',
      }
    })
  },
}
</script>

<style lang="scss" scoped>
.condition {
  display: flex;
  font-size: 14px;
  line-height: 32px;
  margin-top: 15px;
  padding-right: 10px;

  .label {
    flex-shrink: 0;
    width: 130px;
    font-size: 14px;
    text-align: right;
    margin-right: 10px;
  }
  > .label {
    font-weight: bold;
  }

  .plan {
    flex: 1;
    padding-bottom: 5px;

    .rowlist {
      flex: 1;
      display: flex;
      margin-bottom: 10px;

      .label {
        width: 73px;
        text-align: right;

        > span.required {
          color: red;
        }
      }

      .el-select {
        width: 80px;
        margin-right: 10px;
      }

      .trigger-term {
        .el-radio {
          margin: 0;
          display: block;
          line-height: 32px;
          b {
            margin-left: 10px;
            font-weight: normal;
            color: #244159;
          }
        }
        .el-date-editor {
          margin-left: 10px;
          width: 140px;

          .el-input__inner {
            padding: 0;
          }
        }
        .el-range-editor {
          width: 250px;
        }
      }
    }
  }
}
</style>
