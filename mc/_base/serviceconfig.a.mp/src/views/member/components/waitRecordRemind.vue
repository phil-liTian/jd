<template>
  <el-dialog :visible="dialogVisible" :title="title" width="1000px" :before-close="handleClose">
    <div class="main">
      <el-form ref="form" label-width="140px" :model="form" :rules="rules" class="form">
        <el-form-item label="提醒策略">
          <div class="tip-text mg-t-6">
            1. 只在微信小程序指定页面查询并提醒
          </div>
          <div class="tip-text">
            2. 所有提示页面每日弹窗最多不超过2次，每次间隔不短于30分钟
          </div>
          <div class="tip-text">
            3. 用户点击弹窗任意位置，即进入微信消费补录页面
          </div>
          <div class="tip-text">
            4. 弹窗提醒默认图片见右图
          </div>
        </el-form-item>
        <el-form-item label="待补录积分提醒">
          <el-switch v-model="form.waitRecordBonusRemind"></el-switch>
        </el-form-item>
        <el-form-item label="提示页面配置" prop="bonusRemindPageList">
          <el-checkbox-group v-model="form.bonusRemindPageList">
            <el-checkbox :label="1">小程序首页</el-checkbox>
            <el-checkbox :label="2">个人中心</el-checkbox>
            <el-checkbox :label="3">停车缴费首页</el-checkbox>
          </el-checkbox-group>
        </el-form-item>
        <el-form-item label="弹窗图片配置" prop="bonusRemindPopupPhoto">
          <mc-cropper
            :options="{
              maxSize: '10',
              imgTypesLimit: ['jpg', 'jpeg', 'png'],
              initImgUrl: form.bonusRemindPopupPhoto
                ? `${this.uploadUrl}/sp_mall/${form.bonusRemindPopupPhoto
                    .replace('sp_mall', '')
                    .replace(/\//g, '')}`
                : '',
              autoCropWidth: 548,
              autoCropHeight: 680,
              fixedNumber: [548, 680],
              centerBox: true
            }"
            :key="form.bonusRemindPopupPhoto"
            :style="{ width: '120px', height: '120px' }"
            @submit="handleUploadImg"
          ></mc-cropper>
          <div class="tip-text mg-t-6">
            建议宽548像素，高680像素， 支持任意比例，支持JPG/JPEG/PNG格式
          </div>
        </el-form-item>
      </el-form>
      <img src="@/assets/images/wait-record-remind-example.png" class="example" />
    </div>
    <div class="footer-btn">
      <el-button @click="handleClose">取消</el-button>
      <el-button type="primary" @click="handleSubmit">保存</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { mcCropper } from "mc_cropper_v2";
import { getMallMerberCardConfig, setMallMerberCardConfig } from "@/api/member";
import config from "@/utils/config";
export default {
  components: {
    mcCropper
  },
  props: {
    // 项目ID
    mallId: {
      type: Number,
      required: true
    }
  },
  data() {
    return {
      // uploadUrl
      uploadUrl: config.imgPath,
      // dialog显示隐藏
      dialogVisible: false,
      // dialog标题
      title: "待补录积分提醒",
      // 表单对象
      form: {},
      // 表单校验规则
      rules: {
        bonusRemindPopupPhoto: [{ required: false, message: "请配置弹窗图片", trigger: "change" }]
      }
    };
  },
  mounted() {},
  methods: {
    /**
     * 打开弹窗
     */
    handleOpen() {
      this.dialogVisible = true;
      this.handleGetConfig();
    },

    /**
     * 关闭弹窗
     */
    handleClose() {
      this.dialogVisible = false;
    },

    /**
     * 图片上传回调
     */
    handleUploadImg(e) {
      if (e) {
        this.form.bonusRemindPopupPhoto = `sp_mall/${e.filePath}`;
      } else {
        this.form.bonusRemindPopupPhoto = "";
      }
    },

    /**
     * 查询配置
     */
    async handleGetConfig() {
      const para = {};
      para.mallId = this.mallId;
      const res = await getMallMerberCardConfig(para);
      if (res.bizCode === 1) {
        this.form = res.data;
      } else {
        this.$message.error(res.msg);
      }
    },

    /**
     * 保存
     */
    handleSubmit() {
      this.$refs.form.validate(async valid => {
        if (!valid) {
          return;
        }
        const para = {
          ...this.form,
          type: 1,
          mallId: this.mallId
        };
        const res = await setMallMerberCardConfig(para);
        if (res.bizCode === 1) {
          this.$message.success("保存成功");
          this.handleClose();
        } else {
          this.$message.error(res.msg);
        }
      });
    }
  }
};
</script>

<style lang="scss" scoped>
.tip-text {
  color: #737373;
  line-height: normal;
}

.main {
  display: flex;
  margin-bottom: 20px;
  .form {
    flex: auto;
  }
  .example {
    flex: none;
    margin-left: 15px;
    display: block;
    width: 375px;
  }
}

// 弹窗底部按钮组
.footer-btn {
  display: flex;
  justify-content: flex-end;
}
</style>
