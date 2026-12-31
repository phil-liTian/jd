<template>
  <el-dialog
    class="dialogfile"
    :title="clickNode ? (isFile ? '添加文件夹' : '添加页面') : isFile ? '编辑文件夹' : '编辑页面'"
    v-model="visible"
    width="600px"
    :close-on-click-modal="false"
    :append-to-body="true"
    @close="fileClose"
  >
    <div class="dialog-body">
      <el-form>
        <el-form-item :label="isFile ? '文件夹名称' : '中文名称：'" label-width="120px">
          <el-input v-model="formInfo.filename" autocomplete="off" :placeholder="isFile ? '请输入文件夹名称' : '请输入中文名称'" />
        </el-form-item>
        <el-form-item v-if="!isFile" label="英文名称：" label-width="120px">
          <el-input v-model="formInfo.filenameEN" autocomplete="off" :placeholder="'请输入英文名称'" />
        </el-form-item>
        <el-form-item v-if="!clickNode && !isFile" label="页面路径：" label-width="120px">
          <el-radio v-if="commonJs._point('BI报表_仪盘表_新建')" v-model="formInfo.dataRadio" value="0">数据面版</el-radio>
          <el-radio v-if="commonJs._point('DS_F0007')" v-model="formInfo.dataRadio" value="2">数据面版（复杂报表）</el-radio>
          <el-radio v-model="formInfo.dataRadio" value="1">URL链接</el-radio>
          <div class="urllink" v-if="formInfo.dataRadio == '1'">
            <el-input v-model="formInfo.pageurl" type="textarea" :rows="2" placeholder="https://" />
          </div>
          <span class="errurltips" v-if="formInfo.dataRadio == '1' && errorurl">URL链接地址不完整</span>
        </el-form-item>
        <el-form-item v-if="clickNode && formInfo.dataRadio == '1'" label="URL链接：" label-width="120px">
          <el-input v-model="formInfo.pageurl" type="textarea" autocomplete="off" placeholder="https://" />
          <span class="errurltips" v-if="formInfo.dataRadio == '1' && errorurl">URL链接地址不完整</span>
        </el-form-item>
      </el-form>
    </div>
    <div class="dialog-footer">
      <el-button class="cancel" @click="visible = false">取 消</el-button>
      <el-button type="primary" @click="save">保 存</el-button>
    </div>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { ElMessageBox, ElMessage } from 'element-plus'
import commonJs from '@/script/common'
import { updataDashboard, addFolder, addDashboard, updateFolder } from '@/api/biapi'

const props = defineProps<{
  propsFileInfo?: any
}>()
const emit = defineEmits(['close', 'changeMenu'])

const { isFile } = props.propsFileInfo.clickNode || props.propsFileInfo || false
const clickNode = props.propsFileInfo.clickNode || null
const visible = ref(true)
const formInfo = ref({})
const errorurl = ref(false)

const fileClose = () => {
  emit('close')
}
const save = () => {
  if (isFile) {
    saveFile()
  } else {
    saveDashboard()
  }
}
const saveFile = () => {
  if (formInfo.value.dataRadio == 1 && testurl()) {
    return
  }
  if (!clickNode) {
    if (!formInfo.value.filename || formInfo.value.filename == ' ') {
      ElMessage.error('文件夹名字不能为空')
      return
    }
    let name = {
      name: formInfo.value.filename,
    }
    addFolder(name)
      .then(() => {
        emit('changeMenu')
        visible.value = false
      })
      .catch(() => {})
  } else {
    let data = {
      id: clickNode.id,
      name: formInfo.value.filename,
    }
    updateFolder(data).then(() => {
      emit('changeMenu')
      visible.value = false
    })
  }
}
const saveDashboard = () => {
  if (formInfo.value.dataRadio == '1' && testurl()) {
    return
  }
  if (!formInfo.value.filename || formInfo.value.filename == ' ') {
    ElMessage.error('文件夹名字不能为空')
    return
  }
  if (formInfo.value.dataRadio !== '1') {
    formInfo.value.pageurl = ''
  }

  if (!clickNode) {
    let name = {
      name: formInfo.value.filename,
      nameEN: formInfo.value.filenameEN,
      pageType: formInfo.value.dataRadio,
      pageHref: formInfo.value.pageurl,
    }
    if (formInfo.value.filename) {
      addDashboard(name).then(() => {
        emit('changeMenu')
        visible.value = false
      })
    } else {
      ElMessage.error('数据面版名字不能为空')
    }
  } else {
    let data = {
      DashboardID: clickNode.id,
      Name: formInfo.value.filename,
      nameEN: formInfo.value.filenameEN,
      pageHref: formInfo.value.pageurl,
    }
    updataDashboard(data).then(() => {
      emit('changeMenu')
      visible.value = false
    })
  }
}

const testurl = () => {
  errorurl.value =
    !formInfo.value.pageurl || (formInfo.value.pageurl && !formInfo.value.pageurl.includes('https://') && !formInfo.value.pageurl.includes('http://'))
  return errorurl.value
}

onMounted(() => {
  // 如果是新增页面
  if (!clickNode && !isFile) {
    formInfo.value.dataRadio = '0'
  }
  if (clickNode) {
    formInfo.value.filename = clickNode.name
    formInfo.value.filenameEN = clickNode.nameEN
    if (clickNode.isFile) {
    } else {
      if (clickNode.pageType == 1) {
        formInfo.value.dataRadio = '1'
        formInfo.value.pageurl = clickNode.url
      }
    }
  }
})
</script>

<style lang="scss" scoped>
.dialogfile {
  .el-input,
  .el-textarea {
    width: 400px;
  }
  .dialog-body {
    margin-bottom: 30px;
  }
  .errurltips {
    display: block;
    color: red;
    line-height: 24px;
    font-size: 12px;
  }
  .el-radio {
    width: 100%;
  }
}
</style>
