<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-con-box">
        <el-form :model="formData" ref="ruleFormRef" :rules="rules" label-width="156px" :inline="false" class="order-form" v-if="!isLoading">
          <el-form-item label="背景色" prop="bgColor">
            <el-tag v-if="formData.bgColor" type="info" size="large" style="height: 40px">{{ formData.bgColor }}</el-tag>
            <el-color-picker v-model="formData.bgColor" size="large" show-alpha />
          </el-form-item>
          <el-form-item prop="bgImage" label="背景图">
            <custom-upload
              :height="750"
              :width="750"
              :showStyWidth="200"
              :showStyHeight="200"
              :fixed="false"
              fieldKey="bgImage"
              v-model="formData"
              takeCare="请上传宽750PX；图片格式支持：PNG、JPG、JPEG；最大支持4M"
            ></custom-upload>
          </el-form-item>
          <el-form-item label="规则说明" prop="rule">
            <mc-editor v-model="formData.rule" :init="{ images_upload_url: config.upload }" style="width: 70%"></mc-editor>
          </el-form-item>
          <el-form-item label="模块配置" prop="moduleConfigs">
            <el-button type="primary" @click="moduleVisible = true" size="mini">+新增</el-button>
          </el-form-item>
          <el-form-item label="" v-if="formData.moduleConfigs?.length">
            <el-table :data="formData.moduleConfigs" style="width: 70%">
              <el-table-column type="index" label="编号" width="100" />
              <el-table-column prop="desc" label="说明" width="150" />
              <el-table-column prop="title" label="主标题" width="150" />
              <el-table-column prop="subTitle" label="副标题" width="150" />
              <el-table-column prop="openContents" label="打开内容" width="220">
                <template v-slot="scope">
                  <template v-for="(item, index) in scope.row.openContents">
                    <div v-if="item.responseType == 0">{{ index + 1 }}.无</div>
                    <div v-else-if="item.responseType == 4">{{ index + 1 }}.图片弹窗</div>
                    <div v-else>{{ index + 1 }}.{{ item.responseContent }}</div>
                  </template>
                </template>
              </el-table-column>
              <el-table-column width="150" label="展示顺序">
                <template v-slot="scope">
                  <el-button
                    circle
                    icon="ArrowUp"
                    :disabled="scope.$index == 0"
                    size="mini"
                    style="border-radius: 25%"
                    @click="swapArrayEle(formData.moduleConfigs, scope.$index, scope.$index - 1)"
                  ></el-button>
                  <el-button
                    circle
                    icon="ArrowDown"
                    :disabled="scope.$index == formData.moduleConfigs.length - 1"
                    size="mini"
                    style="border-radius: 25%"
                    @click="swapArrayEle(formData.moduleConfigs, scope.$index, scope.$index + 1)"
                  ></el-button>
                </template>
              </el-table-column>
              <el-table-column fixed="right" label="操作" width="140">
                <template v-slot="scope">
                  <el-button type="text" size="small" @click="dele(scope.$index, formData.moduleConfigs)">删除</el-button>
                  <el-button type="text" size="small" @click="edit(scope.row, scope.$index)">编辑</el-button>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>
          <div class="btm_lay">
            <el-form-item label="固底" prop="unVerifyIcon">
              <div>
                <div>未认证状态</div>
                <custom-upload
                  :height="750"
                  :width="750"
                  :showStyWidth="200"
                  :showStyHeight="200"
                  :fixed="false"
                  fieldKey="unVerifyIcon"
                  v-model="formData"
                  takeCare="请上传宽750PX；图片格式支持：PNG、JPG、JPEG；最大支持4M"
                ></custom-upload>
              </div>
            </el-form-item>
            <el-form-item label="" prop="verifiedIcon">
              <div>
                <div>已认证状态</div>
                <custom-upload
                  :height="750"
                  :width="750"
                  :showStyWidth="200"
                  :showStyHeight="200"
                  :fixed="false"
                  fieldKey="verifiedIcon"
                  v-model="formData"
                  takeCare="请上传宽750PX；图片格式支持：PNG、JPG、JPEG；最大支持4M"
                ></custom-upload>
              </div>
            </el-form-item>
          </div>
          <el-form-item label="">
            <el-button type="primary" @click="submitForm(ruleFormRef)" :loading="loadingSubmit" v-if="checkPermission('verifyConfigSave')">保存</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
    <el-dialog title="模块配置" v-model="moduleVisible" width="45%" @close="moduleClose">
      <el-form ref="moduleDataRef" :model="moduleData" :rules="moduleRules">
        <el-form-item label="说明" prop="desc" label-width="120px">
          <el-input v-model="moduleData.desc" style="width: 60%" placeholder="请输入说明内容" clearable></el-input>
        </el-form-item>
        <el-form-item label="主标题" prop="title" label-width="120px">
          <el-input v-model="moduleData.title" style="width: 60%" placeholder="请输入说明内容" clearable></el-input>
        </el-form-item>
        <el-form-item label="副标题" prop="subTitle" label-width="120px">
          <el-input v-model="moduleData.subTitle" style="width: 60%" placeholder="请输入说明内容" clearable></el-input>
        </el-form-item>
        <el-form-item label="模块配置" prop="openContents" label-width="120px">
          <el-button type="primary" @click="addContent" size="mini">+添加</el-button>
        </el-form-item>
        <el-form-item label="" v-if="moduleData.openContents?.length" label-width="120px">
          <template v-for="(item, index) in moduleData.openContents">
            <view class="module_lay" :class="item.isDeleted ? 'hide' : ''">
              <el-button type="danger" icon="Delete" text class="del_bt" @click="contentDel(index)">删除</el-button>
              <el-form-item label="展示图片：" prop="image" label-width="120px">
                <div style="display: flex">
                  <custom-upload
                    :height="750"
                    :width="750"
                    :showStyWidth="100"
                    :showStyHeight="100"
                    :fixed="false"
                    fieldKey="image"
                    v-model="moduleData.openContents[index]"
                  ></custom-upload>
                  <div style="height: 100px; width: 1px; background: #eee; margin: 0 20px"></div>
                  <span class="el-upload__tip" style="width: 300px">请上传宽750PX；图片格式支持：PNG、JPG、JPEG；最大支持4M</span>
                </div>
              </el-form-item>
              <el-form-item label="响应内容：" prop="funcId" label-width="120px" style="margin-top: 20px">
                <custom-system
                  ref="editSysRef"
                  :rType="moduleData.openContents[index].responseType"
                  :picUrl="moduleData.openContents[index].responseContent"
                  :sysId="moduleData.openContents[index].funcId"
                  v-model="moduleData.openContents[index].funcId"
                ></custom-system>
              </el-form-item>
            </view>
          </template>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="moduleClose">取消</el-button>
          <el-button type="primary" @click="moduleSubmit(moduleDataRef)">确定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>
