<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-result-box">
        <h3>1. 通知公告</h3>
        <p>
          登录企业微信后台 - 应用管理 ，选择企微猫管家应用，点击聊天工具栏；<el-link
            type="primary"
            target="_blank"
            href="https://open.work.weixin.qq.com/help2/pc/14694?person_id=1&searchData="
            >查看详情</el-link
          >
        </p>
        <br />
        <h3>2. 测试工具链接等信息</h3>
        <p style="color: #999">将下方链接名称及地址复制到聊天工具栏配置中即可</p>

        <el-table :data="tableData" style="width: 1000px; margin-top: 20px; max-width: 100%">
          <el-table-column prop="name" label="标题" width="180"></el-table-column>
          <el-table-column prop="url" label="链接地址"></el-table-column>
          <el-table-column prop="description" label="说明">
            <template v-slot="scope">
              <div style="white-space: pre-line;">{{ scope.row.description }}</div>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="100">
            <template #default="scope">
              <el-button type="text" @click="handleCopy(scope.row.url)">复制</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { useRoute } from 'vue-router'
import useClipboard from 'vue-clipboard3'
import { ElMessage } from 'element-plus'
import { configGetByMallId } from '@/api/wecom/account'

const route = useRoute()
const mallID = ref(route.query.mallID || 0)
const { toClipboard } = useClipboard()
const tableData: any = ref([])

const getConfigGetByMallId = async () => {
  const res: any = await configGetByMallId({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    tableData.value = [
      {
        name: '回复助手',
        url: `/pages/index/index?url=${encodeURIComponent('/pages/replyAssistant/detail')}&configId=${res.data.id}&_target=true`,
        description: '客户联系人在会话中，可通过回复助手通过ai自动生成回复内容。\n注：此功能需先开通会话存档并购买AIGC会话服务',
      },
      {
        name: '权益发放',
        url: `/pages/index/index?url=${encodeURIComponent('/pages/equity/list')}&configId=${res.data.id}&_target=true`,
        description: '客户联系人可通过此功能，在聊天工具栏中直接向用户发放权益',
      },
    ]
  }
}

const handleCopy = async (url: string) => {
  try {
    await toClipboard(url)
    ElMessage.success(`复制成功！`)
  } catch (e: any) {
    ElMessage.warning('您的浏览器不支持复制：', e)
  }
}

onMounted(() => {
  getConfigGetByMallId()
})
</script>

<style scoped>
.el-header {
  background-color: #b3c0d1;
  color: #333;
  padding: 20px;
  font-size: 16px;
}

.el-main {
  padding: 20px;
}

p {
  margin: 0;
}
</style>
