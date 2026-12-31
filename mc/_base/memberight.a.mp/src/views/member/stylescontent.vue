<template>
  <div class="styles-content">
    <el-form ref="form" label-width="170px" :inline="false" size="normal">
      <div class="flex-box" v-show="step === 1">
        <div class="sc-box">
          <div class="sc-b-top">
            <el-radio v-model="styleType" label="1" size="large">样式1</el-radio>
          </div>
          <div class="sc-b-main">
            <img src="@/assets/u507.png" width="320" alt="" />
          </div>
        </div>
        <div class="sc-box">
          <div class="sc-b-top">
            <el-radio v-model="styleType" label="2" size="large">样式2</el-radio>
          </div>
          <div class="sc-b-main">
            <img src="@/assets/u509.png" width="320" alt="" />
          </div>
        </div>
      </div>
      <div class="flex-box" v-show="step === 2">
        <div class="sc-box" v-show="styleType === '1'">
          <div class="sc-b-img">
            <img src="@/assets/bg1.png" width="335" height="667" alt="" />
            <div class="sc-b-i" :style="{ 'background-image': `url(${style1.imageUrl})`, 'background-color': style1.color }">
              <img src="@/assets/bg3.png" width="300" alt="" />
            </div>
          </div>
        </div>
        <div class="sc-box" v-show="styleType === '2'">
          <div class="sc-b-img">
            <img src="@/assets/bg1.png" width="335" height="667" alt="" />
            <div class="sc-b-i" :style="{ 'background-image': `url(${style2.imageUrl})`, 'background-color': style2.color }">
              <img src="@/assets/bg2.png" width="300" height="513" alt="" />
            </div>
          </div>
        </div>
        <div class="sc-box" v-show="styleType === '1'">
          <el-form-item label="背景图片">
            <div style="width: 100%">
              <el-upload class="avatar-uploader" action="#" :show-file-list="false" :http-request="handleIconSuccess">
                <img v-if="style1.imageUrl" :src="style1.imageUrl" class="avatar" />
                <el-icon v-else class="avatar-uploader-icon"><Plus /></el-icon>
                <el-icon v-if="style1.imageUrl" class="avatar-uploader-icon delete-icon" color="#409eff" @click.stop="deleteImage"><Delete /></el-icon>
              </el-upload>
            </div>
            <p class="tips">请上传宽750PX，大小在4MB以内的图片。</p>
            <p class="tips">建议尺750PX*406PX。支持png/jpg/jpeg/gif格式。</p>
          </el-form-item>
          <el-form-item label="背景颜色">
            <div style="width: 100%">
              <el-color-picker v-model="style1.color" />
            </div>
            <p class="tips">清除颜色值将跟随系统配色方案</p>
          </el-form-item>
        </div>
        <div class="sc-box" v-show="styleType === '2'">
          <el-form-item label="背景图片">
            <div style="width: 100%">
              <el-upload class="avatar-uploader" action="#" :show-file-list="false" :http-request="handleIconSuccess">
                <img v-if="style2.imageUrl" :src="style2.imageUrl" class="avatar" />
                <el-icon v-else class="avatar-uploader-icon"><Plus /></el-icon>
                <el-icon v-if="style2.imageUrl" class="avatar-uploader-icon delete-icon" color="#409eff" @click.stop="deleteImage"><Delete /></el-icon>
              </el-upload>
            </div>
            <p class="tips">请上传宽750PX，大小在4MB以内的图片。</p>
            <p class="tips">建议尺750PX*406PX。支持png/jpg/jpeg/gif格式。</p>
          </el-form-item>
          <el-form-item label="背景颜色">
            <div style="width: 100%">
              <el-color-picker v-model="style2.color" />
            </div>
            <p class="tips">清除颜色值将跟随系统配色方案</p>
          </el-form-item>
        </div>
      </div>
    </el-form>
    <div class="btn-box">
      <el-button type="primary" size="default" @click="next" v-show="step === 1" :disabled="!checkPermission('MemberPrivilegeStyleEdit', 5)">下一步</el-button>
      <el-button type="primary" size="default" @click="save" :loading="loading" v-show="step === 2" :disabled="!checkPermission('MemberPrivilegeStyleEdit', 5)"
        >保存</el-button
      >
      <el-button type="default" size="default" @click="last" v-show="step === 2">返回</el-button>
      <el-button type="default" size="default" @click="back" v-show="step === 2" :disabled="!checkPermission('MemberPrivilegeStyleEdit', 5)"
        >恢复默认</el-button
      >
    </div>
  </div>
</template>

<script lang="ts">
import { reactive, toRefs, onMounted, watch } from 'vue'
import { uploadSuccess, formatImgUrl } from '@/utils/index'
import { Plus, Delete } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { getPrivilegeStyles, savePrivilegeStyles } from '@/api/member'
import { useStore } from 'vuex'

