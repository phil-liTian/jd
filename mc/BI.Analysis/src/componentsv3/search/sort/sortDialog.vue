<template>
  <!-- 排序弹窗 -->
  <el-dialog class="thmemBottomMenu" title="排序" :visible.sync="dialogVisible" width="700px" :before-close="handleClose">
    <el-form ref="form" label-width="120px" size="small" :model="paging">
      <el-form-item v-if="paging.orders && paging.orders.length" :label="paging.orders && paging.orders.length ? '排序字段' : ''" class="mg-b-10">
        <draggable class="drag-list" v-model="paging.orders" draggable=".dragitem" handle=".dragrank">
          <div class="dragitem" v-for="(item, index) in paging.orders" :key="item.key" style="display: flex; align-items: center; margin-bottom: 10px">
            <!-- 字段下拉 -->
            <el-select v-model="item.alias" placeholder="请选择" clearable class="wd-300" @change="val => changeField(val, item)">
              <el-option-group v-for="(group, groupidx) in fieldArr" :key="groupidx" :label="group.label">
                <el-option
                  v-for="(opt, optidx) in group.options"
                  :key="optidx"
                  :value="`${opt.usage}_${opt.index}_${opt.dataType}`"
                  :label="`${opt.name} ${opt.operateObj.aggname || ''}`"
                  :disabled="paging.orders.some(item => item.alias === `${opt.usage}_${opt.index}_${opt.dataType}`)"
                >
                  {{ opt.name }}<span v-if="opt.operateObj.aggname" style="color: #aaaaaa; margin-left: 4px">{{ opt.operateObj.aggname }}</span>
                </el-option>
              </el-option-group>
            </el-select>
            <!-- 规则下拉 -->
            <el-select v-if="item.alias" v-model="item.direction" placeholder="请选择" class="wd-150 mg-l-10">
              <el-option
                v-for="rl in item.alias.split('_')[2] === 'Date' ? dateRuleArr : item.alias.split('_')[2] === 'String' ? stringRuleArr : otherRuleArr"
                :key="rl.value"
                :value="rl.value"
                :label="rl.label"
              ></el-option>
            </el-select>
            <!-- 单行操作按钮 -->
            <i class="dragrank el-icon-rank" />
            <i class="el-icon-close" @click.prevent="handleRemove(item)"></i>
          </div>
        </draggable>
      </el-form-item>
      <el-form-item
        label=""
        :style="{
          'margin-left': paging.orders && paging.orders.length ? '-10px' : '-50px',
        }"
      >
        <el-button type="text" size="middle" @click="handleAdd"> <i class="plusicon">+</i>指标/分组 </el-button>
      </el-form-item>
      <el-form-item v-if="paging.orders.length" label="TOP设置" class="mg-t-50">
        <div style="display: flex; align-items: center">
          <!-- TOP选择 -->
          <el-select v-model="paging.mode" placeholder="请选择" clearable class="wd-150" @change="handleChangeMode">
            <el-option v-for="top in topDicts" :key="top.value" :value="top.value" :label="top.label"></el-option>
          </el-select>
          <!-- 值设置 -->
          <template v-if="paging.mode === 'TOP'">
            <el-input-number
              v-model="paging.top"
              placeholder="请输入数值"
              controls-position="right"
              :min="0"
              :max="10000"
              class="wd-150 mg-l-10"
            ></el-input-number>
          </template>
          <template v-if="paging.mode === 'TOP_RANGE'">
            <el-input-number
              v-model="paging.value[0]"
              placeholder="请输入数值"
              controls-position="right"
              :min="0"
              :max="10000"
              class="wd-150 mg-l-10"
            ></el-input-number>
            <span class="mg-l-10">~</span>
            <el-input-number
              v-model="paging.value[1]"
              placeholder="请输入数值"
              controls-position="right"
              :min="0"
              :max="10000"
              class="wd-150 mg-l-10"
            ></el-input-number>
          </template>
          <template v-if="paging.mode === 'PERCENT'">
            <el-input-number
              v-model="paging.value[0]"
              placeholder="请输入数值"
              controls-position="right"
              :min="0"
              :max="100"
              class="wd-150 mg-l-10"
            ></el-input-number>
            <span class="mg-l-10">%</span>
          </template>
          <template v-if="paging.mode === 'PERCENT_RANGE'">
            <el-input-number
              v-model="paging.value[0]"
              placeholder="请输入数值"
              controls-position="right"
              :min="0"
              :max="100"
              class="wd-150 mg-l-10"
            ></el-input-number>
            <span class="mg-l-10">~</span>
            <el-input-number
              v-model="paging.value[1]"
              placeholder="请输入数值"
              controls-position="right"
              :min="0"
              :max="100"
              class="wd-150 mg-l-10"
            ></el-input-number>
            <span class="mg-l-10">%</span>
          </template>
        </div>
      </el-form-item>
    </el-form>
    <div class="dialog-footer">
      <el-button class="cancel" size="small" @click="handleClose">取 消</el-button>
      <el-button class="cancel" size="small" @click="clearSort">重 置</el-button>
      <el-button type="primary" size="small" @click="handleSubmit">确 定</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { mapState } from 'vuex'
