<template>
  <div class="app-container">
    <div class="pg-box">
      <page-head :name="$route.meta.title" :link="-1"></page-head>
      <div class="pg-con-box">
        <div class="pg-edit-box wd-1050">
          <el-form ref="form" :model="form" label-width="260px" :rules="rules" size="large">
            <el-form-item label="集团名称" prop="name">
              <el-input
                v-model.trim="form.name"
                placeholder="请输入集团名称"
                class="wd-500 mg-b-5"
                clearable
                @input="inputHandle"
                maxlength="25"
              ></el-input>
            </el-form-item>
            <el-form-item label="集团会员积分模式" prop="businessPoolType" class="mg-b-0">
              <el-link
                type="danger"
                :underline="false"
                class="mg-b-10 link-disabled"
                style="font-size: 12px"
              >此配置十分重要，请了解清楚对应选项的差异后再进行配置。</el-link>
              <el-radio-group v-model.number="form.businessPoolType" @change="changeHandle">
                <div class="radio-item mg-b-20">
                  <el-radio :label="1">全集团会员积分通</el-radio>
                  <el-link
                    type="info"
                    :underline="false"
                    class="mg-b-10 link-disabled"
                  >全集团所有项目会员卡、积分通用</el-link>
                </div>
                <div class="radio-item mg-b-20">
                  <el-radio :label="2" class="radio-item">集团下部分项目会员积分通</el-radio>
                  <el-link
                    type="info"
                    :underline="false"
                    class="mg-b-10 link-disabled"
                  >集团下部分项目会员卡、积分通用。可以支持建立多个项目组合，组合下会员积分通</el-link>
                </div>
                <div class="radio-item mg-b-0">
                  <el-radio :label="3" class="radio-item">每个项目单独会员积分体系</el-radio>
                  <el-link
                    type="info"
                    :underline="false"
                    class="mg-b-10 link-disabled"
                  >集团下每个项目都是单独的会员积分体系</el-link>
                </div>
              </el-radio-group>
            </el-form-item>
            <div v-if="form.businessPoolType == 1">
              <el-form-item label="集团会员积分池名称" class="mg-t-25" prop="businessPoolName">
                <el-input
                  v-model.trim="form.businessPoolName"
                  placeholder="请输入集团会员积分池名称"
                  class="wd-500 mg-b-5"
                  clearable
                  maxlength="25"
                ></el-input>
              </el-form-item>
            </div>
            <el-form-item label="业务池" class="mg-b-0" v-if="form.businessPoolType == 2">
              <el-link
                type="danger"
                :underline="false"
                class="mg-b-10 link-disabled"
              >请在集团创建完成后，去业务池管理功能中单独创建会员池和积分池。项目创建时选择已创建的会员池和积分池。</el-link>
            </el-form-item>
            <el-form-item label="业务池" class="mg-b-0" v-if="form.businessPoolType == 3">
              <el-link
                type="danger"
                :underline="false"
                class="mg-b-10 link-disabled"
              >集团创建完成后，直接去创建项目，项目创建时会自动创建项目所属的会员积分池。</el-link>
            </el-form-item>
            <el-form-item label="简介" class="mg-t-20">
              <el-input
                type="textarea"
                v-model.trim="form.ogDesc"
                placeholder="请输入备注"
                maxlength="150"
                rows="5"
                class="wd-500"
              ></el-input>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click="onSubmit" size="medium">提交</el-button>
              <el-button size="medium" @click="goBack">取消</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import { addGroup } from "@/api/group/index";
import storage from "@/utils/storage";
export default {
  data() {
    return {
      form: {
        name: "",
        businessPoolName: "",
        businessPoolType: "",
        ogDesc: "",
      },
      rules: {
        name: [
          { required: true, message: "请输入集团名称", trigger: "foucus" },
        ],
        businessPoolName: [
          {
            required: true,
            message: "请输入集团会员积分池名称",
            trigger: "focus",
          },
        ],
        businessPoolType: [
          {
            required: true,
            message: "请选择集团会员积分模式",
            trigger: "change",
          },
        ],
      },
    };
  },
  mounted() {},
  methods: {
    inputHandle() {},
    changeHandle(value) {
      let { name } = this.form;
      this.form.businessPoolName = "";
      if (value == 1 && name) {
        this.form.businessPoolName = name;
      }
    },
    onSubmit() {
      let data = this.form;
      this.$refs.form.validate((valid) => {
        if (!valid) {
          return false;
        }
        addGroup(data).then((res) => {
          let { bizCode, msg } = res;
          if (bizCode == 1) {
            this.$message({
              message: "提交成功",
              duration: 2000,
              type: "success",
              onClose: () => {
                storage.remove("groupsLength");
                storage.remove("groupsData");
                this.goBack();
              },
            });
          } else {
            this.$message({
              message: msg,
              type: "warning",
            });
          }
        });
      });
    },
    goBack() {
      this.$router.back();
    },
  },
};
</script>
<style scoped>
.radio-tip {
  font-size: 14px;
  color: #909399;
}
</style>
