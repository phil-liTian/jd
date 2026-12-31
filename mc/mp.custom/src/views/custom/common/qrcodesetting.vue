<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" :model="form" label-width="200px" style="width: 60%">
            <el-form-item
              label="支付宝无感积分授权地址"
              prop="OneCodeForMutiUse_ali"
              :rules="{
                required: true,
                message: '请输入支付宝无感积分授权地址',
                trigger: 'change'
              }"
            >
              <el-input v-model="form.OneCodeForMutiUse_ali"></el-input>
              <span style="color: #c0c0c0"
                >示例: https://m.mallcoo.cn/a/passport/{{ mallId }}/ALi/UnionMemberUser</span
              >
            </el-form-item>
            <el-form-item
              label="微信无感积分授权地址"
              prop="OneCodeForMutiUse_wx"
              :rules="{ required: true, message: '请输入微信无感积分授权地址', trigger: 'change' }"
            >
              <el-input v-model="form.OneCodeForMutiUse_wx"></el-input>
              <span style="color: #c0c0c0"
                >示例: https://m.mallcoo.cn/a/home/{{ mallId }}/general/wxBusinessCircle</span
              >
            </el-form-item>
            <el-form-item label="二码合一入口地址" v-if="form.OneCodeForMutiUse_ali&&form.OneCodeForMutiUse_wx">
              <span>https://m.mallcoo.cn/a/custom/{{ mallId }}/other/scan</span>
              <el-button style="margin-left: 10px" type="primary" @click="clipboard(mallId,$event)" size="mini" round>复制</el-button>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click="onSubmit">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { SaveQrSettingConfigExt, GetQrSettingConfigExt } from "@/api/common";
import handleClipboard from "@/utils/clipboard";
import { mapGetters } from "vuex";
export default {
  data() {
    return {
      form: {},
    };
  },
  mounted() {
    GetQrSettingConfigExt({}).then(res => {
      this.form = res.d;
    });
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    onSubmit(e) {
      this.$refs["form"].validate(valid => {
        if (valid) {
          SaveQrSettingConfigExt(this.form).then(res => {
            this.$message({
              type: "success",
              message: "保存成功"
            });
          });
        } else {
          return false;
        }
      });
    },
    clipboard(text,event){
      handleClipboard("https://m.mallcoo.cn/a/custom/"+text+"/other/scan",event)
    }
  }
};
</script>
<style scoped>
.el-dialog__body {
  padding: 10px 20px !important;
}
</style>
