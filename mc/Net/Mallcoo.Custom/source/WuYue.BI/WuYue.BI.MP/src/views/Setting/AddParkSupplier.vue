<template>
  <div>
    <el-form
      :model="ruleForm"
      ref="ruleForm"
      :rules="rules"
      label-width="100px"
      class="demo-ruleForm"
    >
      <el-form-item label="供应商名称" prop="ParkSupplierName">
        <el-input v-model="ruleForm.ParkSupplierName"></el-input>
      </el-form-item>

      <el-form-item>
        <el-button type="primary" @click="submitForm('ruleForm')">保存</el-button>
      </el-form-item>
    </el-form>
  </div>
</template>

<script>
export default {
  data() {
    return {
      data: {
        IsSubmit: false
      },
      ruleForm: {
        ID: 0,
        ParkSupplierName: "",
      },
      rules: {
        ParkSupplierName: [
          { required: true, message: "请输入供应商名称", trigger: "blur" },
          { min: 2, max: 24, message: "长度在 2 到 24 个字符", trigger: "blur" }
        ]
      }
    };
  },
  mounted() {
    if (this.$route.params.id !== undefined) {
      this.ruleForm.ID = Number(this.$route.params.id);
      this.InvokeApi('park/getparksupplier',
        { ID: this.$route.params.id }, {
          successCallback: res => {
            if (res.d !== null) {
              this.ruleForm.ID = Number(res.d.ID);
              this.ruleForm.ParkSupplierName = res.d.SupplierName;
            }
          },
          errorCallback: res => {

          }
        })
    }
  },
  methods: {
    submitForm(formName) {
      this.$refs[formName].validate(valid => {
        if (valid) {
          if (!this.IsSubmit) {
            this.IsSubmit = true;
            //提交
            this.InvokeApi('park/addparksupplier',
              { ID: this.ruleForm.ID, SupplierName: this.ruleForm.ParkSupplierName }, {
                successCallback: response => {
                  this.$message({
                    message: '保存成功',
                    type: 'success',
                    duration: 2000,
                    onClose: message => {
                      this.$router.push("/setting/parksupplierlist")
                    }
                  });
                  this.IsSubmit = false;
                },
                errorCallback: error => {
                  console.log(error)
                }
              })
          }
        } else {
          console.log("输入内容错误");
          return false;
        }
      });
    },
    resetForm(formName) {
      this.$refs[formName].resetFields();
    }
  }
};
</script>
