<template>
  <div class="app-container">
    <div class="mg-box">
      <PageHead :name="route.meta.title" />
      <div class="mg-con-box pd-t-20">
        <el-form ref="rform" label-width="170px" size="large" :model="form" :rules="rules">
          <el-form-item label="配置平台"> {{ MiniAppType[appType] }} </el-form-item>
          <el-form-item label="平台应用ID">{{ appId }} </el-form-item>
          <el-form-item label="隐私协议类型" prop="privacyType" style="margin-bottom: 0px">
            <el-radio-group v-model="form.privacyType" @change="agreeTypeHandle">
              <el-radio :label="1">微信官方模板</el-radio>
              <el-radio :label="2">补充文件</el-radio>
            </el-radio-group>
          </el-form-item>
          <div v-show="form.privacyType == 1" style="padding-left: 170px">
            <p class="field-tip field-li">下图为微信隐私协议样板</p>
            <p class="mg-t-5 field-tip field-li">将根据隐私字段配置内容，自动带入协议内容</p>
            <p class="mg-t-5 field-tip field-li">修改保存配置后，不会立即在现网版本的小程序生效，需要重新提交代码审核，且需要重新将代码发布上线才会生效</p>
            <img :src="AgreementImg" class="wd-700 mg-t-20" />
          </div>
          <div v-show="form.privacyType == 2" style="padding-left: 170px">
            <p class="field-tip field-li">可输入或上传txt文档</p>
            <p class="mg-t-5 field-tip field-li">上传文档格式为txt，大小不超过100kb</p>
          </div>
          <!-- <el-form-item label="隐私协议上传方式" prop="customPrivacyContext.customPrivacyType" style="margin-bottom: 0px" v-if="form.privacyType == 2">
            <el-radio-group v-model="form.customPrivacyContext.customPrivacyType" @change="typeChangeHandle">
              <el-radio :label="1">输入协议内容</el-radio>

              <el-radio :label="2">使用已有项目隐私协议</el-radio>
            </el-radio-group>
          </el-form-item> -->
          <el-form-item
            label="隐私协议上传"
            prop="customPrivacyContext.privacyContent"
            style="margin-bottom: 0px"
            v-if="form.customPrivacyContext.customPrivacyType == 1"
          >
            <el-upload
              :multiple="false"
              :show-file-list="false"
              :http-request="fileChangeHandle"
              class="upload-agreementfile mg-b-10 mg-t-15"
              :on-progress="progressHandle"
              :on-error="errorHandle"
              :on-success="successHandle"
            >
              <el-button size="default" type="primary">上传协议</el-button>
              <template #tip>
                <el-link type="primary" :href="ConfigUrl" target="_blank" class="go-config-btn mg-l-5">去复制已有项目隐私协议</el-link>
              </template>
            </el-upload>

            <el-input type="textarea" :rows="6" placeholder="请输入协议内容" v-model="form.customPrivacyContext.privacyContent" class="wd-600" clearable>
            </el-input>
          </el-form-item>

          <el-form-item label="" prop="shopagree" style="margin-bottom: 0px" v-if="form.customPrivacyContext.customPrivacyType == 2" class="goconfig-item">
            <template v-if="form.shopagree"><el-link type="primary" :href="ConfigUrl" target="_blank" class="go-config-btn">去配置查看</el-link> </template>
            <template v-else>
              <span style="color: #f56c6c" class="mg-r-10">尚未配置项目隐私协议</span>
              <el-link type="primary" :href="ConfigUrl" target="_blank" class="go-config-btn">去配置</el-link>
              <span style="color: #666">后再来保存即可</span>
            </template>
          </el-form-item>
          <el-form-item class="mg-t-30">
            <el-button type="primary" @click="saveHandle">保存</el-button>
            <el-button plain @click="router.go(-1)">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>
<script lang="ts">
import { defineComponent, reactive, onMounted, ref } from 'vue'
import { useRouter, useRoute, LocationQueryValue } from 'vue-router'
import { useStore } from 'vuex'
import { ElMessage } from 'element-plus'
import { uploadImg } from '@/utils/img'
import { EleFileInfo } from '@/typedec/liteapp'
import { savePrivacyAgreement, getPrivacySetting, getPrivacyAgreementContent, getMallUserAgreement } from '@/api/liteapp'
import { PrivacyType, ConcatOptions, MiniAppType, mSysfunction, to } from '@/utils/common'
import _ from 'lodash'
import PageHead from '@/components/PageHead/index.vue'
const AgreementImg = require('@/assets/agreement.png')

