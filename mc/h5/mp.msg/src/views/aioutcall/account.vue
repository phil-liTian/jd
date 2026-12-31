<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box wd-1000">
          <el-form ref="formRef" :model="form" :rules="rules" label-width="230px" size="large">
            <el-form-item label="开通商场" prop="mallId">
              <el-select style="width: 100%" v-model="form.mallId" filterable clearable placeholder="请选择商场">
                <el-option v-for="item in malls" :value="item.id" :label="`[${item.id}]${item.name}`" :key="item.id"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="言犀账号ID" prop="accountId">
              <el-input v-model="form.accountId" placeholder="请输入言犀后台配置的账号ID" clearable maxlength="32"></el-input>
            </el-form-item>
            
            <el-form-item>
              <el-button type="primary" @click="saveHandle" :loading="saveLoading">保存</el-button>
              <el-button @click="$router.go(-1)">取消</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { getMallList, accountEdit, getAccount } from '@/api/aioutcall'
export default {
  data() {
    return {
      form: {
        accountId: '',
        mallId: '',
      },
      rules: {
        mallId: [
          { required: true, message: '请选择商场', trigger: 'change' }
        ],
        accountId: [
          { required: true, message: '请输入账号', trigger: 'blur' }
        ]
      },
      malls: [],
      saveLoading: false
    }
  },
  mounted() {
    this.getMalls()
    this.getDetails()
  },
  methods: {
    async getDetails() {
      const { id } = this.$route.query
      if(!id) return
      const res = await getAccount({id})
      if(res.m === 1 && res.d) {
        const { accountId, mallId } = res.d
        this.form.accountId = accountId
        this.form.mallId = mallId
      }
    },
    async getMalls() {
      const res = await getMallList()
      if(res.m === 1 && res.d) {
        this.malls = res.d?.data || []
      }
    },
    saveHandle() {
      this.$refs.formRef.validate(async (val) => {
        if(val) {
          const _data = { ...this.form }
          if(this.$route.query.id) {
            _data.id = this.$route.query.id
          }
          this.saveLoading = true
          const res = await accountEdit(_data)
          this.saveLoading = false
          if(res.d?.res) {
            this.$message.success('保存成功!')
            setTimeout(() => {
              this.$router.go(-1)
            }, 300)
          }
        }
      })
    }
  },
}
</script>