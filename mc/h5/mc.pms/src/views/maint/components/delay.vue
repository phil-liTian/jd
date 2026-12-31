<template>
  <el-dialog :title="'申请延期'" :visible="visible" width="40%" :before-close="dilagHide">
    <el-form ref="form" :model="form" :rules="rules">
      <el-form-item label="维保生效时段" label-width="150px" prop="dateRange">
        <el-date-picker
          style="width: 80%"
          v-model="form.dateRange"
          type="daterange"
          range-separator="至"
          value-format="yyyy-MM-dd"
          disabled
        ></el-date-picker>
      </el-form-item>
      <el-form-item label="申请延期天数" label-width="150px" prop="delayDays">
        <el-input
          v-model="form.delayDays"
          placeholder="请输入天数"
          maxlength="4"
          clearable
          style="width: 80%"
        ></el-input>
        <span class="mg-l-10">天</span>
      </el-form-item>
      <el-form-item label="延期原因分类" label-width="150px" prop="delayReasonId">
        <el-select
          v-model="form.delayReasonId"
          style="width: 80%"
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
          style="width: 80%"
        ></el-input>
      </el-form-item>
    </el-form>
    <div slot="footer" class="dialog-footer">
      <el-button style="margin-right: 50px" @click="dilagHide">取消</el-button>
      <el-button style="margin-right: 180px" type="primary" @click="save">保存</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { delay } from "@/api/maint";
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
        maintId: 0,
        dateRange: null,
        delayDays: null,
        remark: null,
        delayReasonId: []
      },
      rules: {
        delayDays: [
          { required: true, message: "请输入延期天数", trigger: "blur" },
          { pattern: /^[1-9]\d*$/, message: "请输入数字格式" }
        ],
        delayReasonId: [{ required: true, message: "请选择延期原因分类", trigger: "blur" }]
      }
    };
  },
  methods: {
    onOpen(row) {
      this.form.maintIdList = [row.id];
      this.form.dateRange = [row.startTime, row.endTime];
      // 加载延期原因分类数据
      getBasicData({ code: 24 }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.delayReasonList = res.d.data;
        }
      });
    },
    save() {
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

        delay(this.form).then(res => {
          if (res.m == 1 && res.d.bizCode == 1 && res.d.data) {
            this.$message({
              message: "提交成功！",
              type: "success"
            });
            this.dilagHide();
          } else {
            this.$message.error("提交失败！");
            console.log(res);
          }
        });
      });
      var that = this;
      setTimeout(function () {
        that.$parent.getList();
      }, 300);
    },
    dilagHide() {
      this.form = {
        delayDays: null,
        remark: null,
        delayReasonId: []
      };
      this.$emit("update:visible", false);
    }
  }
};
</script>