<script lang="ts" setup>
import { ref } from 'vue'
import type { ElForm } from 'element-plus'
import { ElMessage } from 'element-plus'
import { useRoute, useRouter } from 'vue-router'
import customUpload from '@/components/customUpload/index.vue'
import customSystem from '@/components/custom-system/index.vue'
import { verifyConfigSave } from '@/api/student'
import { mcEditor } from 'mc_editor_v3'
import config from '@/utils/config'
import { UpdateSysfunctionRes } from '@/api/sysfunction.js'
const ruleFormRef = ref()
const moduleDataRef = ref()
const router = useRouter()
const route = useRoute()
const loadingSubmit = ref(false)
const moduleVisible = ref(false)
const isLoading = ref(true)
const moduleIndex = ref(0)
const editSysRef = ref<InstanceType<typeof customSystem> | null>(null)
const isEdit = ref(false)
const editList = ref([])

const rules = reactive({
  bgColor: [{ required: true, trigger: 'blur', message: '请添加背景色' }],
  bgImage: [{ required: true, trigger: 'blur', message: '请添加背景图' }],
  unVerifyIcon: [{ required: true, trigger: 'blur', message: '请添加图片' }],
  verifiedIcon: [{ required: true, trigger: 'blur', message: '请添加图片' }],
})

// const moduleRules = reactive({
//   openContents: [{ required: true, trigger: 'blur', message: '请选择响应类型' }],
// })
const formData: any = reactive({
  id: '',
  bgColor: '',
  bgImage: '',
  rule: '',
  moduleConfigs: [],
  unVerifyIcon: '',
  verifiedIcon: '',
  saveType: 1,
})

const moduleData = reactive({
  desc: '',
  sort: 0,
  subTitle: '',
  title: '',
  openContents: [],
})

