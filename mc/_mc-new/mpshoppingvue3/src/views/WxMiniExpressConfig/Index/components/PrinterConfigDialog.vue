<template>
  <el-dialog v-model="dialogVisible" title="配置面单打印员" width="1000px" :close-on-click-modal="false">
    <el-form :model="printerForm" label-width="150px">
      <el-row :gutter="20">
        <el-col :span="10">
          <el-form-item label="面单打印员姓名">
            <el-input v-model="printerForm.name" placeholder="请输入姓名" />
          </el-form-item>
        </el-col>
        <el-col :span="10">
          <el-form-item label="手机号">
            <el-input v-model="printerForm.mobile" placeholder="请输入手机号" />
          </el-form-item>
        </el-col>
        <el-col :span="4">
          <el-button icon="Plus" type="primary" @click="handleBindPrinter">+ 添加</el-button>
        </el-col>
      </el-row>
    </el-form>

    <el-table :data="printerList" stripe style="width: 100%">
      <el-table-column prop="Name" label="面单打印员姓名" width="200" />
      <el-table-column prop="Mobile" label="手机号" width="200" />
      <el-table-column label="操作">
        <template #default="scope">
          <el-space wrap style="margin:12px 0;">
            <el-button icon="Delete" plain type="danger" size="small" @click="handleUnBindPrinter(scope.$index)">删除</el-button>
          </el-space>
        </template>
      </el-table-column>
    </el-table>

    <el-col>
      <el-text type="danger" style="margin-top: 10px; display: block;">
        友情提示：面单打印员需要获取微信用户openid，因此需要先成为微信小程序快捷授权用户方可配置
      </el-text>
    </el-col>

    <template #footer>
      <div style="display: flex; justify-content: space-between; align-items: center;">
        <div>
          微信打印工具下载地址：<el-link href="https://developers.weixin.qq.com/miniprogram/dev/platform-capabilities/industry/express-download.html" target="_blank" type="primary">点此下载</el-link>
        </div>
        <div>
          <el-button @click="dialogVisible = false">关闭</el-button>
        </div>
      </div>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ElMessage, ElMessageBox } from 'element-plus'
import { getPrinterList, bindPrinter, unBindPrinter } from '../api'
import type { PrinterItem } from '../etypes'

const dialogVisible = ref(false)

const printerForm = ref({
  name: '',
  mobile: '',
  mallId: 0,
  shopId: 0,
})

const printerList = ref<PrinterItem[]>([])

const openDialog = async (mallId: number, shopId: number) => {
  printerForm.value.mallId = mallId
  printerForm.value.shopId = shopId
  printerForm.value.name = ''
  printerForm.value.mobile = ''

  try {
    const res = await getPrinterList({ mallId, shopId })
    if (res?.Code === 1) {
      printerList.value = res.Data || []
    } else {
      ElMessage.error(res?.Message || '获取打印员列表失败')
    }
  } catch (error) {
    ElMessage.error('获取打印员列表失败')
  }

  dialogVisible.value = true
}

const handleBindPrinter = async () => {
  if (!printerForm.value.name.trim()) {
    ElMessage.warning('请输入打印员姓名')
    return
  }
  if (!printerForm.value.mobile.trim()) {
    ElMessage.warning('请输入手机号')
    return
  }

  try {
    const res = await bindPrinter(printerForm.value)
    if (res?.Code === 1) {
      ElMessage.success('绑定成功')
      printerList.value.push({
        MallID: printerForm.value.mallId,
        ShopID: printerForm.value.shopId,
        Name: printerForm.value.name,
        Mobile: printerForm.value.mobile,
      })
      printerForm.value.name = ''
      printerForm.value.mobile = ''
    } else {
      ElMessage.error(res?.Message || '绑定失败')
    }
  } catch (error) {
    ElMessage.error('绑定失败')
  }
}

const handleUnBindPrinter = async (index: number) => {
  const printer = printerList.value[index]
  try {
    await ElMessageBox.confirm('是否确认删除？', '提示', {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    })

    const res = await unBindPrinter(printer)
    if (res?.Code === 1) {
      ElMessage.success('解绑成功')
      printerList.value.splice(index, 1)
    } else {
      ElMessage.error(res?.Message || '解绑失败')
    }
  } catch (error) {
    if (error !== 'cancel') {
      ElMessage.error('解绑失败')
    }
  }
}

defineExpose({
  openDialog,
})
</script>

<style scoped lang="scss"></style>