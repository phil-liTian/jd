<template>
  <el-dialog :title="'申请延期'" :visible="visible" width="40%" :before-close="dilagHide">
    <el-form ref="form" :model="form" :rules="rules">
      <el-form-item label="维保生效时段" label-width="150px" prop="dateRange">
        <el-date-picker
          style="width: 60%"
          v-model="form.dateRange"
          type="daterange"
          range-separator="至"
          value-format="yyyy-MM-dd"
          disabled
        ></el-date-picker>
      </el-form-item>
      <el-form-item label="延期方式" label-width="150px">
        <el-select
          v-model="form.delayType"
          clearable
          placeholder="请选择"
          @change="onTypeChange"
          style="width: 50%"
        >
          <el-option :value="1" label="指定时长"></el-option>
          <el-option :value="2" label="指定日期"></el-option>
        </el-select>
      </el-form-item>
      <el-form-item
        v-if="form.delayType == 1"
        label="申请延期天数"
        label-width="150px"
        prop="delayDays"
      >
        <el-input
          v-model="form.delayDays"
          placeholder="请输入天数"
          maxlength="4"
          clearable
          style="width: 50%"
        ></el-input>
      </el-form-item>
      <el-form-item
        v-if="form.delayType == 2"
        label-width="150px"
        label="申请延期至"
        prop="delayTime"
      >
        <el-date-picker
          style="width: 50%"
          type="date"
          v-model="form.delayTime"
          placeholder="选择日期"
          value-format="yyyy-MM-dd HH:mm:ss"
        />
      </el-form-item>
      <el-form-item label="延期原因分类" label-width="150px" prop="delayReasonId">
        <el-select
          v-model="form.delayReasonId"
          style="width: 60%"
          clearable
          placeholder="请选择延期原因分类"
          filterable
          multiple
          :multiple-limit="20"
        >
          <el-option
            v-for="item in delayReasonList"
            :key="item.code"
            :label="item.name"
            :value="Number(item.code)"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="原因" label-width="150px" prop="remark">
        <el-input
          v-model="form.remark"
          placeholder="请输入原因"
          clearable
          maxlength="200"
          style="width: 60%"
        ></el-input>
      </el-form-item>
    </el-form>
    <div slot="footer" class="dialog-footer">
      <el-button style="margin-right: 50px" @click="dilagHide">取消</el-button>
      <el-button style="margin-right: 250px" type="primary" @click="save">保存</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { delayMaintPlan } from "@/api/maintplan";
import { getBasicData } from "@/api/service";
export default {
  props: {
    visible: {
      type: Boolean,
      default: true
    }
  },
  data() {
    return {
      delayReasonList: [],
      form: {
        maintPlanIdList: null,
        dateRange: null,
        delayType: 1,
        delayDays: null,
        delayTime: null,
        remark: null,
        delayReasonId: null,
        delayReasons: null
      },
      rules: {
        delayDays: [
          { required: true, message: "请输入延期天数", trigger: "blur" },
          { pattern: /^[1-9]\d*$/, message: "请输入数字格式" }
        ],
        delayTime: [{ required: true, message: "请输入延期天数", trigger: "blur" }],
        delayReasonId: [{ required: true, message: "请选择延期原因分类", trigger: "blur" }]
      }
    };
  },
  methods: {
    onOpen(data) {
      this.form.maintPlanIdList = [data.id];
      this.form.dateRange = [data.startTime, data.expiredTime];
      // 加载延期原因分类数据
      getBasicData({ code: 24 }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.delayReasonList = res.d.data;
        }
      });
    },
    async save() {
      this.$refs.form.validate(async val => {
        if (!val) return;

        this.form.delayReasonIds = this.form.delayReasonId.join();

        let temp = "";
        this.form.delayReasonId.forEach(id => {
          var delayReason = this.delayReasonList.find(item => item.code == id);
          if (delayReason != null) {
            temp += delayReason.name + ",";
          }
        });

        this.form.delayReasons = temp.substring(0, temp.lastIndexOf(","));

        await delayMaintPlan(this.form).then(res => {
          if (res.m == 1 && res.d.bizCode == 1 && res.d.data) {
            this.$message({
              message: "提交成功！",
              type: "success"
            });
            var that = this;
            setTimeout(function () {
              that.$parent.getList();
            }, 300);
            this.dilagHide();
          } else {
            if (res.m == 1) {
              this.$message.error(res.d.msg);
            } else {
              this.$message.error("提交失败！");
            }

            console.log(res);
          }
        });
      });
    },
    dilagHide() {
      this.form = {
        maintPlanIdList: null,
        dateRange: null,
        delayType: 1,
        delayDays: null,
        delayTime: null,
        remark: null,
        delayReasonId: null,
        delayReasons: null
      };
      this.$emit("update:visible", false);
    },
    onTypeChange() {
      this.form.delayDays = null;
      this.form.delayTime = null;
    }
  }
};
</script>
