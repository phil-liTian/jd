<template>
  <div class="app-container">
    <!-- title -->
    <div class="pg-tit-bar">
      <h1>{{this.$route.meta.title}}</h1>
    </div>
    <div class="pg-box">
      <el-row>
        <el-col :span="8">
          <el-form :model="formData" ref="Form" label-width="100px" :rules="formrule">
            <el-form-item label="类别" prop="PrizeType">
              <el-radio-group v-model="formData.PrizeType">
                <el-radio :label="1">实物</el-radio>
                <!-- <el-radio :label="2">虚拟券</el-radio>
              <el-radio :label="3">商场券</el-radio>
                <el-radio :label="4">积分</el-radio>-->
              </el-radio-group>
            </el-form-item>
            <el-form-item label="商品分类" prop="Categories">
              <el-cascader
                v-model="Categories"
                :props="defaultProps"
                :options="options"
                @change="handleChange"
                style="width:100%"
              ></el-cascader>
            </el-form-item>
            <el-form-item label="商品名称" prop="Name">
              <el-input :disabled="hasUseStock" v-model="formData.Name"></el-input>
            </el-form-item>
            <el-form-item label="商品编号" prop="Code">
              <el-input :disabled="hasUseStock" v-model="formData.Code"></el-input>
            </el-form-item>
            <el-form-item label="成本价" prop="Cost">
              <el-input v-model="formData.Cost" type="number"></el-input>
            </el-form-item>
            <el-form-item label="零售价" prop="Price">
              <el-input v-model="formData.Price" type="number"></el-input>
            </el-form-item>
            <el-form-item label="库存" prop="StockCount">
              <el-input :disabled="isEdit" v-model="formData.StockCount" type="number"></el-input>
            </el-form-item>
            <el-form-item label="主图" prop="Photos">
              <el-upload
                action="#"
                :show-file-list="false"
                class="avatar-uploader"
                :http-request="handleAvatarSuccess"
              >
                <img v-if="formData.Photos" :src="form.img" class="avatar" alt width="100%" />
                <i v-else class="el-icon-plus avatar-uploader-icon"></i>
                <div slot="tip" class="el-upload__tip">只能上传jpg/png文件，宽度750</div>
              </el-upload>
            </el-form-item>
            <el-form-item label="短视频" prop="Video">
              <el-upload action="#" :file-list="fileList" :http-request="upVideo">
                <el-button size="small" type="primary">点击上传</el-button>
              </el-upload>
            </el-form-item>
            <el-form-item label="商品介绍" prop="Desc">
              <Editor v-model="formData.Desc" class="ht-250 wd-800" refN1="b" />
            </el-form-item>
            <el-form-item label-width="140px">
              <el-button v-if="checkPermission('Product_Update')" type="primary" @click="save()">保存</el-button>
            </el-form-item>
          </el-form>
        </el-col>
      </el-row>
    </div>
  </div>
</template>
<script>
import { addApi, getByIDApi, updateApi } from '@/api/store/product'
import { getTreeListApi } from '@/api/store/productcategory'
import { UpLoad } from '@/api/upload'
import { formatImgUrl, uploadSuccess, parseFilePath } from '@/utils'
import Editor from '@/components/Editor'
export default {
  components: { Editor },
  data() {
    return {
      form: {
        name: '',
        region: 'beijing',
        img: '',
        txt: '<p>hello world!!</p>',
      },
      formData: {
        ID: 0,
        MallID: '',
        PrizeType: 1,
        Desc: '',
        ShelfStatus: 2,
      },
      Categories: [],
      fileList: [],
      radio: 1,
      dialogImageUrl: '',
      dialogVisible: false,
      serverUrl: process.env.VUE_APP_UPLOAD_API,
      file: null,
      formrule: {
        Name: [{ required: true, message: '必填', trigger: 'blur' }],
        Code: [{ required: true, message: '必填', trigger: 'blur' }],
        Price: [{ required: true, message: '必填', trigger: 'blur' }],
        Cost: [{ required: true, message: '必填', trigger: 'blur' }],
        StockCount: [{ required: true, message: '必填', trigger: 'blur' }],
      },
      defaultProps: {
        children: 'Children',
        label: 'Label',
        value: 'ID',
      },
      options: [],
      isEdit: false,
      hasUseStock: false,
    }
  },
  created() {
    this.formData.MallID = this.$route.query.mallID
    this.getTreeList()
    var id = this.$route.query.id
    if (id) {
      this.isEdit = true
      this.getByID(id)
    }
  },
  mounted() {},
  methods: {
    async getByID(id) {
      let res = await getByIDApi({ id: id })
      if (res.m == 1) {
        this.formData = res.d
        if (res.d.Photos) {
          this.formData.Photo = res.d.Photos[0]
          let file = parseFilePath(this.formData.Photo)
          this.form.img = `${file.prev}`
        }
        this.Categories = this.formData.ParentCategoryIDList
        //如果剩余库存小于初始库存（商品已投放），不允许修改商品名称
        if (this.formData.StockCount < this.formData.TotalStockCount) {
          this.hasUseStock = true
        }
      }
    },

    async getTreeList() {
      let res = await getTreeListApi({ mallID: this.formData.MallID })
      this.options = [res.d]
    },
    handleChange(value) {
      this.formData.ParentCategoryIDList = value
      this.formData.CategoryID = value[value.length - 1]
    },
    async upVideo(obj) {
      const param = new FormData()
      param.append('file', obj.file)
      param.append('folder', 'sp_mall')
      param.append('UpLoadFileType', 1)
      let res = await UpLoad(param)
      let file = parseFilePath(res.filePath, 'upload')
      this.formData.Video = `${file.path}`
      return false
    },
    async handleAvatarSuccess(obj) {
      try {
        let res = await uploadSuccess(obj, { width: 750, height: 750 })
        let prev = formatImgUrl(res.path, 200, 200)
        this.form.img = `${prev}`
        this.formData.Photos = [`${res.path}`]        
        this.$forceUpdate()
      } catch (err) {
        this.$message({ message: err, type: 'warning' })
      }
      return false
    },
    save() {
      this.$refs.Form.validate(valid => {
        if (valid) {
          if (this.formData.ID > 0) {
            this.edit()
          } else {
            this.add()
          }
        } else {
          return false
        }
      })
    },
    async edit() {
      let res = await updateApi(this.formData)
      if (res.m == 1) {
        this.$message.success('更新成功')
        this.$router.push({ name: 'productManage', query: { mallID: this.$route.query.mallID } })
      } else if (res.m == 1006) {
        this.$message.error('商品编号已存在')
      } else {
        this.$message.error('更新失败')
      }
    },
    async add() {
      let res = await addApi(this.formData)
      if (res.m == 1) {
        this.$message.success('添加成功')
        this.$router.push({ name: 'productManage', query: { mallID: this.$route.query.mallID } })
      } else if (res.m == 1006) {
        this.$message.error('商品编号已存在')
      } else {
        this.$message.error('添加失败')
      }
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
</style>