import draggable from 'vuedraggable'
import datajs from '@/jsondatas/staticdata.js'

export default {
  props: {
    // 已选指标列表
    measuresList: {
      type: Array,
      required: true,
    },
    // 已选分组列表
    groupsList: {
      type: Array,
      required: true,
    },
  },
  data() {
    return {
      topDicts: datajs.topDicts,
      dialogVisible: false,
      // 规则下拉数据源
      dateRuleArr: [
        {
          value: 'asc',
          label: '顺序',
        },
        {
          value: 'desc',
          label: '倒序',
        },
      ],
      stringRuleArr: [
        {
          value: 'asc',
          label: 'A-Z',
        },
        {
          value: 'desc',
          label: 'Z-A',
        },
      ],
      otherRuleArr: [
        {
          value: 'asc',
          label: '升序',
        },
        {
          value: 'desc',
          label: '降序',
        },
      ],
      // 表单对象
      paging: {
        mode: 'TOP',
        top: undefined,
        value: [],
        orders: [],
      },
    }
  },
  components: { draggable },
  computed: {
    ...mapState({}),
    // 字段下拉数据源
    fieldArr() {
      const result = []
      if (this.measuresList?.length) {
        result.push({
          label: '指标',
          options: this.measuresList.map((item, index) => {
            item.usage = 'Measure'
            item.index = index
            return item
          }),
        })
      }
      if (this.groupsList?.length) {
        result.push({
          label: '分组',
          options: this.groupsList.map((item, index) => {
            item.usage = 'Group'
            item.index = index
            return item
          }),
        })
      }
      return result
    },
  },
  watch: {
    measuresList(val) {
      console.log('measuresList', val)
    },
    groupsList(val) {
      console.log('groupsList', val)
    },
  },
  async created() {},
  methods: {
    // 排序字段 - 新增按钮
    handleAdd() {
      let alias = ''
      let curitem = ''
      const arr = this.fieldArr
        .map(item => {
          return item.options
        })
        .flat()
      for (let i = 0; i < arr.length; i++) {
        curitem = arr[i]
        const value = `${curitem.usage}_${curitem.index}_${curitem.dataType}`
        const isExist = this.paging.orders.some(jtem => jtem.alias === value)
        if (!isExist) {
          alias = value
          break
        }
      }
      this.paging.orders.push({
        key: Date.now(),
        alias,
        direction: 'desc',
        code: curitem.code,
      })
    },
    changeField(val, item) {
      let findfield = ''
      this.fieldArr.forEach(x => {
        const finditem = x.options.find(m => val == `${m.usage}_${m.index}_${m.dataType}`)
        if (finditem) findfield = finditem
      })
      item.direction = 'asc'
      item.code = findfield.code
      item.usage = findfield.usage
    },

    // 排序字段 - 删除按钮
    handleRemove(item) {
      const index = this.paging.orders.indexOf(item)
      if (index !== -1) {
        this.paging.orders.splice(index, 1)
      }
    },

    // 切换TOP mode
    handleChangeMode(val) {
      if (!val) this.paging.mode = null
      this.paging.top = undefined
      this.paging.value = []
    },

    // 打开弹窗
    handleOpen() {
      this.dialogVisible = true
      if (this.paging.orders.length === 0) {
        this.handleAdd()
        this.paging.mode = 'TOP'
      } else if (!this.paging.mode) {
        this.paging.mode = 'TOP'
      }
    },

    // 关闭弹窗
    handleClose() {
      this.dialogVisible = false
    },
    // 重置
    clearSort() {
      this.paging.orders = []
    },

    // 提交数据
    handleSubmit() {
      this.handleClose()
      const result = JSON.parse(JSON.stringify(this.paging))
      // 处理排序字段
      result.orders = result.orders
        .filter(item => {
          return item.alias
        })
        .map(item => {
          const [usage, index] = item.alias.split('_')
          return {
            usage,
            index: parseInt(index),
            direction: item.direction,
            code: item.code,
          }
        })
      // 如果未设置排序，则直接将TOP设置重置
      if (!result.orders.length) {
        result.mode = null
        result.top = undefined
        result.value = []
      }
      // 设置了排序，重置未完整填写的TOP
      if (result.mode === 'TOP' && !result.top) {
        result.mode = null
        result.top = undefined
      }
      if (result.mode === 'TOP_RANGE' && (result.value[0] == null || result.value[1] == null)) {
        result.mode = null
        result.value = []
      }
      if (result.mode === 'PERCENT' && result.value[0] == null) {
        result.mode = null
        result.value = []
      }
      if (result.mode === 'PERCENT_RANGE' && (result.value[0] == null || result.value[1] == null)) {
        result.mode = null
        result.value = []
      }
      console.log(result)
      this.$emit('ok', result)
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
.row-btn {
  height: 32px;
  padding: 0 12px;
  margin-left: 5px;
  font-size: 18px;
}
i {
  margin-left: 10px;
  @include high_color1($highcolor-cheng);
  cursor: pointer;
  &.el-icon-rank {
    cursor: move;
  }
}
.wd-150 {
  width: 150px;
}
.mg-l-10 {
  margin-left: 10px;
}
</style>
