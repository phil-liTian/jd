<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box" v-if="isShow">
        <div class="mg-edit-box wd-1000">
          <el-form ref="dataForm" :model="form" label-width="160px" size="large">
            <el-form-item label="通知人姓名:" prop="NoticeUserName" :rules="{ required: true, message: '请输入通知人姓名', trigger: 'blur' }">
              <el-input v-model="form.NoticeUserName" placeholder="请输入通知人姓名" style="width: 60%"></el-input>
            </el-form-item>
            <el-form-item label="接收邮箱:" prop="NoticeUserEmail" :rules="{ required: true, message: '请输入接收邮箱', trigger: 'blur' }">
              <el-input v-model="form.NoticeUserEmail" placeholder="请输入接收邮箱" style="width: 60%"></el-input>
            </el-form-item>
            <el-form-item label="商场选择:" prop="NoticeMalls" :rules="{ required: true, message: '请选择商场', trigger: 'blur' }">
              <el-link type="primary" @click.prevent="selectMall">已选择{{ form.NoticeMalls.length }}家商场，请选择</el-link>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click.prevent="onSubmit">保 存</el-button>
              <el-button @click="$router.back()">返 回</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
            <select-mall
      @OK="doSelectMall"
      :visible="showSelectMall"
      @Close="closeSelectMall"
      :selectMall="form.NoticeMalls"
      v-if="showSelectMall"
    ></select-mall>
  </div>
</template>



<script lang="ts">
import { updateBalanceNotice, getBalanceNotice, getAllGroupMallList } from '@/api/balanceNotice'
import { useStore } from 'vuex'
import { useRouter, useRoute } from 'vue-router'
import { defineComponent, ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Search, Edit, Plus } from '@element-plus/icons-vue'
import selectMall from '@/components/selectMall/index.vue'
export default defineComponent({
  components: { selectMall },
  setup() {
    const router = useRouter()
    const route = useRoute()
    let dataForm = ref(null)
    let form: any = ref({
      id: '',
      NoticeMalls: [],
      NoticeUserEmail: '',
      NoticeUserName: '',
    })
    let selectLoading = ref(false)
      let isShow = ref(false)
    let showSelectMall=ref(false)
    onMounted(async () => {
      if (route.query.id && route.query.id != '0') {
        // 编辑
        let ret: any = await getBalanceNotice({ id: route.query.id })
        form.value = ret.d.data
      }
      isShow.value = true
    })

    let onSubmit = async () => {
      ;(dataForm as any).value.validate(async (valid: boolean) => {
        if (valid) {
          let res: any = await updateBalanceNotice(form.value)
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
    let selectMall = async () => {
         showSelectMall.value=true
      }
      let doSelectMall = (malls: any) => { 
          let formDetail = form.value
          formDetail.NoticeMalls=[...malls]
          form.value=formDetail
          showSelectMall.value = false
      }
      let closeSelectMall = () => { 
        showSelectMall.value=false
      }
    return {
      Plus,
      form,
      selectLoading,
      dataForm,
      onSubmit,
      isShow,
        selectMall,
        showSelectMall,doSelectMall,closeSelectMall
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
