<template>
  <el-button plain type="primary" @click="openUpdateModal">{{ btnName }}</el-button>
  <el-dialog :title="title" v-model="showModel" width="500px">
    <div>
      <div>如列表数据与企微后台数据存在差异，可以进行数据同步。确认后将同步企微后台数据。</div>
      <div style="color: #999; margin-top: 10px">注：因企微接口调用存在次数限制，每天最多可以同步五次，超多同步次数后需要第二天重试</div>
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button type="default" @click="showModel = false">取消</el-button>
        <el-button v-if="isSynchronizing" loading type="primary">数据同步中</el-button>
        <el-button v-else type="primary" @click="confirmUpdateModal">确定</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, computed } from 'vue'
import { useRoute } from 'vue-router'
import { ElLoading, ElMessage } from 'element-plus'
import { fullSyncCustomerApi, fullSyncGroupApi, fullSyncTagApi, fullSyncUserApi } from '@/api/wecom/account'

interface Props {
  type: number | string
}

const props = withDefaults(defineProps<Props>(), {
  type: 0,
})

const route = useRoute()
const showModel = ref(false)
const isSynchronizing = ref(false)
const mallID = ref(route.query.mallID || route.query.cbId || 0)

const btnName = computed(() => {
  return getName()
})
const title = computed(() => {
  return getName()
})

const getName = () => {
  const list: any = [
    {
      type: 1,
      name: '更新企微客户数据',
    },
    {
      type: 2,
      name: '更新企微群数据',
    },
    {
      type: 3,
      name: '更新标签',
    },
    {
      type: 4,
      name: '同步企微账号信息',
    },
  ]
  if (props.type) {
    return list.find((item: any) => item.type == props.type).name
  } else {
    return ''
  }
}

const openUpdateModal = () => {
  isSynchronizing.value = false
  showModel.value = true
}

const confirmUpdateModal = async () => {
  let loadingInstance = ElLoading.service({
    text: '数据同步中...',
    background: 'rgba(0,0,0,0.8)',
    target: document.querySelector('.el-dialog'),
  })

  if (isSynchronizing.value) return
  isSynchronizing.value = true

  let res: any = {}
  if (props.type == 1) {
    res = await fullSyncCustomerApi({
      mallId: mallID.value,
    })
  } else if (props.type == 2) {
    res = await fullSyncGroupApi({
      mallId: mallID.value,
    })
  } else if (props.type == 3) {
    res = await fullSyncTagApi({
      mallId: mallID.value,
    })
  } else if (props.type == 4) {
    res = await fullSyncUserApi({
      mallId: mallID.value,
    })
  }

  if (res.bizCode === 1) {
    loadingInstance.setText('数据同步成功')
    showModel.value = false
  } else {
    loadingInstance.setText('数据同步失败')
  }

  setTimeout(() => {
    loadingInstance.close()
    isSynchronizing.value = false
  }, 800)
}
</script>
