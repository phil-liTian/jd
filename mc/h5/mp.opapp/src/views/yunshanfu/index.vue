<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar"><h1>云闪付授权管理</h1></div>
      <div class="mg-con-box">
        <el-form :model="form" label-width="300px">
          <el-form-item label="云闪付授权:">
            <el-button type="primary" plain round :icon="Search" :disabled="!form.appId" @click="showAuthDialog(true)">
              {{ context.infoButtonName }}
            </el-button>
            <el-button type="primary" plain round :icon="Edit" @click="showAuthDialog(false)">编辑</el-button>
            <el-button type="primary" plain round :icon="Delete" v-show="form.id" @click="onDel()">清除信息</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>

  <el-dialog v-model="context.dialogVisible" title="云闪付配置信息（见云闪付后台）" width="60%">
    <el-form :model="form" label-width="200px" :disabled="context.disabled">
      <el-form-item label="APPID:">
        <el-input v-model="form.appId" :maxlength="60" required :disabled="form.id > 0" />
      </el-form-item>
      <el-form-item label="小程序应用ID:">
        <el-input v-model="form.miniApplicationId" :maxlength="60" required :disabled="form.id > 0" />
      </el-form-item>
      <el-form-item label="密钥（签名）:">
        <el-input v-model="form.appSecrect" :maxlength="60" required />
      </el-form-item>
      <el-form-item label="对称密钥（加解密）:">
        <el-input v-model="form.symmetricKey" :maxlength="60" required />
      </el-form-item>
      <el-form-item label="验证公钥（接口验签）:">
        <el-input v-model="form.rsaPublicKey" type="textarea" :rows="5" :maxlength="2000" show-word-limit placeholder="验证公钥（接口验签）" />
      </el-form-item>
      <el-form-item label="验证私钥（接口签名）:">
        <el-input v-model="form.rsaPrivateKey" type="textarea" :rows="8" :maxlength="2000" show-word-limit placeholder="验证私钥（接口签名）" />
      </el-form-item>
    </el-form>
    <template #footer>
      <span class="dialog-footer">
        <el-button type="info" @click="context.dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="doSave()">确认</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox, ElLoading } from 'element-plus'
import { Search, Edit, Delete } from '@element-plus/icons-vue'
import { getList, save, del } from '@/api/yunshanfu/app'

const route = useRoute()
const router = useRouter()
const mallId = route.query.mallID
const form: any = ref({})
const context = ref({
  infoButtonName: '',
  dialogVisible: false,
  disabled: false,
})

async function init() {
  const res: any = await getList(mallId)
  form.value = res.data && res.data.length > 0 && res.data[0] ? res.data[0] : { mallId: mallId, appId: '' }
  context.value.infoButtonName = form.value.appId ? '已填写' : '未填写'
}
init()

async function showAuthDialog(disabled: boolean) {
  context.value.disabled = disabled
  context.value.dialogVisible = true
}

async function doSave() {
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
  ElMessageBox.confirm('确定清除信息吗？', '提示', {
    confirmButtonText: '确定',
    showCancelButton: false,
    type: 'warning',
  })
    .then(doDel)
    .catch(() => {})
}

async function doDel() {
  const loading = ElLoading.service({ fullscreen: true })
  try {
    const res: any = await del(mallId, form.value.id, form.value.appId)
    if (res.bizCode != 1) {
      ElMessage.error('清除失败，详情：' + res.msg)
      return
    }

    ElMessage.success('清除成功')
    setTimeout(() => {
      router.go(0)
    }, 1000)
  } catch (err) {
    ElMessage.error('清除失败，详情：' + err)
  } finally {
    loading.close()
  }
}
</script>
