<template>
  <el-dialog
    v-model="dialogVisible"
    title="变更明细"
    width="800px"
    :close-on-click-modal="false"
    :close-on-press-escape="false"
  >
    <el-table :data="detailList" stripe style="width: 100%">
      <el-table-column prop="FieldDesc" label="变更信息" align="center"/>
      <el-table-column prop="OldValueDesc" label="变更前" align="center"/>
      <el-table-column prop="NewValueDesc" label="变更后" align="center"/>
    </el-table>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue'
import { UserInfoChangeHistoryDetailApi } from '@/api/assist'

const route = useRoute()
interface Props {
  visible: boolean
  historyId: string
}

interface ChangeDetail {
  Key: string
  OldValue: string
  NewValue: string
}

interface MemberInfo {
  CardNo?: string
  Bonus?: number
  Updator?: string
}

const props = defineProps<{
  visible: boolean
  memberInfo?: MemberInfo
}>()
const emit = defineEmits(['update:visible'])

const dialogVisible = ref(false)
const detailList = ref<ChangeDetail[]>([])

watch(() => props.visible, (val) => {
  dialogVisible.value = val
  if (val && props.memberInfo.historyId) {
    loadDetail()
  }
})

watch(dialogVisible, (val) => {
  emit('update:visible', val)
})

const loadDetail = async () => {
  try {
    const res = await UserInfoChangeHistoryDetailApi({
      MallID: route.query.mallID,
      UserID: props.memberInfo.userid,
      HistoryID: props.memberInfo.historyId
    })
    if (res?.List && res?.List.length>0) {
      detailList.value = res?.List.map(item => ({
        FieldDesc: item.FieldDesc || '',
        OldValueDesc: item.OldValueDesc || '',
        NewValueDesc: item.NewValueDesc || ''
      }))
    }
  } catch (error) {
    console.error('获取变更明细失败:', error)
  }
}
</script>