<template>
  <fragment>
    <el-form-item :prop="'conditions.' + index + '.operator'">
      <el-select class="auto-width" v-model="showrow.operator" @change="handleChange" placeholder="请选择">
        <el-option v-for="ope in filterOperators" :key="ope.code" :label="ope.name" :value="ope.code"></el-option>
      </el-select>
    </el-form-item>
    <!-- 生日、开卡时间、付费会员注册时间、付费会员到期时间 - 区间 -->
    <template v-if="['relativeLater'].includes(showrow.operator)">
      <el-form-item>
        <span class="custom-el-input-text">
          在<template v-if="['_card_time', '_member_plus_apply_time'].includes(showrow.code) && eventType === 2">过去</template>
          <template v-if="['_member_plus_expire_time'].includes(showrow.code) && eventType === 2">未来</template>
        </span>
        <el-form-item :prop="'conditions.' + index + '.values'" style="margin-bottom: 0; margin-right: 0">
          <el-input v-model.number="showrow.values[0]" v-input.int style="width: 88px" placeholder="请输入" clearable />
        </el-form-item>
        <span class="custom-el-input-text">天内</span>
        <slot name="operate"></slot>
      </el-form-item>
    </template>
    <!-- 消费日期（固定）- 区间 -->
    <template v-else-if="['derange'].includes(showrow.operator)">
      <el-form-item :prop="'conditions.' + index + '.values'">
        <div style="width: 270px">
          <el-date-picker
            class="el-date-picker--custom"
            v-model="timeRange"
            type="daterange"
            range-separator="~"
            start-placeholder="开始时间"
            end-placeholder="结束时间"
            format="yyyy-MM-dd"
            value-format="yyyy-MM-dd"
            :editable="false"
            style="width: 100%"
          />
        </div>
        <slot name="operate"></slot>
      </el-form-item>
    </template>
    <!-- 其他（用户判断节点： 单次、周期） -->
    <template v-else>
      <!-- 本日、本周、本月、本年、几（年，月，周，天）(前， 后）-->
      <el-dropdown
        trigger="click"
        ref="dateDropRef"
        @command="handleSelect"
        :hide-on-click="false"
      >
        <span class="el-dropdown-link">
          <el-form-item :prop="'conditions.' + index + '.values'">
            <el-input style="width: 88px" v-model="dateDisplayValue" readonly></el-input>
            <slot name="operate"></slot>
          </el-form-item>
        </span>
        <el-dropdown-menu slot="dropdown">
          <el-dropdown-item 
            :class="{ selected: stageCode === item.code }" 
            v-for="(item, index) in dateOptions" 
            :key="index" 
            :command="item.code"
          >
            <div style="padding: 3px 0">{{ item.name }}</div>
          </el-dropdown-item>
          <el-dropdown-item
            style="margin-top: 7px"
            :class="{ selected: stageCode === 'custom' }"
            v-if="userDateOptions && userDateOptions.length"
            :command="'custom'"
            @click.native="stageCode = 'custom'"
          >
            <div style="padding: 3px 0">
              <el-input 
                v-model.number="dropdownObj.code" 
                v-input.int 
                style="width: 70px; margin-right: 10px" 
                clearable
              ></el-input>
              <el-select 
                style="width: 70px; margin-right: 10px" 
                v-model="dropdownObj.cycle" 
                placeholder=""
              >
                <el-option 
                  v-for="(item2, index2) in typeList" 
                  :key="index2" 
                  :label="item2.label" 
                  :value="item2.value" 
                  @click.native="handleNativeChange"
                ></el-option>
              </el-select>
              <el-select style="width: 70px" v-model="dropdownObj.relativeState" placeholder="">
                <el-option
                  v-for="(item2, index2) in userDateOptions"
                  :key="index2"
                  :label="item2.name"
                  :value="item2.code"
                  @click.native="handleNativeChange"
                ></el-option>
              </el-select>
              <el-popover placement="bottom-start" :width="200">
                <i slot="reference" class="el-icon-info" style="display: inline-block; margin-left: 10px"></i>
                <div v-if="dropdownObj.relativeState === 'before'" style="font-size: 12px">
                  举例：如果今天是1月10日，"3日前"指的是1月7日。
                </div>
                <div v-if="dropdownObj.relativeState === 'after'" style="font-size: 12px">
                  举例：如果今天是1月1日，"3日后"指的是1月4日。
                </div>
              </el-popover>
            </div>
          </el-dropdown-item>
          <div class="dis_flex" style="padding: 10px">
            <el-button style="margin-left: auto" round @click="handleCancel">取消</el-button>
            <el-button round type="primary" @click="handleConfirm">确定</el-button>
          </div>
        </el-dropdown-menu>
      </el-dropdown>
    </template>
  </fragment>
</template>

<script>
import { Fragment } from "vue-fragment";

export default {
  name: 'DateFilter',
  components: {
    Fragment
  },
  props: {
    operators: {
      type: Array,
      default: () => []
    },
    dateOptions: {
      type: Array,
      default: () => []
    },
    userDateOptions: {
      type: Array,
      default: () => []
    },
    value: {
      type: Object,
      default: () => ({})
    },
    index: {
      type: Number,
      default: 0
    },
    disabled: {
      type: Boolean,
      default: false
    }
  },
  
  data() {
    return {
      eventType: 2,
      dropdownObj: {
        code: '',
        cycle: '',
        relativeState: ''
      },
      stageCode: '',
      typeList: [
        {
          label: '日',
          value: 'day'
        },
        {
          label: '周',
          value: 'week'
        },
        {
          label: '月',
          value: 'month'
        },
        {
          label: '年',
          value: 'year'
        }
      ]
    }
  },
  
  computed: {
    showrow: {
      get() {
        return this.value
      },
      set(value) {
        this.$emit('update:value', value)
      }
    },
    
    filterOperators() {
      const arr = this.operators || []
      if (![1, 2].includes(this.eventType) && 
          ['_card_time', '_member_plus_apply_time', '_member_plus_expire_time'].includes(this.showrow.code)) {
        return arr.filter(item => item.code !== 'relativeLater')
      } else {
        return arr
      }
    },
    
    timeRange: {
      get() {
        if (this.showrow.values && this.showrow.values.length && 
            this.showrow.values[0] && this.showrow.values[1]) {
          return [this.showrow.values[0], this.showrow.values[1]]
        } else {
          return []
        }
      },
      set(value) {
        if (value && value.length) {
          this.$set(this.showrow.values, 0, value[0])
          this.$set(this.showrow.values, 1, value[1])
        } else {
          this.showrow.values = []
        }
      }
    },
    
    dateDisplayValue() {
      if (this.showrow.cycle) {
        return `${this.showrow.values.length ? this.showrow.values[0] : ''}${this.getCircleName(this.showrow.cycle)}${this.getRelativeState(this.showrow.relativeState)}`
      } else {
        return `${this.showrow.values.length ? this.getValueName(this.showrow.values[0]) : ''}`
      }
    }
  },
  
  watch: {
    value: {
      handler(newValue) {
        if (newValue.cycle) {
          this.stageCode = 'custom'
          this.dropdownObj.code = newValue.values.length ? newValue.values[0] : ''
          this.dropdownObj.cycle = newValue.cycle
        } else {
          this.stageCode = newValue.values.length ? newValue.values[0] : ''
          this.dropdownObj.code = ''
          this.dropdownObj.cycle = 'day'
        }
        this.dropdownObj.relativeState = newValue.relativeState || 
          (this.userDateOptions[0] && this.userDateOptions[0].code) || ''
      },
      deep: true,
      immediate: true
    }
  },
  
  methods: {
    handleChange(e) {
      this.showrow.cycle = ''
      this.showrow.values = []
      
      if ([1, 2].includes(this.eventType) && e === 'relativeLater') {
        if (['_card_time', '_member_plus_apply_time'].includes(this.showrow.code)) {
          this.showrow.relativeState = 'before'
        } else if (['_member_plus_expire_time'].includes(this.showrow.code)) {
          this.showrow.relativeState = 'after'
        } else {
          this.showrow.relativeState = ''
        }
      } else {
        this.showrow.relativeState = ''
      }
    },
    
    getCircleName(value) {
      const item = this.typeList.find(item => item.value === value)
      return item ? item.label : ''
    },
    
    getRelativeState(value) {
      const item = this.userDateOptions.find(item => item.code === value)
      return item ? item.name : ''
    },
    
    getValueName(value) {
      const item = this.dateOptions.find(item => item.code === value)
      return item ? item.name : ''
    },
    
    handleSelect(value) {
      if (value) {
        this.stageCode = value
      }
    },
    
    handleCancel() {
      this.$refs.dateDropRef.handleClose()
    },
    
    handleConfirm() {
      if (this.stageCode === 'custom') {
        if (this.dropdownObj.code === '' || this.dropdownObj.cycle === '') {
          this.$message.error('填写值不能为空')
          return
        }
        this.$set(this.showrow.values, 0, this.dropdownObj.code)
        this.showrow.cycle = this.dropdownObj.cycle
        this.showrow.relativeState = this.dropdownObj.relativeState
      } else {
        this.$set(this.showrow.values, 0, this.stageCode)
        this.showrow.cycle = ''
        this.showrow.relativeState = ''
      }
      this.$refs.dateDropRef.handleClose()
    },
    
    handleNativeChange() {
      this.$refs.dateDropRef.handleOpen()
    }
  }
}
</script>

<style lang="scss" scoped>
.el-dropdown-menu__item {
  &.selected {
    background-color: #f5f7fa;
    color: #409eff;
  }
}

.custom-el-input-text {
  line-height: 32px;
  font-size: 14px;
  margin: 0 5px;
}

.dis_flex {
  display: flex;
  align-items: center;
}
</style>