export default {
  name: 'stylescontent',
  components: {
    Plus,
    Delete,
  },
  setup() {
    const mallId: number = useStore().getters.mallId
    const env = `${process.env.VUE_APP_LOCAL}`.includes('-t')
    const img1 = env ? 'sp_mall/77/22/y4/6e-06e4-4d0a-8017-49d0f1176aa3.png' : 'sp_mall/76/29/ya/ff-e6d2-4352-9633-ce3bf4e46bf0.png'
    const img2 = env ? 'sp_mall/77/28/yd/c1-2315-4ede-9029-1e5990e91975.png' : 'sp_mall/74/23/y8/98-18d0-4090-a084-a702c266e10e.png'

    const state: any = reactive({
      styleType: '1',
      step: 1,
      imageUrl: '',
      color: '#f5f5f5',
      bgurl: '',
      id: null,
      loading: false,
      style1: {
        imageUrl: formatImgUrl(img1, 180, 180),
        color: '#f5f5f5',
        bgurl: img1,
      },
      style2: {
        imageUrl: formatImgUrl(img2, 180, 180),
        color: '#f5f5f5',
        bgurl: img2,
      },
    })

    const next = () => {
      state.step += 1
    }

    const last = () => {
      state.step--
    }

    const save = async () => {
      state.loading = true
      let color, bgurl
      if (state.styleType === '1') {
        color = state.style1.color
        bgurl = state.style1.bgurl
      } else {
        color = state.style2.color
        bgurl = state.style2.bgurl
      }
      const res: any = await savePrivilegeStyles({
        bgColor: color,
        bgImageUrl: bgurl,
        mallId: mallId,
        id: state.id,
        styleType: state.styleType,
      })
      state.loading = false
      if (res.m === 1) {
        ElMessage.success('保存成功')
        last()
      }
    }

    const handleIconSuccess = async (obj: any) => {
      uploadSuccess(obj, { width: 750, size: 4 })
        .then((res) => {
          const prev = formatImgUrl(res.path, 180, 180)
          if (state.styleType === '1') {
            state.style1.imageUrl = `${prev}`
            state.style1.bgurl = res.path
          } else {
            state.style2.imageUrl = `${prev}`
            state.style2.bgurl = res.path
          }
        })
        .catch((res) => {
          ElMessage.error(res)
        })
    }

    const deleteImage = () => {
      if (state.styleType === '1') {
        state.style1.imageUrl = ''
        state.style1.bgurl = ''
      } else {
        state.style2.imageUrl = ''
        state.style2.bgurl = ''
      }
    }

    const getData = async () => {
      const res: any = await getPrivilegeStyles({ mallId: mallId })
      // console.log(res)
      if (res.m === 1 && res.d.data) {
        state.color = res.d.data.bgColor
        state.bgurl = res.d.data.bgImageUrl
        state.styleType = String(res.d.data.styleType)
        const prev = formatImgUrl(res.d.data.bgImageUrl, 180, 180)
        state.imageUrl = `${prev}`
        const { imageUrl, color, bgurl } = state
        state[`style${res.d.data.styleType}`] = {
          imageUrl,
          color,
          bgurl,
        }
      }
    }

    const back = () => {
      if (state.styleType === '1') {
        state.style1.imageUrl = formatImgUrl(img1, 180, 180)
        state.style1.bgurl = img1
        state.imageUrl = formatImgUrl(img1, 180, 180)
        state.bgurl = img1
      } else {
        state.style2.imageUrl = formatImgUrl(img2, 180, 180)
        state.style2.bgurl = img2
        state.imageUrl = formatImgUrl(img2, 180, 180)
        state.bgurl = img2
      }
    }

    onMounted(() => {
      getData()
    })

    return {
      ...toRefs(state),
      next,
      last,
      save,
      handleIconSuccess,
      deleteImage,
      back,
    }
  },
}
</script>

<style lang="scss">
.styles-content {
  padding: 20px 40px;
  position: relative;
  .flex-box {
    display: flex;
  }
  .sc-box {
    width: 400px;
    text-align: center;
  }
  .btn-box {
    width: 800px;
    text-align: center;
    margin-top: 40px;
  }
  .sc-b-img {
    position: relative;
  }
  .sc-b-i {
    position: absolute;
    z-index: 1;
    top: 50px;
    left: 50px;
    background-repeat: no-repeat;
    background-size: 100%;
    height: 250px;
  }
}
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
  width: 180px;
  height: 180px;
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
  .delete-icon {
    opacity: 1;
  }
}
.delete-icon {
  position: absolute;
  z-index: 1;
  top: 0;
  left: 0;
  opacity: 0;
  color: #409eff;
}
.el-icon.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 178px;
  height: 178px;
  text-align: center;
  &.delete-icon {
    color: #409eff;
  }
}
.tips {
  color: #ccc;
  line-height: 18px;
  margin: 2px 0;
  font-size: 12px;
  text-align: left;
}
</style>
