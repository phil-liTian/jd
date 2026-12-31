<template>
  <div class="app-container">
    <el-form
      :model="ruleForm"
      ref="ruleForm"
      :rules="rules"
      label-width="200px"
      class="demo-ruleForm"
    >
      <el-form-item label="商场" prop="MallName">
        <SelectMall v-model="mallInfo"></SelectMall>
      </el-form-item>
      <el-form-item label="商场拼音" prop="PinYin">
        <el-input v-model="ruleForm.PinYin"></el-input>
      </el-form-item>
      <el-form-item label="是否存在订阅号" prop="HasSub">
        <el-radio-group v-model="ruleForm.HasSub">
          <el-radio label="true">是</el-radio>
          <el-radio label="false">否</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item v-if="hasSub()" label="订阅号AppID" prop="SubAppID">
        <el-input v-model="ruleForm.SubAppID"></el-input>
      </el-form-item>
      <el-form-item v-if="hasSub()" label="订阅号AppSecret" prop="SubAppSecret">
        <div>
          <el-input v-model="ruleForm.SubAppSecret"></el-input>
        </div>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click="submitForm('ruleForm')">保存</el-button>
        <!-- <el-button @click="resetForm('ruleForm')">重置</el-button> -->
      </el-form-item>
    </el-form>
  </div>
</template>

<script>

import SelectMall from '@/components/controls/SelectMall'
import { saveMall, getMall } from '@/api/mall'
import { checkpermissions } from '@/api/permission'

export default {
  components: { SelectMall },
  data() {
    return {
      permissions: {},
      isSubmit: false,
      mallInfo: {
        MallID: 0,
        MallName: "",
      },
      location: {
        Longitude: 0,
        Latitude: 0,
      },
      ruleForm: {
        ID: 0,
        MallID: 0,
        MallName: "",
        PinYin: "",
        HasSub: "false",
        SubAppID: "",
        SubAppSecret: "",
      },
      rules: {
        MallName: [
          { required: true, message: "请选择商场", trigger: "change" }
        ],
        PinYin: [
          { required: true, message: "请输入商场拼音", trigger: "blur" }
        ],
        HasSub: [
          { required: true, message: "请选择是否存在订阅号", trigger: "change" }
        ],
        SubAppID: [
          { required: true, message: "请输入订阅号AppID", trigger: "blur" }
        ],
        SubAppSecret: [
          { required: true, message: "请输入订阅号AppSecret", trigger: "blur" }
        ],
      }
    };
  },
  watch: {
    mallInfo: function () {
      this.ruleForm.MallID = this.mallInfo.MallID;
      this.ruleForm.MallName = this.mallInfo.MallName;
    },
  },
  computed: {
  },
  mounted() {
    this.checkPermissions(o => {
      if (this.$route.params.id !== undefined && this.$route.params.id !== 0) {
        this.ruleForm.MallID = Number(this.$route.params.id);
        this.load();
      }
    });
  },
  methods: {
    load() {
      if (this.ruleForm.MallID !== 0) {
        getMall({ MallID: this.ruleForm.MallID }).then(res => {
          if (res.m === 1) {
            this.ruleForm.ID = res.d.ID;
            this.ruleForm.MallID = res.d.MallID;
            this.ruleForm.MallName = res.d.MallName;
            this.ruleForm.PinYin = res.d.PinYin;
            this.ruleForm.HasSub = res.d.HasSub + '';
            this.ruleForm.SubAppID = res.d.SubAppID;
            this.ruleForm.SubAppSecret = res.d.SubAppSecret;
            this.mallInfo.MallID = res.d.MallID;
            this.mallInfo.MallName = res.d.MallName;
          } else {
            this.$message({ message: res.e, type: 'error' });
          }
        }).catch(res => {
          this.$message({ message: res.e, type: 'error' });
        })
      }
    },
    hasSub() {
      return this.ruleForm.HasSub === "true";
    },
    submitForm(formName) {
      this.$refs[formName].validate(valid => {
        if (valid) {
          if (!this.isSubmit) {
            this.isSubmit = true;
            saveMall({
              ID: this.ruleForm.ID,
              MallID: this.ruleForm.MallID,
              MallName: this.ruleForm.MallName,
              PinYin: this.ruleForm.PinYin,
              HasSub: this.ruleForm.HasSub,
              SubAppID: this.ruleForm.SubAppID,
              SubAppSecret: this.ruleForm.SubAppSecret
            }).then(res => {
              if (res.m === 1) {
                this.$message({
                  message: '保存成功',
                  type: 'success',
                  duration: 2000,
                  onClose: message => {
                    this.$router.push("/baseset/malllist")
                  }
                });
              } else {
                this.$message({
                  message: res.e ? res.e : '保存失败',
                  type: 'error',
                  duration: 2000,
                });
              }
              this.isSubmit = false;
            });
          }
        } else {
          //console.log("error submit!!");
          return false;
        }
      });
    },
    resetForm(formName) {
      this.$refs[formName].resetFields();
    },
    async checkPermissions(callback) {
      let res = await checkpermissions(
        {
          Permissions: [
            "WuYueWeChat_MallList"
          ]
        });
      this.permissions = res.d;
      var ispass = false;
      Object.keys(this.permissions).forEach(element => {
        if (this.permissions[element] === true) {
          callback();
          ispass = true;
          return;
        }
      });
      if (ispass === false) {
        this.$message({ message: '没有权限', type: 'error' });
      }
    },
  },
  // created () {
  //   mallList({}).then(res=>{
  //     console.log(res)
  //   })
  // },
};
</script>
