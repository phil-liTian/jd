<template>
  <el-dialog :title="dialogTitle" :visible.sync="localVisible" width="600px" :close-on-click-modal="false"
    @close="handleClose">
    <el-form ref="formRef" :model="formData" :rules="rules" label-width="130px" v-loading="loading">
      <!-- 选择项目 - 隐藏 -->
      <el-form-item label="选择项目" prop="projectId" v-if="type === 'add'">
        <select-project v-model="formData.projectId" @change-complete="handleProjectChange" />
      </el-form-item>

      <!-- 广告渠道 - 隐藏 -->
      <el-form-item label="广告渠道" prop="adChannel" v-if="type === 'add'">
        <el-select v-model="formData.adChannel" placeholder="请选择广告渠道" style="width: 100%" clearable>
          <el-option v-for="item in adChannelOptions" :key="item.code" :label="item.name" :value="item.code" />
        </el-select>
      </el-form-item>

      <!-- C端类型 - 隐藏 -->
      <el-form-item label="C端类型" prop="clientType" v-if="type === 'add'">
        <el-select v-model="formData.clientType" placeholder="请选择C端类型" style="width: 100%" clearable>
          <el-option v-for="item in clientTypeOptions" :key="item.code" :label="item.name" :value="item.code" />
        </el-select>
      </el-form-item>

      <!-- 小程序 - 隐藏 -->
      <el-form-item label="小程序" prop="miniProgramId" v-if="type === 'add'">
        <el-select v-model="formData.miniProgramId" placeholder="请选择小程序" style="width: 100%" clearable
          :loading="miniProgramLoading" @visible-change="handleMiniProgramVisible">
          <el-option v-for="item in miniProgramOptions" :key="item.value" :label="item.label" :value="item.value" />
        </el-select>
      </el-form-item>

      <el-form-item label="项目分成比例" prop="profitRatio">
        <el-input-number v-model="formData.profitRatio" :min="0" :max="100" :step="1" :precision="0" />
        <span class="percentage-symbol">%</span>
        <div class="form-tip">
          {{ type === 'add' ? '请输入非负整数' : '请输入非负整数，变更后次日生效' }}
        </div>
      </el-form-item>

      <el-form-item label="设置开屏广告code" prop="splashAdCode">
        <el-input v-model="formData.splashAdCode" placeholder="请输入开屏广告code（选填）" maxlength="50" />
      </el-form-item>
    </el-form>

    <div slot="footer" class="dialog-footer">
      <el-button @click="handleCancel">取消</el-button>
      <el-button type="primary" @click="handleSubmit" :loading="submitLoading">
        保存
      </el-button>
    </div>
  </el-dialog>
</template>

<script>
import {
  saveAdvertiseProject,
  getAdvertiseProjectById,
  getWxMiniAppList
} from "@/api/qdAd";
import SelectProject from "@/components/selectProject";
import { mapGetters } from "vuex";

