<template>
  <el-dialog :title="'流失情况'" :visible="visible" width="40%" :before-close="dilagHide">
    <el-form ref="form" :model="form" :rules="rules" label-width="150px" size="large">
      <el-form-item label="流失情况" prop="lossStatus">
        <el-radio-group v-model="form.lossStatus">
          <el-radio v-for="item in lossStatusOptions" :key="item.value" :label="item.value" :value="item.value">{{
            item.label }}</el-radio>
        </el-radio-group>
      </el-form-item>
      <template v-if="form.lossStatus === 2">
        <el-form-item label="流失时间" prop="lossTime">
          <el-date-picker v-model="form.lossTime" type="date" value-format="yyyy-MM-dd"></el-date-picker>
        </el-form-item>
        <el-form-item label="流失原因" prop="lossReason">
          <el-input v-model="form.lossReason" clearable placeholder=""></el-input>
        </el-form-item>
        <el-form-item label="流失原因分类" prop="lossTypeId">
          <el-select v-model="form.lossTypeId" placeholder="请选择具体分类" style="width: 30%" @change="selectLossTypeId">
            <el-option v-for="item in lossTypeOptions" :key="item.value" :label="item.label" :value="item.value" />
          </el-select>
          <el-input v-model="form.lossType" v-if="form.lossTypeId == 0" clearable class="mg-l-10" placeholder="请输入流失原因分类"
            style="width: 60%" maxlength="60" show-word-limit></el-input>
        </el-form-item>
        <el-form-item label="更换供应商" prop="thirdSupplier">
          <el-input v-model="form.thirdSupplier" clearable placeholder=""></el-input>
        </el-form-item>
      </template>

    </el-form>
    <div slot="footer" class="dialog-footer">
      <el-button style="margin-right: 50px" @click="dilagHide">取消</el-button>
      <el-button style="margin-right: 180px" type="primary" @click="save">确认</el-button>
    </div>
  </el-dialog>
</template>

<script>
import { getDetail, updateLossStatus } from "@/api/operate";
export default {
  props: {
    visible: {
      type: Boolean,
      default: true
    }
  },
  data() {
    return {
      lastQuery: null,
      lossStatusOptions: [
        {
          label: "未流失",
          value: 1
        },
        {
          label: "已流失",
          value: 2
        },
        {
          label: "潜在流失",
          value: 3
        }
      ],
      lossTypeOptions: [
        {
          label: "被收购",
          value: 1
        },
        {
          label: "倒闭",
          value: 2
        },
        {
          label: "更换供应商",
          value: 3
        },
        {
          label: "经营问题",
          value: 4
        },
        {
          label: "未知原因",
          value: 5
        },
        {
          label: "项目夭折",
          value: 6
        },
        {
          label: "资金断裂",
          value: 8
        },
        {
          label: "自建平台",
          value: 9
        },
        {
          label: "其他",
          value: 0
        }
      ],
      form: {
        id: null
      },
      rules: {
        lossReason: [{ max: 60, message: "长度不能超过60个字符", trigger: "blur" }],
        thirdSupplier: [{ max: 60, message: "长度不能超过60个字符", trigger: "blur" }]
      }
    };
  },
  mounted() { },
  methods: {
    async getDetail() {
      var req = {
        id: this.form.id
      };
      let res = await getDetail(req);
      this.form = res.d.data || {};
    },
    selectLossTypeId(lossTypeId) {
      let lossType = this.lossTypeOptions.find(item => item.value == lossTypeId);
      if (lossType.value != 0) {
        this.form.lossType = lossType.label;
      } else {
        this.form.lossType = "";
      }
    },
    onOpen(row, lastQuery) {
      this.form.id = row.id;
      this.lastQuery = lastQuery;
      this.getDetail();
    },
    save() {
      this.$refs.form.validate(async val => {
        if (!val) return;

        if (this.form.lossTime && this.form.lossTime.length <= 10) {
          this.form.lossTime += " 00:00:00";
        }

        updateLossStatus(this.form).then(res => {
          if (res.m == 1 && res.d.bizCode == 1) {
            this.$message({
              message: "成功！",
              type: "success"
            });
            this.$parent.getList(this.lastQuery);
            this.dilagHide();
          } else {
            this.$message.error("维护失败！");
          }
        });
      });
    },
    dilagHide() {
      this.form = this.$options.data().form;
      this.$emit("update:visible", false);
    }
  }
};
</script>
