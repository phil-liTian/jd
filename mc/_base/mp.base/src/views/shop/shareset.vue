<template>
  <div class="mg-con-box wd-800">
    <el-form ref="rform" label-width="170px" size="large" :model="form" :rules="rules">
      <el-form-item label="显示图片 " prop="photo">
        <div class="project-logo-item">
          <mcCropper @submit="uploadLogoHandle" :options="logooptions" :key="uploadlogkey" />
        </div>
      </el-form-item>
      <el-form-item label="转发标题 " prop="title">
        <el-input v-model="form.title" clearable placeholder="请输入转发标题" class="wd-400"></el-input>
      </el-form-item>
      <el-form-item label="转发内容" prop="content">
        <el-input v-model="form.content" :autosize="{ minRows: 4, maxRows: 6 }" type="textarea" placeholder="请输入" class="wd-400" />
      </el-form-item>
      <el-form-item class="mg-t-30">
        <el-button type="primary" @click="saveHandle">保存</el-button>
        <el-button plain @click="router.go(-1)">取消</el-button>
      </el-form-item>
    </el-form>
  </div>
</template>
<script lang="ts">
import { defineComponent, reactive, onMounted, ref, toRefs } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { mcCropper } from 'mc_cropper_v3'
import { parseFilePath } from '@/utils/index'

import _ from 'lodash'
import { saveShare, getShare } from '@/api/shop'

export default defineComponent({
  components: {
    mcCropper,
  },
  setup() {
    const route = useRoute()
    const router = useRouter()

    let shopId = route.query.id || ''

    let shopshare = reactive({
      form: {
        shopId,
        photo: '',
        title: '',
        content: '',
      },
    })

    let rules = reactive({
      photo: [{ required: true, message: '请上传图片', trigger: 'blur' }],
      title: [{ required: true, message: '请输入转发标题', trigger: 'blur' }],
      content: [{ required: true, message: '请输入转发内容', trigger: 'blur' }],
    })

    let logooptions = reactive({
      //上传图片展示的样式
      uploadType: 'topBottom',
      //是否固定图片尺寸(固定图片尺寸后就会按比例裁剪，否则就自由裁剪)
      fixed: true,
      //说明
      maxSize: 4,
      content: '请上传 300PX*300PX，大小在 4MB 以内的图片。仅支持png/jpg/jpeg/gif格式。',
      // autoCrop: true,

      canMoveBox: true,
      autoCropWidth: 300,
      autoCropHeight: 300,
      initImgUrl: '',
    })
    let uploadlogkey = ref(Date.now())
    let uploadLogoHandle = (res: any) => {
      debugger
      logooptions.initImgUrl = res.fullPath
      shopshare.form.photo = res.filePath
      uploadlogkey.value = Date.now()
    }

    const rform = ref(null)
    const saveHandle = () => {
      ;(rform as any).value.validate(async (rvalid: boolean) => {
        if (!rvalid) {
          return
        }
        let res: any = await saveShare(shopshare.form)

        if (res.m != 1) {
          return
        }
        let { bizCode, msg } = res?.d
        if (bizCode == 1) {
          ElMessage.success({
            message: '保存成功',
            type: 'success',
            duration: 1500,
            onClose: () => {},
          })
        } else {
          ElMessage({
            message: msg,
            type: 'error',
            duration: 1500,
          })
        }
      })
    }

    //获取分享配置
    let getShareHandle = async () => {
      if (!shopId) {
        return
      }
      let res: any = await getShare({ shopId })
      if (res.m == 1) {
        let data = res?.d?.data || {}
        let { photo } = data
        logooptions.initImgUrl = parseFilePath(photo).prev
        shopshare.form = { ...data, shopId }
        uploadlogkey.value = Date.now()
      }
    }

    onMounted(async () => {
      getShareHandle()
    })

    return {
      router,
      logooptions,
      uploadlogkey,
      uploadLogoHandle,
      rform,
      rules,
      saveHandle,
      ...toRefs(shopshare),
    }
  },
})
</script>
<style lang="scss" scoped>
:deep(.activity-uploader) {
  line-height: normal;
  .el-upload {
    border: 1px dashed #d9d9d9;
    border-radius: 6px;
    cursor: pointer;
    position: relative;
    overflow: hidden;
    &:hover {
      border-color: #409eff;
    }
    .el-icon.avatar-uploader-icon {
      font-size: 28px;
      color: #8c939d;
      width: 150px;
      height: 150px;
      line-height: 150px;
      text-align: center;
    }
  }
  .el-upload__tip {
    color: #c8c9cc;
  }
  .avatar {
    width: 150px;
    height: 150px;
    display: block;
  }
}
</style>
