<template>
  <div class="app-container">
    <!-- title -->
    <div class="pg-tit-bar">
      <h1>运营测试页</h1>
      <div class="act">
        <el-button type="primary" @click="fn">切换商场 10008</el-button>
        <el-button>模板下载</el-button>
      </div>
    </div>
    <!-- 容器 -->
    <div class="pg-box">
      <el-form ref="form" :model="form" :rules="rules" label-width="150px">
        <div class="box-t1">
          <div class="t">基础配置</div>
        </div>
        <el-form-item label="活动名称" prop="name">
          <el-input v-model="form.name" class="wd-300"></el-input>
        </el-form-item>
        <el-form-item label="客服入口" class="wd-400" required>
          <el-form-item class="mg-b-auto">
            <el-col :span="9">
              <el-radio v-model="form.contactType" label="1">客服电话</el-radio>
            </el-col>
            <el-col :span="11">
              <el-form-item class="mg-b-auto" prop="checkContact">
                <el-input v-model="form.tel" class="wd-150"></el-input>
              </el-form-item>
            </el-col>
          </el-form-item>
          <el-form-item class="mg-b-auto">
            <el-radio v-model="form.contactType" label="2">意见反馈渠道</el-radio>
          </el-form-item>
        </el-form-item>
        <el-form-item label="活动区域">
          <el-select v-model="form.region" placeholder="请选择活动区域">
            <el-option label="上海" value="shanghai"></el-option>
            <el-option label="北京" value="beijing"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="上传头像">
          <el-upload action="#" :show-file-list="false" class="avatar-uploader" :http-request="handleAvatarSuccess">
            <img v-if="form.img" :src="form.img" class="avatar" alt="" width="100%" />
            <i v-else class="el-icon-plus avatar-uploader-icon"></i>
            <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，750x750</div>
          </el-upload>
        </el-form-item>
        <div class="box-t1">
          <div class="t">分享配置</div>
        </div>
        <el-form-item label="详情">
          <Editor v-model="form.txt" class="ht-500 wd-800 fl" refN1="b" />
          <span class="fl mg-l-10 example"><i class="el-icon-info mg-r-3"></i>查看示例</span>
        </el-form-item>

        <el-form-item>
          <el-button type="primary" @click="onSubmit('form')">立即创建</el-button>
        </el-form-item>
      </el-form>
    </div>
  </div>
</template>

<script>
import Editor from '@/components/Editor'
import { formatImgUrl, uploadSuccess } from '@/utils'
export default {
  data() {
    let validContact = (rule, value, callback) => {
      if (this.form.contactType == '1') {
        if (!value) {
          callback(new Error('两次输入密码不一致!'))
        }
      }
    }
    return {
      form: {
        filePath: '',
        name: '',
        region: 'beijing',
        img: '',
        txt: '<p>hello world!!</p>',
        contactType: '2',
        tel: '',
      },
      rules: {
        name: [{ required: true, message: '请输入活动名称', trigger: 'blur' }],
        checkContact: [{ validator: validContact, trigger: 'blur' }],
        checkContact1: [{ required: true, message: '请输入活动名称' }],
      },
    }
  },
  watch: {
    'form.contactType': function(v1) {
      if (v1 == '2') {
        this.$refs['form'].clearValidate('checkContact')
      }
    },
  },
  components: {
    Editor,
  },
  methods: {
    handlePictureCardPreview(file) {
      this.dialogImageUrl = file.url
      this.dialogVisible = true
    },
    onSubmit(formName) {
      this.$refs[formName].validate(valid => {
        if (valid) {
          alert('submit!')
        } else {
          return false
        }
      })
    },
    fn() {
      this.$router.push({ name: 'MallDemoList1', query: { mallID: '10008' } })
    },
    async handleAvatarSuccess(obj) {
      try {
        let res = await uploadSuccess(obj, { width: 750, height: 750 })
        let prev = formatImgUrl(res.path, 200, 200)
        this.form.img = `${prev}`
      } catch (err) {
        this.$message({ message: err, type: 'warning' })
      }
      return false
    },
  },
}
</script>

<style lang="scss">
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}
.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 178px;
  height: 178px;
  line-height: 178px;
  text-align: center;
}
.avatar {
  width: 178px;
  display: block;
}
.example {
  color: #409eff;
  cursor: pointer;
}
</style>
