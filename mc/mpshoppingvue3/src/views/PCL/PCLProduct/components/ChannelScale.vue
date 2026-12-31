<template>
  <el-dialog 
    v-model="showProxy" 
    title="调整渠道价" 
    width="40%"
    @close="handleClose"
  >
    <el-alert 
      title="商品已上架销售，更改售价可能会导致客诉，请谨慎操作！" 
      type="warning" 
      :closable="false"
      style="margin-bottom: 20px"
    />
    <el-form :model="form" label-width="120px">
      <el-form-item label="选择渠道：">
        <el-select v-model="form.ChannelID" placeholder="请选择渠道" @change="handleChannelChange">
          <el-option 
            v-for="channel in channelList" 
            :key="channel.ID" 
            :label="channel.Name" 
            :value="channel.ID"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="当前比例：">
        <span>{{ currentScale }}%</span>
      </el-form-item>
      <el-form-item label="调整比例：">
        <el-input-number 
          v-model="form.Scale" 
          :min="0" 
          :max="200" 
          :precision="2" 
          :step="1" 
        />
        <span style="margin-left: 8px">%</span>
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button @click="handleClose">取消</el-button>
      <el-button type="primary" @click="handleSave">确定修改</el-button>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, reactive, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { getChannelListAPI, batchChange3TPPriceAPI, showChannelScaleAPI } from '../api'
import type { ProductChannel } from '../etypes'

interface Props {
  show: boolean
}

interface Emits {
  (e: 'update:show', value: boolean): void
  (e: 'success'): void
}

const props = defineProps<Props>()
const emit = defineEmits<Emits>()

const showProxy = useVModel(props, 'show', emit)

const form = reactive({
  ChannelID: 0,
  Scale: 100
})

const channelList = ref<ProductChannel[]>([])
const currentScale = ref(100)

// 获取渠道列表
const getChannelList = async () => {
  try {
    const result = await getChannelListAPI(0) as any
    if (result?.Code === 1) {
      const channels = result.Data?.ProductChannels || []
      // 只显示第三方渠道
      channelList.value = channels.filter((c: ProductChannel) => 
        c.SourceType !== 0 && c.SourceType !== 1
      )
      if (channelList.value.length > 0) {
        form.ChannelID = channelList.value[0].ID
        getChannelScale()
      }
    }
  } catch (error) {
    console.error('获取渠道列表失败:', error)
  }
}

// 获取当前渠道比例
const getChannelScale = async () => {
  try {
    const result = await showChannelScaleAPI({ channelID: form.ChannelID }) as any
    if (result?.Code === 1) {
      currentScale.value = result.Data?.Scale || 100
      form.Scale = currentScale.value
    }
  } catch (error) {
    console.error('获取渠道比例失败:', error)
  }
}

// 渠道变化
const handleChannelChange = () => {
  getChannelScale()
}

// 保存
const handleSave = async () => {
  if (!form.Scale) {
    ElMessage.warning('请输入调整比例')
    return
  }

  try {
    const result = await batchChange3TPPriceAPI({
      channelID: form.ChannelID,
      scale: form.Scale
    }) as any
    
    if (result?.Code === 1) {
      ElMessage.success('调整成功')
      emit('success')
      handleClose()
    } else {
      ElMessage.error(result?.Message || '调整失败')
    }
  } catch (error) {
    console.error('调整渠道价失败:', error)
    ElMessage.error('调整失败')
  }
}

// 关闭
const handleClose = () => {
  showProxy.value = false
}

// 监听弹窗显示
watch(showProxy, (newVal) => {
  if (newVal && channelList.value.length === 0) {
    getChannelList()
  }
})
</script>

<style scoped lang="scss">
</style>