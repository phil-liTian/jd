<template>
  <div>
    <el-dialog
      :title="title"
      width="500px"
      :visible.sync="show"
      destroy-on-close
      :before-close="beforeClose"
    >
      <el-form
        label-position="right"
        label-width="80px"
        :model="formValue"
        :rules="rules"
        ref="formRef"
      >
        <el-form-item label="规则ID">
          <template> {{ formValue.id }} </template>
        </el-form-item>
        <el-form-item label="规则名称" prop="ruleName">
          <el-input :disabled="disabled" v-model="formValue.ruleName"></el-input>
        </el-form-item>
        <el-form-item label="项目业态" prop="categoryList">
          <div style="overflow: hidden; text-overflow: ellipsis; white-space: nowrap">
            {{ tagsInfo.text }}
          </div>
          <div @click="open" style="color: #409eff; cursor: pointer">
            已选择{{ formValue.categoryList.length }}个业态，管理>>
          </div>
        </el-form-item>
        <el-form-item label="发放比例" prop="amount">
          <div>
            <el-input :disabled="disabled" style="width: 100px" v-model="formValue.amount" />
            <span style="margin-left: 10px">元：{{ formValue.growthValue }}成长值</span>
          </div>
          <span style="font-size: 12px; color: #999999">发放计算时向下取整。</span>
        </el-form-item>
      </el-form>
      <div v-if="disabled">规则禁用确定后即时生效，且无法恢复，是否确定禁用？</div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="close">取 消</el-button>
        <el-button type="primary" @click="onSubmit" :loading="loading">确 定</el-button>
      </span>
    </el-dialog>
    <formatList
      :show.sync="childShow"
      :list="tagsList"
      :selectIds="selectIds"
      @ok="onOk"
    ></formatList>
  </div>
</template>
<script>
import { saveOrUpdate, getbaselist, changeStatus } from "@/api/memberpool";
import formatList from "./formatList.vue";

export default {
  data() {
    const categoryListRule = (rule, value, callback) => {
      if (this.formValue?.categoryList?.length === 0) {
        callback(new Error("请选择项目业态"));
        return;
      }
      callback();
    };
    const growthRule = (_, val, cb) => {
      if (!val) return cb(new Error("发放比例不能为空"));
      const reg = /^\d+(\.\d{1,2})?$/;
      if (!reg.test(val)) {
        cb(new Error("只能输入数字或者小数，小数点后最多两位"));
        return;
      }
      cb();
    };
    return {
      formValue: {
        categoryList: []
      },
      loading: false,
      selectIds: {},
      tagsList: [],
      childShow: false,
      tagsInfo: {
        leg: 0,
        text: ""
      },
      rules: {
        ruleName: { required: true, message: "请输入规则名称", trigger: "blur" },
        categoryList: { validator: categoryListRule, trigger: "blur", required: true },
        amount: { validator: growthRule, trigger: "blur", required: true }
      }
    };
  },
  components: { formatList },
  watch: {
    itemData: {
      handler(newV) {
        this.formValue = Object.assign({}, newV);
      }
    },
    show(v) {
      if (v) {
        this.getBaseList();
      }
    }
  },
  props: {
    disabled: {
      type: Boolean,
      default: false
    },
    title: {
      type: String,
      default: ""
    },
    show: {
      type: Boolean,
      default: false
    },
    itemData: {
      type: Object,
      default: () => {}
    },
    ruleType: {
      type: Number,
      required: true
    },
    id: {
      type: [String, Number],
      required: true
    }
  },
  methods: {
    beforeClose() {
      this.tagList = [];
      this.searchVal = "";
      this.$emit("update:show", false);
    },
    async onSubmit() {
      if (this.disabled) {
        // 禁用
        try {
          this.loading = true;
          const { bizCode, msg } = await changeStatus({
            id: this.formValue.id,
            operationStatus: 2
          });
          if (bizCode === 1) {
            this.$message.success("操作成功");
            this.$emit("update:show", false);
            this.$emit("refresh");
            return;
          }
          this.$message.error(msg || "操作失败");
        } finally {
          this.loading = false;
        }
      } else {
        this.$refs.formRef.validate(async valid => {
          if (valid) {
            try {
              this.loading = true;
              const { bizCode, msg } = await saveOrUpdate({
                ...this.formValue,
                groupId: this.$store.getters.groupId,
                memberPoolId: this.id,
                ruleType: this.ruleType
              });
              if (bizCode === 1) {
                this.$message.success("保存成功;");
                this.$emit("update:show", false);
                this.$emit("refresh");
                return;
              }
              this.$message.error(msg || "操作失败");
            } finally {
              this.loading = false;
            }
          }
        });
      }
    },
    close() {
      this.$emit("update:show", false);
    },
    onOk(data) {
      const set = new Set();
      this.formValue.categoryList = data.reduce((p, v) => {
        const arr = [];
        v.categorySimpleList.forEach(i => {
          if (i.isSelected) {
            arr.push(i.id);
            set.add(v.name);
          }
        });
        p = p.concat(arr);
        return p;
      }, []);
      this.tagsList = data;
      this.tagsInfo.leg = set.size;
      this.tagsInfo.text = [...set].join(",");
    },
    open() {
      if (this.disabled) return;
      this.childShow = true;
    },
    async getBaseList() {
      const { bizCode, data } = await getbaselist({
        businessPoolId: this.id,
        ruleType: this.ruleType
      });
      if (bizCode === 1) {
        const selectIds = {};
        this.formValue?.categoryList?.forEach(i => {
          selectIds[i] = true;
        });
        this.selectIds = selectIds;
        const set = new Set();
        data.forEach(item => {
          let idx = 0;
          item.categorySimpleList.forEach(child => {
            child.isSelected = !!selectIds[child.id];
            if (selectIds[child.id]) {
              child.bizStatus = 1;
              set.add(item.name);
            }
            if (child.isSelected && child.bizStatus === 1) {
              idx++;
            }
          });
          item.itemAll =
            idx === item.categorySimpleList.filter(i => i.bizStatus == 1).length && idx > 0;
        });
        this.tagsInfo.leg = set.size;
        this.tagsInfo.text = [...set].join(",");
        this.tagsList = data;
      }
    }
  },
  mounted() {}
};
</script>