export default {
  name: "ProjectDialog",
  components: {
    SelectProject
  },
  props: {
    visible: {
      type: Boolean,
      default: false
    },
    type: {
      type: String,
      default: "add" // add or edit
    },
    projectId: {
      type: [String, Number],
      default: null
    }
  },
  data() {
    return {
      loading: false,
      submitLoading: false,
      localVisible: false, // 本地可见状态
      miniProgramLoading: false, // 小程序列表加载状态
      formData: {
        projectId: "",
        mallId: "",
        mallName: "",
        adChannel: "QSX",
        clientType: "WX_MINI_PROGRAM",
        miniProgramId: "",
        profitRatio: 70,
        splashAdCode: ""
      },
      rules: {
        // 隐藏字段的验证规则暂时保留，但不会影响显示
        projectId: [
          { required: true, message: "请选择项目", trigger: "change" }
        ],
        adChannel: [
          { required: true, message: "请选择广告渠道", trigger: "change" }
        ],
        clientType: [
          { required: true, message: "请选择C端类型", trigger: "change" }
        ],
        miniProgramId: [
          { required: true, message: "请选择小程序", trigger: "change" }
        ],
        profitRatio: [
          {
            required: true,
            message: "请输入项目分成比例",
            trigger: "blur"
          },
          {
            type: "number",
            min: 0,
            max: 100,
            message: "分成比例必须在0-100之间",
            trigger: "blur"
          }
        ],
        splashAdCode: [
          { required: false, message: "请输入开屏广告code", trigger: "blur" }
        ]
      },
      projectOptions: [],
      miniProgramOptions: [],

    };
  },
  computed: {
    ...mapGetters("qdAd", ["adChannelOptions", "clientTypeOptions", "isBasicDataLoaded"]),
    dialogTitle() {
      return this.type === "add" ? "新增项目" : "编辑项目";
    }
  },
  watch: {
    visible: {
      immediate: true,
      handler(val) {
        this.localVisible = val;
        if (val) {
          this.loadOptions();
          if (this.type === "edit" && this.projectId) {
            this.loadProjectDetail();
          } else {
            this.resetForm();
          }
        }
      }
    },
    localVisible(val) {
      // 当本地可见状态改变时，通知父组件
      if (!val) {
        this.$emit("update:visible", false);
      }
    }
  },
  methods: {
    // 加载下拉选项
    async loadOptions() {
      // 如果store中已经有数据，直接使用；否则从store获取
      if (this.isBasicDataLoaded) {
        // 数据已存在，直接使用store中的数据，无需额外操作
        return;
      }

      this.loading = true;
      try {
        // 从store获取基础数据，避免重复请求
        const { adChannelOptions, clientTypeOptions } = await this.$store.dispatch("qdAd/getBasicData");

        // 使用store中的数据
        this.adChannelOptions = adChannelOptions;
        this.clientTypeOptions = clientTypeOptions;
      } catch (error) {
        this.$message.error("加载选项失败");
      } finally {
        this.loading = false;
      }
    },

    // 加载项目详情（编辑模式）
    async loadProjectDetail() {
      this.loading = true;
      try {
        const response = await getAdvertiseProjectById({
          id: this.projectId
        });
        const bizCode = response.d?.bizCode;
        const data = response.d?.data;

        if (bizCode === 1) {
          this.formData = {
            projectId: data.mallId || data.MallID,
            mallId: data.mallId || data.MallID,
            mallName: data.mallName,
            adChannel: data.channel,
            clientType: data.cType,
            miniProgramId: data.miniProgramAppId, // 改为使用appId
            profitRatio: data.projectSharingRatio,
            splashAdCode: data.openScreenAdvertiseCode
          };
          // 加载对应项目的小程序列表
          if (this.formData.mallId) {
            this.handleMiniProgramVisible(true)
          }
        } else {
          this.$message.error(response.d?.msg || "加载项目详情失败");
        }
      } catch (error) {
        this.$message.error(error.d?.msg || "加载项目详情失败");
      } finally {
        this.loading = false;
      }
    },

    // 重置表单
    resetForm() {
      this.formData = {
        projectId: "",
        mallId: "",
        mallName: "",
        adChannel: "QSX",
        clientType: "WX_MINI_PROGRAM",
        miniProgramId: "",
        profitRatio: 70,
        splashAdCode: ""
      };
      this.$nextTick(() => {
        this.$refs.formRef && this.$refs.formRef.clearValidate();
      });
    },

    // 取消
    handleCancel() {
      this.localVisible = false;
      this.$emit("update:visible", false);
      this.resetForm();
    },

    // 处理项目选择变化
    handleProjectChange(data) {
      console.log("项目选择变化:", data);
      // 设置mallId和mallName
      this.formData.projectId = data.value;
      this.formData.mallId = data.value;
      this.formData.mallName = data.label;

      // 清空小程序选择
      this.formData.miniProgramId = "";
      this.miniProgramOptions = [];

      // 加载对应项目的小程序列表
      this.loadMiniProgramList(data.value);
    },

    // 获取小程序列表
    async loadMiniProgramList(mallId) {
      if (!mallId) return;

      this.miniProgramLoading = true;
      try {
        const response = await getWxMiniAppList({
          MallID: mallId,
        });

        const bizCode = response.d?.bizCode;
        const data = response.d?.data;

        if (bizCode === 1 && data) {
          this.miniProgramOptions = data.map(item => ({
            value: item.AppID,
            label: item.Name,
          }));
        } else {
          this.miniProgramOptions = [];
          console.warn("获取小程序列表失败或数据为空");
        }
      } catch (error) {
        console.error("获取小程序列表失败:", error);
        this.$message.error("获取小程序列表失败");
        this.miniProgramOptions = [];
      } finally {
        this.miniProgramLoading = false;
      }
    },

    // 处理小程序选择器显示/隐藏
    handleMiniProgramVisible(visible) {

      if (visible && this.formData.mallId && this.miniProgramOptions.length === 0) {
        this.loadMiniProgramList(this.formData.mallId);
      }
    },

    // 关闭弹窗
    handleClose() {
      this.localVisible = false;
      this.$emit("update:visible", false);
      this.resetForm();
    },

    // 提交表单
    handleSubmit() {
      this.$refs.formRef.validate(async valid => {
        if (!valid) return;

        this.submitLoading = true;
        try {
          // 找到选中的小程序信息
          const selectedMiniProgram = this.miniProgramOptions.find(
            item => item.value === this.formData.miniProgramId
          );
     
          const submitData = {
            mallName: this.formData.mallName,
            mallId: this.formData.mallId,
            channel: this.formData.adChannel,
            cType: this.formData.clientType,
            miniProgramAppId: this.formData.miniProgramId,
            miniProgramName: selectedMiniProgram ? selectedMiniProgram.label : this.formData.miniProgramId,
            enableStatus: 1,
            projectSharingRatio: this.formData.profitRatio,
            openScreenAdvertiseCode: this.formData.splashAdCode
          };

          if (this.type === "edit") {
            submitData.id = this.projectId;
          }

          const response = await saveAdvertiseProject(submitData);
          if (response.d.bizCode === 1) {
            this.$message.success(
              this.type === "add" ? "新增项目成功" : "编辑项目成功"
            );
            this.$emit("success");
            this.handleCancel();
          } else {
            this.$message.error(
              response.d.msg ||
              (this.type === "add" ? "新增项目失败" : "编辑项目失败")
            );
          }
        } catch (error) {
         
          this.$message.error(
            this.type === "add" ? "新增项目失败" : "编辑项目失败"
          );
        } finally {
          this.submitLoading = false;
        }
      });
    }
  }
};
</script>

<style lang="scss" scoped>
.dialog-footer {
  text-align: right;
}

.percentage-symbol {
  margin-left: 8px;
}

.form-tip {
  font-size: 12px;
  color: #909399;
  margin-left: 20px;
}

::v-deep .el-form-item__content {
  display: flex;
  align-items: center;

  .el-input-number {
    flex: 1;
  }
}
</style>