<template>
  <div class="box">
    <div class="title">
      成长值根据消费场景实时发放，根据场景关系配置发放对应账户下的成长值，删除场景配置不影响已发放的成长值，新增场景值仅对后续新增的成长值发放生效
    </div>
    <div class="item-table-box">
      <base-table
        title="消费成长值"
        :categoryMap="categoryMap1"
        :id="id"
        :ruleType="1"
      ></base-table>
      <div class="bottom">
        <div class="item">
          消费类成长值有效期
          <span>发放后次月起，第</span>
          <el-input
            v-model="submitData.consumeExpiredMonth"
            style="width: 60px; margin: 0 10px"
            @input="v => filterNumber(v, submitData, 'consumeExpiredMonth')"
          />
          <span>个月月底过期。</span>
        </div>
        <div class="item">
          消费场景
          <el-select
            v-model="submitData.consumeSceneList"
            multiple
            placeholder="请选择"
            style="margin-left: 10px; width: 70%"
          >
            <el-option
              v-for="item in submitData.basicDataDTOList"
              :key="item.value"
              :label="item.label"
              :value="item.value"
              :disabled="item.disabled"
            />
          </el-select>
          <!-- <el-input v-model="submitData.consumeSceneList" style="margin-left: 10px; width: 70%" /> -->
        </div>
      </div>
    </div>
    <div class="item-table-box">
      <base-table
        title="不动产成长值"
        :categoryMap="categoryMap2"
        :id="id"
        :ruleType="2"
      ></base-table>
      <div class="bottom">
        <div class="item">
          不动产类成长值有效期
          <span>发放后次月起，第</span>
          <el-input
            v-model="submitData.assetExpiredMonth"
            style="width: 60px; margin: 0 10px"
            @input="v => filterNumber(v, submitData, 'assetExpiredMonth')"
          />
          <span>个月月底过期。</span>
        </div>
        <div class="item">
          消费场景
          <el-select
            v-model="submitData.assetSceneList"
            multiple
            placeholder="请选择"
            style="margin-left: 10px; width: 70%"
          >
            <el-option
              v-for="item in submitData.basicDataDTOList"
              :key="item.value"
              :label="item.label"
              :value="item.value"
              :disabled="item.disabled"
            />
          </el-select>
          <!-- <el-input v-model="submitData.assetSceneList" style="margin-left: 10px; width: 70%" /> -->
        </div>
      </div>
    </div>
    <div class="item-table-box" style="border: 0px">
      <div class="table-title">
        <div>成长值规则</div>
      </div>
      <div class="editor">
        <div class="label">成长值发放规则说明</div>
        <div style="flex: 1">
          <quill-editor
            v-model="submitData.remark"
            style="width: 100%; height: 400px"
          ></quill-editor>
          <div>
            <el-button type="primary" size="medium" @click="onSubmit">提交</el-button>
            <el-button size="medium">取消</el-button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
// import growthForm from "./growthForm.vue";
import QuillEditor from "../editor/index.vue";
import { mapGetters } from "vuex";
import { settingPage, getbaselist, settingSaveOrUpdate } from "@/api/memberpool";
import baseTable from "./baseTable.vue";

export default {
  name: "GrowthValue",
  components: { QuillEditor, baseTable },
  data() {
    return {
      submitData: {
        consumeExpiredMonth: "",
        consumeSceneList: [],
        assetExpiredMonth: "",
        assetSceneList: [],
        remark: "",
        basicDataDTOList: []
      },
      categoryMap1: {},
      categoryMap2: {},
      title: ""
    };
  },
  props: ["id"],
  computed: {
    ...mapGetters(["groupId", "projectId"]),
    styles() {
      return {
        "font-weight": "bold"
      };
    }
  },
  methods: {
    filterNumber(v, target, key) {
      target[key] = v.replace(/[^0-9]/g, "");
    },
    // 提交
    async onSubmit() {
      const totals = {
        consumeExpiredMonth: "消费类成长值有效期不能为空",
        consumeSceneList: "消费场景不能为空,",
        assetExpiredMonth: "不动产类成长值有效期不能为空",
        assetSceneList: "不动产场景不能为空,"
      };
      for (const k in totals) {
        const data = this.submitData[k];
        if (data?.length === 0) return this.$message.error(totals[k]);
      }
      const arr1 = this.submitData.consumeSceneList || [];
      const arr2 = this.submitData.assetSceneList || [];
      for (let k = 0; k < arr1.length; k++) {
        const item = arr1[k];
        if (arr2.includes(item)) {
          this.$message.error("消费场景和不动产场景不能重复选择");
          return;
        }
      }
      const params = {
        ...this.submitData,
        groupId: this.groupId,
        memberPoolId: this.id
      };
      delete params.basicDataDTOList;
      const { bizCode, msg } = await settingSaveOrUpdate(params);
      if (bizCode === 1) {
        this.$message.success("操作成功");
      } else {
        this.$message.error(msg || "操作失败");
      }
    },
    async getCategoryList(ruleType) {
      const { bizCode, data } = await getbaselist({ businessPoolId: this.id, ruleType });
      if (bizCode === 1) {
        const obj = {};
        data.forEach((item, idx) => {
          item.categorySimpleList.forEach(child => {
            obj[child.id] = item.name; // 子类id => 父类name
          });
        });
        if (ruleType === 1) this.categoryMap1 = obj;
        else this.categoryMap2 = obj;
      }
    },
    async getPageList() {
      const params = {
        memberPoolId: this.id,
        groupId: this.groupId,
        projectId: this.projectId
      };
      const { bizCode, data } = await settingPage(params);
      if (bizCode === 1) {
        data.basicDataDTOList = data.basicDataDTOList.map(i => {
          return {
            label: i.desc,
            value: +i.code,
            disabled: i.bizStatus === 2
          };
        });
        this.submitData = data;
      }
    }
  },
  mounted() {
    this.getCategoryList(1);
    this.getCategoryList(2);
    this.getPageList();
  }
};
</script>

<style lang="scss" scoped>
.box {
  max-width: 1500px;
}
.title {
  color: #999999;
}
.item-table-box {
  padding-bottom: 10px;
  -bottom: 1px solid #999999;
  margin-bottom: 10px;
  .table-title {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin: 10px 0;
    div:first-child {
      font-size: 20px;
      font-weight: bold;
    }
  }
  .bottom {
    .item {
      display: flex;
      align-items: center;
      margin: 20px 0;
      span:first-child {
        margin-left: 10px;
      }
      span {
        color: #999999;
      }
    }
  }
  .editor {
    display: flex;
    .label {
      flex-shrink: 0;
      margin-right: 10px;
    }
  }
}
</style>
