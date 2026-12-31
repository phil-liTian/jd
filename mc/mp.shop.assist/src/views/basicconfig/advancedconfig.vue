<!--应用配置-->
<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mgsearchtit">
        <div>AI模型场景值配置： ShoppingAssistant_v1</div>
        <div class="icon_btn">
          <el-icon type="primary" size="20" color="#409EFC" class="marl10">
            <Edit @click="isEdit = true" />
          </el-icon>
        </div>
        <div class="icon_btn">
          <el-input v-model="scenario" type="textarea" style="width: 240px; margin-left: 10px" placeholder="请输入场景值"
            input-type="planarity" />
          <el-button type="primary" @click="save">保存</el-button>
          <el-button>取消</el-button>
        </div>
      </div>
    </div>

  </div>
</template>
<script lang="ts" setup>

import { Edit } from '@element-plus/icons-vue'
import type { FormInstance, FormRules } from 'element-plus'


import type { TabsPaneContext } from 'element-plus'

import { formatImgUrl } from '@/utils/index'

const route = useRoute()
const use_Router = useRouter()
const mallID = ref(route.query.mallID || '0')
let isEdit = ref(false)
let scenario = ref('')
let getAssistantConfig = async () => {
  try {
    const { data } = await getAdvancedConfig({ mallID: mallID.value })
    console.log(data)
    scenario.value = data.scenario
  } catch (error) {
    console.log(error)
  }
}
let loading = false
let save = () => {
  if (loading) return
  loading = true
  if (!scenario.value) {
    ElMessage.error('场景值不能为空')
    return
  } else {
    saveAdvancedConfig({ mallId: mallID.value, scenario: scenario.value }).then(res => {
      console.log(res)
      if (res && res.d && res.m == 1) {
        ElMessage.success('保存成功')
      }
      loading = false
    }).catch(() => {
      loading = false
      ElMessage.error('保存失败')
    })
  }
  console.log(scenario.value)
}
onMounted(() => {
  getAssistantConfig()
})
</script>
<style lang="scss" scoped>
.marl10 {
  margin-top: 3px;
}

.icon_btn {
  margin-left: 10px;
  cursor: pointer;
}

.mgsearchtit {
  margin-top: 20px;
  display: flex;
}
</style>
