<template>
  <el-dialog v-model="showProxy" title="提货时段配置" width="50%" :close-on-click-modal="false">
    <el-form label-width="160px">
      <el-form-item label="每日最早可提货时间：">
        <el-time-picker
          v-model="pickUpTimeForm.EarliestTime"
          placeholder="每日最早可提货时间"
          format="HH:mm"
          value-format="HH:mm"
        />
      </el-form-item>
      <el-form-item label="每日最晚可提货时间：">
        <el-time-picker
          v-model="pickUpTimeForm.LatestTime"
          placeholder="每日最晚可提货时间"
          format="HH:mm"
          value-format="HH:mm"
        />
      </el-form-item>
      <el-form-item label="预约提货最长时段：">
        <el-select style="width: 220px" v-model="pickUpTimeForm.LongestPeriod" placeholder="预约提货最长时段" filterable>
          <el-option label="当天" :value="0" />
          <el-option label="3天内" :value="3" />
          <el-option label="5天内" :value="5" />
          <el-option label="7天内" :value="7" />
        </el-select>
      </el-form-item>
      <el-form-item label="提货时段最小间隔：">
        <el-select
          style="width: 220px"
          v-model="pickUpTimeForm.ShortestInterval"
          placeholder="提货时段最小间隔"
          filterable
        >
          <el-option label="20分钟" :value="20" />
          <el-option label="30分钟" :value="30" />
          <el-option label="40分钟" :value="40" />
          <el-option label="60分钟" :value="60" />
          <el-option label="120分钟" :value="120" />
        </el-select>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button type="primary" @click="handleSave">保存</el-button>
      <el-button @click="showProxy = false">取消</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { reactive, watch } from 'vue'
import { ElMessage } from 'element-plus'
import * as API from '../api'
import type { PickUpPreTime } from '../etypes'
import store from '@/store'

const props = defineProps({
  show: Boolean,
  shopId: {
    type: Number,
    default: 0,
  },
})

const emit = defineEmits(['update:show'])
const showProxy = useVModel(props, 'show', emit)

const pickUpTimeForm = reactive<PickUpPreTime>({
  ID: 0,
  MallID: store.getters.mallId,
  ShopID: props.shopId,
  GroupID: store.getters.groupId,
  EarliestTime: '',
  LatestTime: '',
  LongestPeriod: 0,
  ShortestInterval: 20,
})

// 弹窗打开时加载配置
watch(showProxy, async (val) => {
  if (val) {
    try {
      const res: any = await API.DeliverTemplateGetPickUpPreTimeAPI({
        mallID: store.getters.mallId,
        shopID: props.shopId,
        groupId: store.getters.groupId,
      })
      if (res.Code === 1 && res.Data) {
        pickUpTimeForm.EarliestTime = res.Data.EarliestTime || ''
        pickUpTimeForm.LatestTime = res.Data.LatestTime || ''
        pickUpTimeForm.ID = res.Data.ID || 0
        pickUpTimeForm.LongestPeriod = res.Data.LongestPeriod ?? 0
        pickUpTimeForm.ShortestInterval = res.Data.ShortestInterval ?? 20
      }
    } catch (error) {
      console.error('获取提货时段配置失败', error)
    }
  }
})

// 保存
const handleSave = async () => {
  try {
    const res: any = await API.DeliverTemplateSavePickUpPreTimeAPI({
      ...pickUpTimeForm,
      ShopID: props.shopId,
    })
    if (res.Code === 1) {
      ElMessage.success('保存成功')
      showProxy.value = false
    } else {
      ElMessage.error(res.Message || '保存失败')
    }
  } catch (error) {
    ElMessage.error('保存失败')
  }
}
</script>