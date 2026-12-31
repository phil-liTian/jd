<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ pageTitle }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form
            ref="form"
            :model="form"
            :rules="rules"
            label-width="160px"
          >
            <div class="portlet-title">基础信息：</div>
            <el-form-item label="活动名称：" prop="Name">
              <el-input
                v-model="form.Name"
                placeholder="请输入活动名称"
                maxlength="50"
                show-word-limit
                clearable
                class="wd-400"
                :disabled="isDisabled"
              ></el-input>
            </el-form-item>

            <el-form-item label="活动时间：" prop="StartTime">
              <el-date-picker
                v-model="dateTimeValue"
                type="datetimerange"
                class="mg-el-datetimerage"
                range-separator="至"
                start-placeholder="开始日期"
                end-placeholder="结束日期"
                value-format="yyyy-MM-dd HH:mm:ss"
                format="yyyy-MM-dd HH:mm:ss"
                :default-time="['00:00:00', '23:59:59']"
                :disabled="isDisabled"
              >
              </el-date-picker>
            </el-form-item>
            <el-form-item prop="EndTime" style="display: none;"></el-form-item>

            <el-form-item label="目标会员等级：" prop="TargetCardTypeId">
              <el-select
                v-model="form.TargetCardTypeId"
                placeholder="请选择目标会员等级"
                style="width: 400px"
                @change="handleCardLevelChange"
                clearable
                :disabled="isDisabled"
              >
                <el-option
                  v-for="item in cardLevelOptions"
                  :key="item.value"
                  :label="item.label"
                  :value="item.value"
                ></el-option>
              </el-select>
              <div class="form-tip">
                用户扫码后，若卡等级低于该目标等级则升级；高于或等于则无需升级。
              </div>
            </el-form-item>

            <el-form-item label="赠送积分数量（积分礼遇）：">
              <el-input-number
                v-model="form.PointValue"
                :min="0"
                :precision="0"
                :step="1"
                :disabled="isDisabled"
                style="width: 200px"
              ></el-input-number>
            </el-form-item>

            <template v-if="isEditMode && form.Id">
              <div class="portlet-title">其他信息：</div>
              <el-form-item label="已导出二维码数：">
                <span>{{ form.ExportedNum || 0 }}</span>
              </el-form-item>
              <el-form-item label="活动状态：">
                <span>{{ getStatusName(form.Status) }}</span>
              </el-form-item>
              <el-form-item label="创建人：">
                <span>{{ form.Creator }}</span>
              </el-form-item>
              <el-form-item label="创建时间：">
                <span>{{ form.CreateTime }}</span>
              </el-form-item>
              <el-form-item label="最近编辑时间：">
                <span>{{ form.UpdateTime }}</span>
              </el-form-item>
            </template>

            <el-form-item label=" ">
              <el-button v-if="!isDisabled" type="primary" @click="submitData">提交</el-button>
              <el-button @click="$router.go(-1)">{{ isDisabled ? "返回" : "取消" }}</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import {
  getXJZXQRUpgradeConfig,
  saveXJZXQRUpgradeConfig,
} from "@/api/xjzx-api";
import { getMemberCardConfig } from "@/api/common";

