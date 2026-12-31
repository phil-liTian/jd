<template>
    <div class="app-container">
      <div class="mg-box">
        <div class="mg-tit-bar">
          <h1>{{ $route.meta.title }}</h1>
        </div>
        <div class="mg-con-box" v-if="isShow">
          <div class="mg-edit-box wd-1000">
            <el-form ref="dataForm" :model="form" label-width="160px" size="large">
              <el-form-item label="项目:" prop="MallID" :rules="{ required: true, message: '请选择项目', trigger: 'blur' }">
                <el-select
                  v-model="form.MallID"
                  filterable
                  reserve-keyword
                  clearable
                  placeholder="请输入关键词"
                  style="width: 60%"
                >
                  <el-option v-for="item in mallList" :key="item.MallID" :label="'[' + item.MallID + ']' + item.MallName" :value="item.MallID"> </el-option>
                </el-select>
              </el-form-item>
              <el-form-item label="所属:" prop="Owner" :rules="{ required: true, message: '请选择所属', trigger: 'blur' }">
                <el-select style="width: 60%" v-model="form.Owner" clearable placeholder="请选择所属">
                  <el-option :value="item.Key" :label="item.Value" v-for="(item, index) in enumDataDict.Owner" :key="index"></el-option>
                </el-select>
              </el-form-item>
              <el-form-item label="供应商:" prop="Supplier" :rules="{ required: true, message: '请输入供应商', trigger: 'blur' }">
                <el-select
                  v-model="form.Supplier"
                  filterable
                  reserve-keyword
                  clearable
                  placeholder="请输入供应商"
                  style="width: 60%"
                >
                  <el-option v-for="item in supplierList" :key="item" :label="item" :value="item"> </el-option>
                </el-select>
              </el-form-item>
              <el-form-item label="企业ID:" prop="CompanyID" :rules="{ required: true, message: '请输入企业ID', trigger: 'blur' }" v-if="(form.Supplier == '玖伍二七' || form.Supplier == '联麓'|| form.Supplier == '壹通道')">
                <el-input v-model="form.CompanyID" placeholder="请输入企业ID" style="width: 60%"></el-input>
              </el-form-item>
              <el-form-item label="账号:" prop="Supplier" :rules="{ required: true, message: '请输入账号', trigger: 'blur' }" v-if="(form.Supplier != '京东短信云')">
                <el-input v-model="form.UserId" placeholder="请输入账号" style="width: 60%"></el-input>
              </el-form-item>
              <el-form-item label="密码:" prop="Password" :rules="{ required: true, message: '请输入密码', trigger: 'blur' }" v-if="(form.Supplier != '京东短信云')">
                <el-input v-model="form.Password" placeholder="请输入密码" style="width: 60%"></el-input>
              </el-form-item>
              <el-form-item label="短信类型:" prop="SmsType" :rules="{ required: true, message: '请选择短信类型', trigger: 'blur' }">
                <el-select style="width: 60%" v-model="form.SmsType" clearable placeholder="请选择短信类型">
                  <el-option :value="item.Key" :label="item.Value" v-for="(item, index) in enumDataDict.SmsType" :key="index"></el-option>
                </el-select>
              </el-form-item>
              <el-form-item label="发送类型:" prop="SmsSendType" :rules="{ required: true, message: '请选择发送类型', trigger: 'blur' }">
                <el-select style="width: 60%" v-model="form.SmsSendType" clearable placeholder="请选择发送类型">
                  <el-option :value="item.Key" :label="item.Value" v-for="(item, index) in enumDataDict.SmsSendTypeEnum" :key="index"></el-option>
                </el-select>
              </el-form-item>
              <el-form-item label="签名:" prop="Sign" :rules="{ required: true, message: '请输入签名', trigger: 'blur' }" v-if="(form.Supplier != '京东短信云'||(form.Supplier == '京东短信云'&&form.SmsSendType==4))">
                <el-input v-model="form.Sign" placeholder="签名(直接填文本,不需要加括号)" style="width: 60%"></el-input>
              </el-form-item>
              <el-form-item>
                <el-button type="primary" @click.prevent="onSubmit">保 存</el-button>
                <el-button @click="$router.back()">返 回</el-button>
              </el-form-item>
            </el-form>
          </div>
        </div>
      </div>
    </div>
  </template>
    
  
  <script lang="ts">
  import {updateShortcutSmsSetting } from '@/api/smsSetting'
  import { getEnumDataDict,getAllMallListV2 } from '@/api/common'
  import { useStore } from 'vuex'
  import { useRouter, useRoute } from 'vue-router'
  import { defineComponent, ref, reactive, onMounted } from 'vue'
  import { ElMessage, ElMessageBox } from 'element-plus'
  import { Search, Edit, Plus } from '@element-plus/icons-vue'
  
  export default defineComponent({
    setup() {
      const store = useStore()
      const router = useRouter()
      const route = useRoute()
      let dataForm = ref(null)
      let mallList: any = ref([])
      let supplierList:any=ref([
        "优讯通",
        "创蓝",
        "东方易信",
        "D平台",
        "京东短信云",
        "壹通道"
      ])
      let form: any = ref({
        id: '',
        MallID: '',
        SmsNonstandard: {},
        Owner:''
      })
      let type: any = ref(0)
      let selectLoading = ref(false)
      let smsNonstandardArgsDialog = ref(false)
      let enumDataDict: any = ref({})
      let getMallList = async () => {
        let res: any = await getAllMallListV2()
        if (res.d) mallList.value = res.d
      }
      let isShow=ref(false)
      onMounted(async () => {
        getEnumDict()
        getMallList()
        isShow.value=true
      })
  
      let onSubmit = async () => {
        ;(dataForm as any).value.validate(async (valid: boolean) => {
          if (valid) {
            mallList.value.some((item: any) => {
              if (item.MallID == form.value.MallID) {
                form.value.MallName = item.MallName
                return true
              } else {
                return false
              }
            })
            let res: any = await updateShortcutSmsSetting(form.value)
            debugger
            if (res.m == 1 && res.d.bizCode == 1) {
              ElMessage({
                message: '保存成功',
                type: 'success',
                onClose: () => {
                  router.back()
                },
                duration: 700,
              })
            } else {
              ElMessage({
                message: res.d.msg,
                type: 'error',
                duration: 700,
              })
            }
          }
        })
      }
      let getEnumDict = async () => {
        let response: any = await getEnumDataDict(reactive({ ClassName: 'SmsSendTypeEnum,Owner,SmsType,SmsState,SMSInterfaceType' }))
        if (response.m == 1 && response.d && response.d.data) {
          enumDataDict.value = { ...response.d.data }
        }
      }
  
      return {
        mallList,
        form,
        selectLoading,
        dataForm,
        onSubmit,
        enumDataDict,
        smsNonstandardArgsDialog,
        isShow,
        supplierList
      }
    },
  })
  </script>
  <style>
  .custom-prompt {
    display: block;
    width: 100%;
    color: #909399;
    font-size: 13px;
    line-height: 14px;
  }
  .avatar-uploader .el-upload {
    border: 1px dashed var(--el-border-color);
    border-radius: 6px;
    cursor: pointer;
    position: relative;
    overflow: hidden;
    transition: var(--el-transition-duration-fast);
  }
  
  .avatar-uploader .el-upload:hover {
    border-color: var(--el-color-primary);
  }
  
  .el-icon.avatar-uploader-icon {
    font-size: 28px;
    color: #8c939d;
    width: 178px;
    height: 178px;
    text-align: center;
  }
  .avatar-uploader .avatar {
    width: 178px;
    height: 178px;
    display: block;
  }
  </style>