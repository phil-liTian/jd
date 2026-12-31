<template>
  <el-card  >
    <h3>消息推送配置</h3>
    <el-divider />
    
    <div v-for="(item, index) in listData" :key="index" style="margin-bottom: 30px;">
      <h4 style="margin-bottom: 15px;">{{ item.title }}</h4>
      <el-form label-width="150px">
        <el-form-item label="推送时间">
          <el-radio-group v-model="item.PushType">
             <el-col>
            <el-radio v-if="item.type === 1" :value="1">
              <span>提前：</span>
              <el-input-number
                v-model="item.Days"
                :min="0"
                :max="999"
                controls-position="right"
                style="width: 120px; margin: 0 5px;"
                @change="formatToNumber(index, 'Days')"
              />
              <span>天，</span>
              于
              <el-time-picker
                v-model="item.Time"
                format="HH:mm"
                value-format="HH:mm"
                placeholder="选择时间"
                style="width: 160px; margin: 0 5px;"
                @blur="timeBlur(index, item)"
              />
              开始推送
            </el-radio>
             <el-col v-if="item.type === 1">
                <el-text type="info">注：为避免对用户的打扰引起投诉，推送时间请选择在 10:00-22:00 之间</el-text>
              </el-col>
            </el-col>
            <el-col>
            <el-radio :value="2">
              <span>{{ item.label }}前：</span>
              <el-input-number
                v-model="item.Hours"
                :min="0"
                :max="9999"
                controls-position="right"
                style="width: 120px; margin: 0 5px;"
                @change="formatToNumber(index, 'Hours')"
              />
              <span v-if="item.MessageType === 16">分钟</span>
              <span v-else>小时</span>
              开始推送
            </el-radio>
            </el-col>
          </el-radio-group>
        </el-form-item>
      </el-form>
    </div>
    
    <el-divider />
    
    <div style="text-align: center;">
      <el-button type="primary" @click="handleSave" :loading="saveLoading">保存</el-button>
    </div>
  </el-card>
</template>

<script lang="ts" setup>
import { getMessageConfig, saveMessageConfig } from './api'
import type { MessageConfigItem } from './etypes'
import store from '@/store'
import { ElMessage } from 'element-plus'

const listData = ref<MessageConfigItem[]>([
  { title: '自提到期提醒', type: 1, label: '自提到期', MessageType: 17, PushType: 1, Days: '', Hours: '', Time: null },
  { title: '提货开始提醒', type: 1, label: '提货到期', MessageType: 14, PushType: 1, Days: '', Hours: '', Time: null },
  { title: '商品即将开售通知', type: 2, label: '商品开售', MessageType: 16, PushType: 2, Days: '', Hours: '5', Time: null },
])

const saveLoading = ref(false)

onMounted(() => {
  getConfig()
})

const getConfig = async () => {
  try {
    const res = await getMessageConfig({ mallId: store.getters.mallId })
    if (res?.Code === 1 && res?.Data?.Configs) {
      // 更新配置
      res.Data.Configs.forEach((config) => {
        const item = listData.value.find((i) => i.MessageType === config.MessageType)
        if (item) {
          item.Hours = config.Hours === 0 ? '0' : config.Hours
          item.Days = config.Days === 0 ? '0' : config.Days
          item.Time = config.PushType === 2 ? null : (config.Time || null)
          item.PushType = config.PushType
        }
      })
    }
  } catch (error) {
    ElMessage.error('获取配置失败')
  }
}

const formatToNumber = (index: number, field: 'Days' | 'Hours') => {
  // 确保值为数字字符串
  if (listData.value[index][field] === '' || listData.value[index][field] === undefined) {
    listData.value[index][field] = ''
    return
  }
  // 转换为数字并转回字符串，确保是整数
  const num = parseInt(listData.value[index][field].toString())
  if (isNaN(num)) {
    listData.value[index][field] = '0'
  } else {
    listData.value[index][field] = num.toString()
  }
}

const timeBlur = (index: number, row: MessageConfigItem) => {
  // 时间选择器已经处理了格式，这里可以做额外的验证
  if (row.Time) {
    // 验证时间格式 HH:mm
    const timeRegex = /^([01]?[0-9]|2[0-3]):[0-5][0-9]$/
    if (!timeRegex.test(row.Time)) {
      ElMessage.warning('请输入正确的时间格式（HH:mm）')
      row.Time = null
    }
  }
}

const handleSave = async () => {
  if (saveLoading.value) {
    ElMessage.warning('正在执行中，请勿重复操作')
    return
  }
  
  // 准备保存数据
  const configs = listData.value.map((item) => {
    const config = { ...item }
    // 根据推送类型清空不需要的字段
    if (config.PushType === 1) {
      config.Hours = ''
    }
    if (config.PushType === 2) {
      config.Days = ''
      config.Time = null
    }
    return config
  })
  
  // 验证数据
  const hasInvalidConfig = configs.some((config) => {
    if (config.PushType === 1) {
      return !config.Days || !config.Time
    }
    if (config.PushType === 2) {
      return !config.Hours
    }
    return false
  })
  
  if (hasInvalidConfig) {
    ElMessage.warning('请先填写完整的推送配置')
    return
  }
  
  try {
    saveLoading.value = true
    const res = await saveMessageConfig({
      mallId: store.getters.mallId,
      configs,
    })
    
    if (res?.Code === 1) {
      ElMessage.success('保存成功')
      await getConfig()
    } else {
      ElMessage.error(`保存失败：${res?.Message || '未知错误'}`)
    }
  } catch (error) {
    ElMessage.error('保存失败')
  } finally {
    saveLoading.value = false
  }
}
</script>

<style scoped lang="scss"></style>