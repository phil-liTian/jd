<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>
          {{ this.$route.meta.title }}
        </h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-operation-box" style="border-top:none;">
          <el-button size="small" type="primary" @click="addMemberLevel" plain>新增等级</el-button>
        </div>
        <div class="mg-result-box">
          <el-row :gutter="16">
            <el-col :span="8">
              <el-tree
                :data="memberLevels"
                :highlight-current="true"
                node-key="id"
                :default-expanded-keys="defaultExpandedKeys"
                @node-click="handleNodeClick"
              ></el-tree>
            </el-col>
            <el-col :span="12" v-if="showEditForm">
              <el-form
                ref="memberlevelRef"
                :model="memberlevelModel"
                label-width="200px"
                size="large"
              >
                <el-form-item
                  label="所属商场"
                  prop="relatedMallName"
                  :rules="{ required: true, message: '请选择所属商场', trigger: 'blur' }"
                >
                  <el-select
                    v-model="memberlevelModel.relatedMallName"
                    filterable
                    allow-create
                    clearable
                    :disabled="memberlevelModel.isChild"
                    @change="handleMallChange"
                    placeholder="请选择"
                  >
                    <el-option
                      v-for="item in mallList"
                      :key="item.mallId"
                      :label="'[' + item.mallId + ']' + item.mallName"
                      :value="item.mallId"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
                <el-form-item
                  label="商场编码"
                  prop="relatedMallCode"
                  v-if="memberlevelModel.relatedMallName"
                  :rules="{ required: true, message: '请输入商场编码', trigger: 'blur' }"
                >
                  <el-input
                    placeholder="请输入商场编码"
                    :disabled="memberlevelModel.isChild"
                    v-model="memberlevelModel.relatedMallCode"
                  ></el-input>
                </el-form-item>
                <el-form-item
                  label="联系电话"
                  v-if="!memberlevelModel.isChild"
                  prop="contractMobiles"
                  class="wd-700"
                >
                  <el-tag
                    closable
                    :key="tag"
                    style="margin-right: 6px;"
                    v-for="tag in memberlevelModel.contractMobiles"
                    :disable-transitions="false"
                    @close="handleStyleTagClose(tag)"
                  >
                    {{ tag }}
                  </el-tag>
                  <el-input
                    style="width: 120px !important"
                    v-model="memberlevelModel.contractMobileTag"
                    ref="saveTagInput"
                    size="small"
                    @keyup.enter.native="handleStyleTagConfirm"
                    @blur="handleStyleTagConfirm"
                  >
                  </el-input>
                </el-form-item>
                <el-form-item
                  label="联系邮箱"
                  v-if="!memberlevelModel.isChild"
                  prop="contractEmails"
                  class="wd-700"
                >
                  <el-tag
                    closable
                    :key="tag"
                    style="margin-right: 6px;"
                    v-for="tag in memberlevelModel.contractEmails"
                    :disable-transitions="false"
                    @close="handleEmailTagClose(tag)"
                  >
                    {{ tag }}
                  </el-tag>
                  <el-input
                    style="width: 150px !important"
                    v-model="memberlevelModel.contractEmailTag"
                    ref="saveEmailInput"
                    size="small"
                    @keyup.enter.native="handleEmailTagConfirm"
                    @blur="handleEmailTagConfirm"
                  >
                  </el-input>
                </el-form-item>
                <div v-if="memberlevelModel.isChild">
                  <el-form-item
                    label="等级名称"
                    prop="cardTypeName"
                    :rules="{ required: true, message: '请输入等级名称', trigger: 'blur' }"
                  >
                    <el-input
                      placeholder="请输入等级名称"
                      v-model="memberlevelModel.cardTypeName"
                    ></el-input>
                  </el-form-item>
                  <el-form-item
                    label="等级代码"
                    prop="cardTypeCode"
                    :rules="{ required: true, message: '请输入等级代码', trigger: 'blur' }"
                  >
                    <el-input
                      placeholder="请输入等级代码"
                      v-model="memberlevelModel.cardTypeCode"
                    ></el-input>
                  </el-form-item>
                  <el-form-item
                    label="权重"
                    prop="weight"
                    :rules="{ required: true, message: '请输入权重', trigger: 'blur' }"
                  >
                    <el-input-number
                      v-model="memberlevelModel.weight"
                      :min="0"
                      :step="1"
                      :precision="0"
                    ></el-input-number>
                  </el-form-item>
                </div>
                <el-form-item style="margin-top: 20px">
                  <el-button size="medium" class="wd-80" type="primary" @click="submitForm()"
                    >保存</el-button
                  >
                  <el-button
                    size="medium"
                    v-if="memberlevelModel.cardLevelId"
                    class="wd-80"
                    @click="delLevelSetting()"
                    >删除</el-button
                  >
                </el-form-item>
              </el-form>
            </el-col>
          </el-row>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { MemberLevels, SaveMemberLevel, DelMemberLevel, memberLevel } from "@/api/taikoo-api";