export default {
  data() {
    return {
      form: {
        Id: 0,
        Name: "",
        StartTime: "",
        EndTime: "",
        TargetCardTypeId: "",
        TargetCardTypeName: "",
        TargetCardTypeLevel: null,
        PointValue: 0,
        ExportedNum: 0,
        Status: 0,
        Creator: "",
        CreateTime: "",
        UpdateTime: "",
      },
      rules: {
        Name: [
          { required: true, message: "请输入活动名称", trigger: "blur" },
          { max: 50, message: "活动名称最多50个字符", trigger: "blur" },
        ],
        StartTime: [{ required: true, message: "请选择活动时间", trigger: "change" }],
        TargetCardTypeId: [
          { required: true, message: "请选择目标会员等级", trigger: "change" },
        ],
      },
      memberCardList: [],
      cardLevelOptions: [],
      statusOptions: [
        { label: "启用", value: 1 },
        { label: "停用", value: 0 },
      ],
      isDisabled: false,
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    isEditMode() {
      return !!this.$route.query.id;
    },
    pageTitle() {
      if (this.isDisabled) return "活动详情";
      return this.isEditMode ? "编辑活动" : "新增活动";
    },
    dateTimeValue: {
      get() {
        return this.form.StartTime ? [this.form.StartTime, this.form.EndTime] : [];
      },
      set(value) {
        if (value && value.length) {
          this.form.StartTime = value[0];
          this.form.EndTime = value[1];
        } else {
          this.form.StartTime = "";
          this.form.EndTime = "";
        }
      },
    },
  },
  async mounted() {
    const { id, isedit } = this.$route.query;
    if (id) {
      this.isDisabled = String(isedit) !== "1";
    } else {
      this.isDisabled = false;
    }
    await this.loadMemberCard();
    if (id) {
      await this.getDetail(id);
    }
  },
  methods: {
    getStatusName(status) {
      const item = this.statusOptions.find(x => x.value === status);
      return item ? item.label : "";
    },
    async loadMemberCard() {
      try {
        const res = await getMemberCardConfig({ MallID: this.mallId });
        if (res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
          this.memberCardList = res.d.data || [];
          this.cardLevelOptions = this.memberCardList.map(item => ({
            label: item.Title,
            value: item.ID,
            level: item.CardLevel,
          }));
        }
      } catch (e) {
        console.error("获取会员卡级配置失败:", e);
      }
    },
    async getDetail(id) {
      const res = await getXJZXQRUpgradeConfig({ Id: id, MallID: this.mallId });
      if (res.m == 1 && res.d && res.d.bizCode == 1 && res.d.data) {
        const d = res.d.data;
        this.form = {
          Id: d.Id || 0,
          Name: d.Name || "",
          StartTime: d.StartTime || "",
          EndTime: d.EndTime || "",
          TargetCardTypeId: d.TargetCardTypeId || "",
          TargetCardTypeName: d.TargetCardTypeName || "",
          TargetCardTypeLevel: d.TargetCardTypeLevel != null ? d.TargetCardTypeLevel : null,
          PointValue: d.PointValue != null ? d.PointValue : 0,
          ExportedNum: d.ExportedNum || 0,
          Status: d.Status || 0,
          Creator: d.Creator || "",
          CreateTime: d.CreateTime || "",
          UpdateTime: d.UpdateTime || "",
        };
      }
    },
    handleCardLevelChange(value) {
      const item = this.cardLevelOptions.find(x => x.value === value);
      this.form.TargetCardTypeName = item ? item.label : "";
      this.form.TargetCardTypeLevel = item && item.level != null ? item.level : null;
    },
    submitData() {
      this.$refs.form.validate(async valid => {
        if (!valid) return;
        if (
          this.form.StartTime &&
          this.form.EndTime &&
          this.form.StartTime >= this.form.EndTime
        ) {
          this.$message.warning("结束时间必须大于开始时间");
          return;
        }
        const data = {
          Id: this.form.Id || 0,
          Name: this.form.Name,
          StartTime: this.form.StartTime,
          EndTime: this.form.EndTime,
          TargetCardTypeId: this.form.TargetCardTypeId,
          TargetCardTypeName: this.form.TargetCardTypeName,
          TargetCardTypeLevel: this.form.TargetCardTypeLevel,
          PointValue: this.form.PointValue || 0,
          MallID: this.mallId,
        };
        const res = await saveXJZXQRUpgradeConfig(data);
        if (res.m == 1 && res.d && res.d.bizCode == 1) {
          this.$message.success("保存成功");
          this.$router.replace({
            name: "XJZXQRUpgradeList",
            query: { mallid: this.mallId, _t: Date.now() },
          });
        }
      });
    },
  },
};
</script>

<style lang="scss" scoped>
.portlet-title {
  margin-bottom: 10px;
  font-size: 16px;
  line-height: 40px;
  font-weight: bold;
}
.wd-400 {
  width: 400px;
}
.form-tip {
  color: #999;
  font-size: 12px;
  line-height: 1.6;
}
</style>