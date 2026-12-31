<template>
  <div>
    <el-form
      :model="localFormData"
      label-width="auto"
    >
      <el-row>
        <el-col :span="8">
          <el-form-item label="服务区">
            <el-select
              v-model="localFormData.fuwu"
              placeholder="Select"
              size="large"
              style="width: 240px"
            >
              <el-option
                v-for="item in options1"
                :key="item.value"
                :label="item.label"
                :value="item.value"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="物品分类">
            <el-input
              v-model="localFormData.fenlei"
              style="width: 240px"
              placeholder="请输入关键字"
            />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="手机联系人">
            <el-input
              v-model="localFormData.phone"
              style="width: 240px"
              placeholder="请输入手机号"
            />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="领取状态">
            <el-select
              v-model="localFormData.status"
              placeholder="Select"
              size="large"
              style="width: 240px"
            >
              <el-option
                v-for="item in lingquOptions"
                :key="item.value"
                :label="item.label"
                :value="item.value"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="订单状态">
            <el-select
              v-model="localFormData.orderStatus"
              placeholder="Select"
              size="large"
              style="width: 240px"
            >
              <el-option
                v-for="item in orderOptions"
                :key="item.value"
                :label="item.label"
                :value="item.value"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="捡拾日期">
            <el-date-picker
              v-model="localFormData.times"
              type="daterange"
              range-separator="To"
              size="large"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
              value-format="YYYY-MM-DD"
            />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-button
            type="primary"
            plain
            round
            size="large"
            @click="search"
          >
            查询
          </el-button>
        </el-col>
      </el-row>
    </el-form>
    <el-divider />
  </div>
</template>

<script setup lang="ts">
import { reactive, toRefs, computed } from 'vue'
import type { SearchType } from '../type'
defineOptions({
    name: 'SearchCom'
})
const props = defineProps<{
    formData: SearchType
}>()

const emit = defineEmits<{
    (e: 'update:formData', value: SearchType): void,
    (e: 'click'): void
}>()

const state = reactive({
    options1: [{
        label: '红河',
        value: '1'
    }],
    lingquOptions: [{
        label: '全部',
        value: 0
    },
    {
        label: '未领取',
        value: 1
    },
    {
        label: '已领取',
        value: 2
    },
    {
        label: '已移交',
        value: -1
    },
    {
        label: '已销毁',
        value: -2
    }],
    orderOptions: [{
        label: '全部',
        value: 0
    },
    {
        label: '正常',
        value: 1
    },
    {
        label: '关闭',
        value: 2
    },{
        label: '已取消',
        value: -1
    },
    {
        label: '管理员取消',
        value: -2
    }]
})
const { options1, lingquOptions, orderOptions } = toRefs(state)

const localFormData = computed({
    get: () => props.formData,
    set: (val) => {
        console.log(val)
        emit('update:formData', val)
    }
})
// emits('update:formData',props.formData)

const search = () => {
    // console.log(props.formData)
    emit('click')
}


</script>