import { getCurrentUserMallList } from "@/api/common";
export default {
  data() {
    return {
      selectNode: null,
      memberLevels: [],
      mallList: [],
      showEditForm: false,
      memberlevelModel: {
        id: 0,
        notNewMall: true,
        relatedMallCode: null,
        relatedMallName: null,
        weight: 0,
        contractEmails: [],
        contractEmailTag: null
      },
      defaultExpandedKeys:[]
    };
  },
  methods: {
    handleStyleTagClose(tag) {
      this.memberlevelModel.contractMobiles.splice(
        this.memberlevelModel.contractMobiles.indexOf(tag),
        1
      );
    },
    handleStyleTagConfirm() {
      let inputValue = this.memberlevelModel.contractMobileTag;
      if (this.memberlevelModel.contractMobiles == null) this.memberlevelModel.contractMobiles = [];
      if (inputValue) {
        this.memberlevelModel.contractMobiles.push(inputValue);
        this.memberlevelModel.contractMobileTag = "";
      }
    },
    handleEmailTagClose(tag) {
      this.memberlevelModel.contractEmails.splice(
        this.memberlevelModel.contractEmails.indexOf(tag),
        1
      );
    },
    handleEmailTagConfirm() {
      let inputValue = this.memberlevelModel.contractEmailTag;
      if (this.memberlevelModel.contractEmails == null) this.memberlevelModel.contractEmails = [];
      if (inputValue) {
        this.memberlevelModel.contractEmails.push(inputValue);
        this.memberlevelModel.contractEmailTag = "";
      }
    },
    async handleNodeClick(data) {
      console.log(data);
      this.selectNode = data;
      this.showEditForm = false;
      this.memberlevelModel = {
        id: 0,
        notNewMall: true,
        relatedMallCode: null,
        relatedMallName: null,
        isChild: false,
        weight: 0,
        contractMobiles: [],
        contractMobileTag: null,
        contractEmails: [],
        contractEmailTag: null
      };
      // 父节点只能新增,子节点只能编辑
      // if (data.children == null || data.children.length == 0) {
      // }
      // 子节点编辑
      await this.loadMemberLevel(0);
      this.showEditForm = true;
    },
    async loadMemberLevel(add) {
      let shopId = this.selectNode.id;
      let cardLevelId = null;
      if (this.selectNode.parentId) {
        shopId = this.selectNode.parentId;
        cardLevelId = this.selectNode.id;
      }
      this.memberlevelModel.shopId = shopId;
      let res = await memberLevel({ shopId: shopId, cardLevelId: cardLevelId });
      if (res.m == 1 && res.d.data != null) {
        this.memberlevelModel = res.d.data;
        this.memberlevelModel.isChild = add == 1 || res.d.data.cardLevelId != null;
      }
      console.log(this.memberlevelModel);
    },
    async addMemberLevel() {
      if (this.selectNode == null) {
        this.$message.error("请选择要新增的节点");
        return;
      }
      if (this.selectNode.relatedMall == false) {
        this.$message.error("需先关联商场,在维护等级");
        return;
      }
      if (this.selectNode.parentId != null && this.selectNode.parentId > 0) {
        this.$message.error("只能基于项目节点新增卡级");
        return;
      }
      await this.loadMemberLevel(1);
      this.showEditForm = true;
    },
    async loadMemberLevels() {
      let level_res = await MemberLevels({});
      this.memberLevels = level_res.d?.data;

      let mall_res = await getCurrentUserMallList({});
      this.mallList = mall_res.d?.data;
    },
    handleMallChange(e) {
      this.memberlevelModel.relatedMallCode = null;
      this.memberlevelModel.notNewMall = this.mallList.some(option => option.mallId === e);

      if (this.memberlevelModel.notNewMall) {
        this.memberlevelModel.relatedMallCode = e;
        const matchedItem = this.mallList.find(option => option.mallId === e);
        if (matchedItem) {
          this.memberlevelModel.relatedMallName = matchedItem.mallName;
        }
      }
    },
    submitForm() {
      this.$refs["memberlevelRef"].validate(valid => {
        if (valid) {
          var mall = this.mallList.find(
            option => option.mallId === this.memberlevelModel.relatedMallCode
          );
          if (mall) {
            this.memberlevelModel.relatedMallName = mall.mallName;
          }
          console.log(this.memberlevelModel);

          SaveMemberLevel(this.memberlevelModel).then(async res => {
            if (res.m === 1 && res.d.data) {
              this.$message.success("保存成功");
              await this.loadMemberLevels();
              this.showEditForm = false;
            } else {
              this.$message.error(res.e || res.d.msg);
            }
            this.defaultExpandedKeys = [this.memberlevelModel.shopId]
          });
        } else {
          return false;
        }
      });
    },
    delLevelSetting() {
      this.$confirm(`确认删除该卡级${this.memberlevelModel.cardTypeName}？`, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        DelMemberLevel({
          shopId: this.memberlevelModel.shopId,
          cardLevelId: this.memberlevelModel.cardLevelId
        }).then(async res => {
          if (res.m === 1 && res.d.data) {
            this.$message.success("删除成功");
            await this.loadMemberLevels();
            this.showEditForm = false;
          } else {
            this.$message.error(res.e || res.d.msg);
          }
        });
      });
    }
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  async mounted() {
    await this.loadMemberLevels();
  }
};
</script>

<style scoped>
.el-select,
.el-input {
  width: 60% !important;
}
</style>
