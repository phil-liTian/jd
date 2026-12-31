<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar"><h1>编辑默认回复</h1></div>
      <div class="mg-con-box">
        <el-form :model="form" label-width="300px" style="width: 50%">
          <el-form-item label="类型:">
            <el-radio-group v-model="form.cmsType">
              <el-radio label="text">文本</el-radio>
              <el-radio label="article">多图文</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item label="回复内容:" v-show="form.cmsType == 'text'">
            <el-input v-model="form.text" type="textarea" :rows="4" :maxlength="1000" />
          </el-form-item>
          <el-form-item label="选择素材:" v-show="form.cmsType == 'article'">
            <articleItemTemplate :item="selectedItem" :isview="true" v-if="selectedItem && showItem" />
            <el-button type="primary" plain round :icon="Search" @click="showArticleDialog()">选择素材</el-button>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" plain round :icon="Edit" @click="onSave()">保存</el-button>
            <el-button type="primary" plain round :icon="Delete" v-show="form.id" @click="onDel()">删除回复</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>

  <el-dialog v-model="context.dialogVisible" title="选择图文消息 " width="1200px">
    <articleTemplate :ismask="true" :isview="true" ref="articleTempRef" />
    <template #footer>
      <span class="dialog-footer">
        <el-button type="info" @click="context.dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="confirmHandle">确认</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref, nextTick } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox, ElLoading } from 'element-plus'
import { Search, Edit, Delete } from '@element-plus/icons-vue'
import { get, save, del } from '@/api/weixin/defaultReply'
import { get as getArticleTemplate } from '@/api/weixin/articleTemplate'
import articleTemplate from '@/views/weixin/articleTemplate/index.vue'
import articleItemTemplate from '@/views/weixin/articleTemplate/item.vue'

const route = useRoute()
const router = useRouter()
const mallId = route.query.mallID
const form: any = ref({})
const context = ref({
  dialogVisible: false,
  delActionName: '删除回复',
})

async function init() {
  const res: any = await get(mallId)
  form.value = res.data || { mallId: mallId, cmsType: 'text' }
  initSelectedArticleTemplate()
}
init()

async function onSave() {
  const loading = ElLoading.service({ fullscreen: true })
  try {
    const res: any = await save(form.value)
    if (res.bizCode != 1) {
      ElMessage.error('保存失败，详情：' + res.msg)
      return
    }

    ElMessage.success('保存成功')
    router.go(0)
  } catch (err) {
    ElMessage.error('保存失败，详情：' + err)
  } finally {
    loading.close()
  }
}

function onDel() {
  ElMessageBox.confirm('确定删除回复吗？', '提示', {
    confirmButtonText: '确定',
    showCancelButton: false,
    type: 'warning',
  })
    .then(doDel)
    .catch(() => {})
}

async function doDel() {
  const tag = '删除回复'
  const loading = ElLoading.service({ fullscreen: true })
  try {
    const res: any = await del(mallId, form.value.id)
    if (res.bizCode != 1) {
      ElMessage.error(tag + '失败，详情：' + res.msg)
      return
    }

    ElMessage.success(tag + '成功')
    setTimeout(() => {
      router.go(0)
    }, 1000)
  } catch (err) {
    ElMessage.error(tag + '失败，详情：' + err)
  } finally {
    loading.close()
  }
}

const articleTempRef: any = ref('')
const selectedItem: any = ref(null)
const showItem = ref(true)
const initSelectedArticleTemplate = async () => {
  if (form.value.cmsType == 'article' && form.value.refId) {
    const result: any = await getArticleTemplate(mallId, form.value.refId)
    if (result?.data) {
      selectedItem.value = result?.data
    }
  }
}
const showArticleDialog = () => {
  context.value.dialogVisible = true
}
const confirmHandle = () => {
  showItem.value = false
  selectedItem.value = articleTempRef.value.getSelectedItem()
  form.value.refId = selectedItem.value.id
  context.value.dialogVisible = false
  nextTick(() => {
    showItem.value = true
  })
}
</script>
