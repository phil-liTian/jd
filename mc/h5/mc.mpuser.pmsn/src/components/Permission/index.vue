<template>
  <div>
    <span class="title-tip">{{ topTipText }}</span>
    <el-form
      ref="form"
      :model="formData"
      :rules="formRules"
      class="confirm-form"
      auto-complete="on"
      label-position="left"
    >
      <el-form-item key="name" prop="name">
        <el-input
          ref="name"
          v-model="formData.name"
          type="text"
          placeholder="请输入名称"
          name="name"
          tabindex="1"
        />
      </el-form-item>
      <el-form-item key="des" prop="des">
        <el-input
          ref="des"
          v-model="formData.des"
          type="text"
          placeholder="请输入描述"
          name="des"
          tabindex="2"
        />
      </el-form-item>

      <el-button
        :loading="loading"
        type="primary"
        class="confirm-button"
        @click="confirmBtnHandle"
      >确认</el-button>
      <el-button
        :loading="loading"
        type="primary"
        class="confirm-button"
        @click="confirmBtnHandle"
      >取消</el-button>
    </el-form>
  </div>
</template>

<script>
import { Message } from "element-ui";
export default {
  name: "Permission",
  props: {
    topTipText: {
      type: String,
      default: "添加/编辑权限组信息",
    },
  },
  data() {
    return {
      formData: {
      },
      loading: false,
      formRules: {
        name: [
          { required: true, message: "必填", trigger: "focus" },
        ],
      },
    };
  },
  computed: {},
  methods: {
    confirmBtnHandle() {
      this.$refs.confirmForm.validate((valid) => {
        if (valid) {
          this.loading = true;
          this.$emit("confirmHandle", this.confirmForm);
          this.loading = false;
        } else {
          return false;
        }
      });
    },
  },
};
</script>

<style lang="scss" scoped>
$bg: #283443;
$light_gray: #333;
$cursor: #606266;
$dark_gray: #889aa4;

::v-deep.el-form-item {
  border: 1px solid rgba(255, 255, 255, 0.1);
  border-bottom: 1px solid #ccc;
  color: #454545;
  .el-form-item__content {
    display: flex;
    align-items: center;
    font-size: 11px;
    line-height: normal;
  }
  .el-input {
    display: inline-block;
    height: 47px;
    width: 85%;
    input {
      background: transparent;
      border: 0px;
      //-webkit-appearance: none;
      border-radius: 0px;
      padding: 12px 5px 12px 15px;
      color: $light_gray;
      height: 47px;
      font-size: 15px;
      caret-color: $cursor;

      // &:-webkit-autofill {
      //   box-shadow: 0 0 0px 1000px #fff inset !important;
      //   -webkit-text-fill-color: $cursor !important;
      // }
    }
  }
}

.title-tip {
  display: block;
  text-align: center;
  color: #606266;
  margin-bottom: 25px;
}
.bot-tip {
  line-height: 20px;
}
.confirm-button {
  display: block;
  width: 100%;
}
</style>
