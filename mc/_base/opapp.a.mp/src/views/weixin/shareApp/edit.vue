<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar"><h1>编辑项目共用公众号</h1></div>
      <div class="mg-con-box">
        <el-form :model="form" label-width="300px" style="width: 50%">
          <el-form-item label="集团项目">
            <el-select v-model="projectId" placeholder="请选择" filterable clearable :disabled="form.id > 0">
              <el-option v-for="item in projects" clearable :key="item.id" :label="item.name" :value="item.id" />
            </el-select>
          </el-form-item>
          <el-form-item label="项目" prop="mallId">
            <el-select v-model="form.mallId" placeholder="请选择" filterable clearable :disabled="form.id > 0">
              <el-option v-for="item in projectMalls" clearable :key="item.id" :label="item.name" :value="item.id" />
            </el-select>
          </el-form-item>
          <el-form-item label="公众号所在项目" prop="appMallId">
            <el-select v-model="form.appMallId" placeholder="请选择" filterable clearable>
              <el-option v-for="item in projectMalls" clearable :key="item.id" :label="item.name" :value="item.id" />
            </el-select>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" plain round :icon="Edit" @click="onSave()">保存</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { ref, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox, ElLoading } from 'element-plus'
import { Search, Edit, Delete } from '@element-plus/icons-vue'
import { get, save, getMalls, getProjectConfigs } from '@/api/weixin/shareApp'

const route = useRoute()
const router = useRouter()
const id: any = route.query.id
const form: any = ref({ id: 0 })
const projects: any = ref([])
const projectId: any = ref()
const malls: any = ref([])
const projectMalls = computed(() => {
  if (!projectId.value) {
    return []
  }
  const mallIds = projects.value.find((t: any) => t.id == projectId.value)?.idlist || []
  return malls.value.filter((t: any) => mallIds.includes(t.id))
})

async function init() {
  await initProjects()
  await initMalls()
  if (id && id > 0) {
    const res: any = await get(id)
    form.value = res.data || { id: 0 }
    initProjectId(form.value.mallId)
  }
}
const initProjects = async () => {
  const res: any = await getProjectConfigs()
  projects.value = res.data || []
}
const initProjectId = async (mallId: any) => {
  projectId.value = getProjectId(mallId)
}
const getProjectId = (mallId: any) => {
  return projects.value.find((t: any) => t.idlist?.includes(mallId))?.id
}

const initMalls = async () => {
  const res: any = await getMalls('')
  malls.value = res.data || []
}
init()

async function onSave() {
  if (!form.value.mallId) {
    ElMessage.error('请选择项目')
    return
  }
  if (!form.value.appMallId) {
    ElMessage.error('请选择公众号所在项目')
    return
  }

  const loading = ElLoading.service({ fullscreen: true })
  try {
    const res: any = await save(form.value)
    if (res.bizCode != 1) {
      ElMessage.error('保存失败，详情：' + res.msg)
      return
    }

    ElMessage.success('保存成功')
    setTimeout(() => {
      router.push({
        name: 'weixinShareApp',
        query: {},
      })
    }, 1000)
  } catch (err) {
    ElMessage.error('保存失败，详情：' + err)
  } finally {
    loading.close()
  }
}
</script>