const submitForm = async (ruleFormRef: any) => {
  console.log(formData)
  if (!ruleFormRef) return
  await ruleFormRef.validate(async (valid: any, fields: any) => {
    if (valid) {
      console.log('success!')
      console.log(editList.value)
      if (editList.value.length) {
        const res: any = await UpdateSysfunctionRes({ updateList: editList.value })
        if (!res.success) {
          ElMessage.error(res.err)
          return
        }
        submit()
        return
      }
      submit()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const swapArrayEle = (list: any, index1: any, index2: any) => {
  const temp = list[index1]
  list.splice(index1, 1, list[index2])
  list.splice(index2, 1, temp)
}

const dele = (index: any, list: any) => {
  list.splice(index, 1)
}
const edit = (row: any, index: any) => {
  moduleIndex.value = index
  Object.assign(moduleData, JSON.parse(JSON.stringify(row)))
  moduleVisible.value = true
  isEdit.value = true
  console.log(moduleData)
}
const contentDel = (index: any) => {
  moduleData.openContents[index].isDeleted = true
}
const moduleClose = () => {
  moduleVisible.value = false
  isEdit.value = false
  Object.assign(moduleData, {
    desc: '',
    sort: 0,
    subTitle: '',
    title: '',
    openContents: [],
  })
}
const moduleSubmit = async (moduleDataRef: any) => {
  if (!moduleDataRef) return
  await moduleDataRef.validate(async (valid: any, fields: any) => {
    if (valid) {
      console.log('success!')
      let isError = false
      const promises = moduleData.openContents.map(async (ele, index) => {
        if (ele.isDeleted) {
          return
        }
        if (!ele.image) {
          isError = true
          ElMessage.error('请选择展示图片')
          return
        }
        var sysData = !ele.isNew ? await editSysRef.value[index].getSysfunctionDataUrl() : await editSysRef.value[index].getSysfunctionData()
        console.log(sysData)
        if (sysData) {
          if (sysData.CmsType != 0) {
            switch (sysData.CmsType) {
              case 1:
                break
              case 2:
                if (!sysData.Url) {
                  isError = true
                  ElMessage.error('请输入自定义链接')
                  return
                }
                break
              case 3:
                let params = getUrlParams(sysData.Url)
                if (!params.appId) {
                  isError = true
                  ElMessage.error('请输入第三方小程序appid')
                  return
                }
                break
              case 4:
                if (!sysData.image) {
                  isError = true
                  ElMessage.error('请选择弹窗图片')
                  return
                }
                break
            }
            ele.funcUrl = sysData.Url
            ele.responseContent = sysData.CmsType == 4 ? sysData.image : sysData.ResDesc
          }
          ele.responseType = sysData.CmsType
          if (ele.isNew) {
            ele.funcId = sysData.SysId
          }

          if (!ele.isNew) {
            let editSysData = editSysRef.value[index].getData()
            let idx = editList.value.findIndex((f) => f.ID == editSysData.ID)
            idx < 0 ? editList.value.push(editSysData) : (editList.value[idx] = editSysData)
          }
          delete ele.isNew
          console.log(ele)
        }
      })
      await Promise.all(promises)
      if (isError) {
        return
      }
      let data = {
        ...moduleData,
        openContents: moduleData.openContents.filter((item: any) => !item.isDeleted),
      }
      if (!data.openContents.length) {
        ElMessage.error('请配置模块')
        return
      }
      isEdit.value ? Object.assign(formData.moduleConfigs[moduleIndex.value], data) : formData.moduleConfigs.push(data)
      console.log(formData)
      moduleClose()
    } else {
      console.log('error submit!', fields)
    }
  })
}
const getUrlParams = (url: any) => {
  let urlStr = url.split('?')[1]
  const urlSearchParams = new URLSearchParams(urlStr)
  const result = Object.fromEntries(urlSearchParams.entries())
  return result
}
const addContent = () => {
  moduleData.openContents.push({
    funcId: '',
    image: '',
    funcUrl: '',
    responseContent: '',
    responseType: 0,
    isNew: true,
  })
}

const submit = async () => {
  loadingSubmit.value = true
  formData.saveType = 1
  const res: any = await verifyConfigSave(formData)
  if (res.m == 1) {
    if (res.d.bizCode === 1) {
      ElMessage({
        message: '保存成功',
        type: 'success',
      })
    } else {
      ElMessage.error(res.d?.msg)
    }
  }
  loadingSubmit.value = false
}

const initData = (data: any) => {
  isLoading.value = false
  Object.assign(formData, data)
}

defineExpose({
  initData,
})
onMounted(() => {
  // 初始进入后加载数据
  // console.log(props.configData)
})
onActivated(() => {})
</script>
<style lang="scss" scoped>
.avatar-uploader .avatar {
  width: 178px;
  height: 178px;
  display: block;
}
.uploadtips {
  font-size: 13px;
  color: #909399;
}
:deep(.avatar-uploader .el-upload) {
  border: 1px dashed var(--el-border-color);
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
  transition: var(--el-transition-duration-fast);
}

:deep(.avatar-uploader .el-upload:hover) {
  border-color: var(--el-color-primary);
}

.el-icon.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 178px;
  height: 178px;
  text-align: center;
}
.btm_lay {
  display: flex;
  div {
    color: #909399;
  }
}
.module_lay {
  position: relative;
  background: #eee;
  padding: 10px 30px 10px 0;
  margin-bottom: 10px;
  border-radius: 8px;
  .del_bt {
    margin-left: 90%;
  }
  &.hide {
    display: none;
  }
}
</style>