export default defineComponent({
  components: {
    PageHead,
  },
  setup() {
    const store = useStore()
    const route = useRoute()
    const router = useRouter()

    let mallId: number = store.getters.mallId
    let appId: string | LocationQueryValue[] = route.query.appId || ''
    let appType = Number(route.query.miniAppType)
    let miniAppId = Number(route.query.miniAppId)

    let hostname = `https://${location.hostname}`
    let ConfigUrl = `${hostname}/Agreement/UserAgreementConfig?mallID=${mallId}&groupID=4`

    let form = reactive({
      id: '',
      privacyType: 0,
      customPrivacyContext: {
        customPrivacyType: 0,
        privacyContent: '',
      },
      shopagree: '',
    })

    let rules = reactive({
      privacyType: [{ required: true, message: '请选择隐私协议类型', trigger: 'blur' }],
      'customPrivacyContext.customPrivacyType': [{ required: true, message: '请选择隐私协议上传方式', trigger: 'blur' }],
      'customPrivacyContext.privacyContent': [{ required: true, message: '请输入协议内容', trigger: 'blur' }],
      file: [{ required: true, message: '请上传协议文件', trigger: 'blur' }],
      shopagree: [{ required: true, message: '请配置项目隐私协议', trigger: 'blur' }],
    })

    let rform = ref(null)

    let agreeTypeHandle = (val: number) => {
      ;(rform as any).value.clearValidate('privacyType')
      ;(rform as any).value.clearValidate('customPrivacyContext.privacyContent')

      // form.customPrivacyContext.customPrivacyType = 0
      form.customPrivacyContext.customPrivacyType = val == 2 ? 1 : 0
    }
    let getAgreement = async () => {
      let mallres: any = await getMallUserAgreement({ mallId })
      let d = mallres?.d || { isOpenUserAgreement: false, userAgreementContent: '' }
      let { userAgreementContent } = d
      form.shopagree = userAgreementContent
    }
    let typeChangeHandle = async (val: number) => {
      let { shopagree } = form
      if (val == mSysfunction.customPrivacyType && !shopagree) {
        getAgreement()
      }
    }

    let saveHandle = async () => {
      let { id, privacyType, shopagree } = form

      if (!shopagree) {
        getAgreement()
      }

      ;(rform as any).value.validate(async (valid: boolean) => {
        if (!valid) {
          return
        }

        let { customPrivacyType, privacyContent } = form.customPrivacyContext

        //如果使用的是已有项目隐私协议
        if (customPrivacyType == mSysfunction.customPrivacyType) {
          privacyContent = form.shopagree
        }

        let data = { id, mallId, appId, miniAppId, miniAppType: appType, privacyType, customPrivacyType, privacyContent }

        let res: any = await savePrivacyAgreement(data)
        let m = res.m
        if (m == 1) {
          ElMessage({
            type: 'success',
            message: '保存成功!',
            offset: 200,
            onClose: () => {
              router.push({
                name: 'LiteappIndex',
                query: { mallID: store.getters.mallId },
              })
            },
          })
        }
      })
    }

    let fileChangeHandle = async (data: EleFileInfo) => {
      if (data.status != 'ready') return
      let [err, res] = await to(uploadImg(data.raw, { unit: 'kb', size: 100, isValid: true }))
      if (err) {
        ElMessage({
          type: 'error',
          message: err,
        })
        return
      }
      let fileUrl = res.fullPath
      let result: any = await getPrivacyAgreementContent({ fileUrl })
      form.customPrivacyContext.privacyContent = result?.d?.privacyAgreementContent || ''
    }
    let fileRemoveHandle = () => {}

    let getPrivacy = async () => {
      if (!mallId) {
        return
      }
      let data = { mallId, appId, miniAppType: appType }
      let res: any = await getPrivacySetting(data)
      let d = res?.d || {}
      let privacyType = d.privacyType
      let customPrivacyContext = d.customPrivacyContext || { customPrivacyType: 0, privacyContent: '' }
      let { customPrivacyType, privacyContent } = customPrivacyContext
      form.id = d.id
      form.privacyType = privacyType
      form.customPrivacyContext = customPrivacyContext

      //如果使用的是已有项目隐私协议
      if (customPrivacyType == mSysfunction.customPrivacyType) {
        form.customPrivacyContext.privacyContent = ''
        form.shopagree = privacyContent
      }
    }

    let progressHandle = (v: any) => {}
    let errorHandle = (v: any) => {}
    let successHandle = async (r: any, data: any, filelist: any) => {
      let [err, res] = await to(uploadImg(data.raw, { unit: 'kb', size: 100, isValid: true }))
      if (err) {
        ElMessage({
          type: 'error',
          message: err,
        })
        return
      }
      let fileUrl = res.fullPath
      let result: any = await getPrivacyAgreementContent({ fileUrl })
      form.customPrivacyContext.privacyContent = result?.d?.privacyAgreementContent || ''
    }

    onMounted(() => {
      getPrivacy()
    })
    return {
      appId,
      appType,
      form,
      rules,
      ConcatOptions,
      AgreementImg,
      agreeTypeHandle,
      saveHandle,
      rform,
      route,
      router,
      fileChangeHandle,
      fileRemoveHandle,
      ConfigUrl,
      PrivacyType,
      MiniAppType,
      typeChangeHandle,
      progressHandle,
      errorHandle,
      successHandle,
    }
  },
})
</script>
<style lang="scss" scoped>
.field-container {
  display: flex;
}
.field-tip {
  color: #909294;
  line-height: normal;
}
.field-label {
  display: inline-block;
}
.go-config-btn {
  vertical-align: inherit;
}
:deep(.goconfig-item) {
  .el-form-item__content {
    line-height: normal;
  }
}

:deep(.field-item) {
  .el-form-item__error {
    margin-left: 95px;
  }
}

:deep(.upload-agreementfile) {
  display: block;
  line-height: normal;
  width: 100%;
  .el-upload {
    //display: block;
    width: 85px;
  }
}
:deep(.el-upload-list--text) {
  .el-upload-list__item {
    display: inline-block;
  }
}
</style>
