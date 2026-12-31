<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box wd-800">
        <el-form ref="ruleFormRef" label-width="170px" size="large" :model="form" :rules="rules">
          <el-form-item label="集团ID" prop="id" v-if="form.id">
            <el-input v-model="form.id" disabled class="wd-400"></el-input>
          </el-form-item>
          <el-form-item label="集团名称" prop="name">
            <el-input v-model="form.name" placeholder="请输入集团名称" maxlength="12" clearable class="wd-400"></el-input>
          </el-form-item>
          <el-form-item label="简介" prop="desc">
            <el-input v-model="form.desc" placeholder="简要描述集团基本信息，不可超过50个汉字" maxlength="50" type="textarea" class="wd-400"></el-input>
          </el-form-item>

          <el-form-item class="mg-t-30">
            <el-button type="primary" @click="saveHandle(ruleFormRef)" :loading="saveLoading">保存</el-button>
            <el-button plain @click="back()">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script lang="ts">
import { reactive, ref, toRefs, onMounted } from 'vue'
import { addGroup, getGroupById, editGroup } from '@/api/group'
import { ElMessage } from 'element-plus'
import { useRouter, useRoute } from 'vue-router'

export default {
  name: 'groupDetail',
  setup(): any {
    const ruleFormRef = ref()
    const router = useRouter()
    const route = useRoute()

    const state = reactive({
      form: {
        name: '',
        id: '',
        desc: '',
      },
      rules: {
        name: [{ required: true, message: '请输入集团名称', trigger: 'blur' }],
      },
      saveLoading: false,
    })

    const saveHandle = (formEl: any) => {
      formEl.validate(async (val: boolean) => {
        if (val) {
          if (state.form.id) {
            edit()
          } else {
            add()
          }
        }
      })
    }

    const add = async () => {
      state.saveLoading = true
      const res: any = await addGroup({
        name: state.form.name,
        ogDesc: state.form.desc,
      })
      state.saveLoading = false
      if (res.m === 1 && res.d.bizCode === 1) {
        ElMessage.success('新增成功')
        setTimeout(() => {
          router.push('/a/base/group')
        }, 500)
      } else {
        ElMessage.error(res.d.msg)
      }
    }

    const edit = async () => {
      state.saveLoading = true
      const res: any = await editGroup({
        id: state.form.id,
        name: state.form.name,
        ogDesc: state.form.desc,
      })
      state.saveLoading = false
      if (res.m === 1 && res.d.bizCode === 1) {
        ElMessage.success('修改成功')
        setTimeout(() => {
          router.push('/a/base/group')
        }, 500)
      } else {
        ElMessage.error(res.d.msg)
      }
    }

    const getMessage = async (id: any) => {
      const res: any = await getGroupById({ id: id })
      if (res.m === 1 && res.d.bizCode === 1) {
        state.form.id = res.d.data.id
        state.form.name = res.d.data.name
        state.form.desc = res.d.data.ogDesc
      }
    }

    const back = () => {
      router.go(-1)
    }

    onMounted(() => {
      if (route.query.id) {
        getMessage(route.query.id)
      }
    })

    return {
      ruleFormRef,
      ...toRefs(state),
      saveHandle,
      back,
    }
  },
}
</script>
