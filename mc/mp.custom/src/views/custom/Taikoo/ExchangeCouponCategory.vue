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
          <el-button size="small" type="primary" @click="addCategory" plain>新增兑券分类</el-button>
        </div>
        <div class="mg-result-box">
          <el-row :gutter="16">
            <el-col :span="8">
              <el-tree
                :data="exchangeCategorys"
                :highlight-current="true"
                node-key="id"
                :default-expanded-keys="defaultExpandedKeys"
                @node-click="handleNodeClick"
              ></el-tree>
            </el-col>
            <el-col :span="12" v-if="showEditForm">
              <el-form ref="categoryRef" :model="categoryModel" label-width="200px" size="large">
                <el-form-item
                  label="分类级别"
                  prop="level"
                  :rules="{ required: true, message: '请选择分类级别', trigger: 'blur' }"
                >
                  <el-select
                    v-model="categoryModel.level"
                    :disabled="categoryModel.id > 0"
                    placeholder="请选择"
                  >
                    <el-option label="一级分类" :value="1"></el-option>
                    <el-option label="二级分类" :value="2"></el-option>
                  </el-select>
                </el-form-item>
                <el-form-item
                  label="一级分类"
                  v-if="categoryModel.level == 1"
                  prop="categoryName"
                  :rules="{ required: true, message: '请输入一级分类', trigger: 'blur' }"
                >
                  <el-input v-model="categoryModel.categoryName"></el-input>
                </el-form-item>
                <el-form-item
                  label="是否是合作方"
                  v-if="categoryModel.level == 1"
                  prop="relatedMall"
                >
                  <el-switch
                    :value="!categoryModel.relatedMall"
                    @input="updateRelatedMall"
                  ></el-switch>
                </el-form-item>
                <div v-if="categoryModel.level == 2">
                  <el-form-item
                    label="一级分类"
                    prop="parentId"
                    :rules="{ required: true, message: '请输入一级分类', trigger: 'blur' }"
                  >
                    <el-select
                      v-model="categoryModel.parentId"
                      @change="categoryChange"
                      placeholder="请选择"
                    >
                      <el-option
                        v-for="item in exchangeCategorys"
                        :key="item.id"
                        :label="item.label"
                        :value="parseInt(item.id)"
                      >
                      </el-option>
                    </el-select>
                  </el-form-item>
                  <el-form-item
                    label="二级分类"
                    prop="categoryName"
                    :rules="{ required: true, message: '请输入二级分类', trigger: 'blur' }"
                  >
                    <el-input
                      placeholder="请输入二级分类"
                      v-model="categoryModel.categoryName"
                    ></el-input>
                  </el-form-item>
                  <!-- <el-form-item label="是否关联商场" prop="relatedMall">
                    <el-switch v-model="categoryModel.relatedMall"></el-switch>
                  </el-form-item> -->
                  <el-form-item
                    label="关联商场"
                    v-if="categoryModel.relatedMall"
                    prop="relatedId"
                    :rules="{ required: true, message: '请选择关联商场', trigger: 'blur' }"
                  >
                    <el-select v-model="categoryModel.relatedId" placeholder="请选择">
                      <el-option
                        v-for="item in mallList"
                        :key="item.id"
                        :label="item.label"
                        :value="parseInt(item.id)"
                      >
                      </el-option>
                    </el-select>
                  </el-form-item>
                  <!-- <el-form-item label="是否在列表展示" prop="show">
                    <el-switch v-model="categoryModel.show"></el-switch>
                  </el-form-item> -->
                  <div v-if="!categoryModel.relatedMall">
                    <el-form-item
                      label="合作方名称"
                      prop="partner.name"
                      :rules="{ required: true, message: '请输入合作方名称', trigger: 'blur' }"
                    >
                      <el-input v-model="categoryModel.partner.name"></el-input>
                    </el-form-item>
                    <el-form-item
                      label="合作方代码"
                      prop="partner.code"
                      :rules="{ required: true, message: '请输入合作方代码', trigger: 'blur' }"
                    >
                      <el-input v-model="categoryModel.partner.code"></el-input>
                    </el-form-item>
                    <el-form-item
                      label="封面图"
                      prop="partner.coverImageUrl"
                      :rules="[{ required: true, message: '请上传封面图片', trigger: 'change' }]"
                    >
                      <customUpload
                        :Iconfontsize="48"
                        :ShowSty="listImgSty"
                        :tipwidth="'320px'"
                        :checkTip="'仅支持上传png/jpg/jpeg图片，且不可超过2MB'"
                        fKey="coverImageUrl"
                        v-model="categoryModel.partner"
                      >
                      </customUpload>
                    </el-form-item>
                    <el-form-item label="合作方概要" prop="partner.overview">
                      <el-input
                        type="textarea"
                        :rows="2"
                        placeholder="请输入合作方概要"
                        v-model="categoryModel.partner.overview"
                      >
                      </el-input>
                    </el-form-item>
                    <el-form-item label="合作方描述" prop="partner.introduction">
                      <!-- <quill-editor
                        id="introduction"
                        ref="text"
                        :value="categoryModel.partner.introduction"
                        v-model="categoryModel.partner.introduction"
                        class="myQuillEditor"
                      /> -->
                       <el-input
                        type="textarea"
                        :rows="6"
                        placeholder="请输入合作方概要"
                        v-model="categoryModel.partner.introduction"
                      >
                      </el-input>
                    </el-form-item>
                  </div>
                </div>

                <el-form-item
                  label="权重"
                  prop="weight"
                  :rules="{ required: true, message: '请输入权重', trigger: 'blur' }"
                >
                  <el-input-number
                    v-model="categoryModel.weight"
                    :min="0"
                    :step="1"
                    :precision="0"
                  ></el-input-number>
                </el-form-item>

                <el-form-item style="margin-top: 20px">
                  <el-button size="medium" class="wd-80" type="primary" @click="submitForm()"
                    >保存</el-button
                  >
                  <el-button
                    size="medium"
                    v-if="categoryModel.id > 0"
                    class="wd-80"
                    @click="delCategory()"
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
import customUpload from "@/components/customUploadV3";
import QuillEditor from "@/components/QuillEditor";

import {
  MemberLevels,
  CategoryList,
  SaveCategory,
  DelCategory,
  CategoryDetail
} from "@/api/taikoo-api";

export default {
  components: {
    customUpload,
    QuillEditor
  },
  data() {
    return {
      listImgSty: { width: 300, height: 148 },
      selectNode: null,
      exchangeCategorys: [],
      showEditForm: false,
      defaultExpandedKeys:[],
      categoryModel: {
        id: 0,
        weight: 0,
        show: true,
        parentId: null,
        relatedMall: false,
        relatedId: null,
        partner: { name: null, code: null,overview:null, introduction: null, coverImageUrl: null }
      },
      relatedMall: false
    };
  },
  methods: {
    updateRelatedMall(value) {
      this.categoryModel.relatedMall = !value;
    },
    categoryChange(e) {
      this.relatedMall = this.exchangeCategorys.filter(f => f.id == e)[0].relatedMall;
      this.categoryModel.relatedMall = this.relatedMall;
    },
    async handleNodeClick(data, node) {
      this.relatedMall = false;
      if (node.parent && !Array.isArray(node.parent.data)) {
        this.relatedMall = node.parent.data.relatedMall;
      }
      this.selectNode = data;
      this.showEditForm = false;
      this.categoryModel = {
        id: 0,
        weight: 0,
        parentId: null,
        show: true,
        relatedMall: this.relatedMall,
        relatedId: null,
        partner: { name: null, code: null,overview:null, introduction: null, coverImageUrl: null }
      };
      // 父节点只能新增,子节点只能编辑
      await this.loadCategory();
      this.showEditForm = true;
    },
    async loadCategory() {
      // 异步调用 CategoryDetail 函数，传入当前选中节点的 id
      let res = await CategoryDetail({ id: this.selectNode.id });

      // 检查请求是否成功（m === 1）且返回的数据不为空
      if (res.m == 1 && res.d.data != null) {
        // 注释掉的代码：将 relatedMall 赋值给返回数据的 relatedMall 属性
        // res.d.data.relatedMall = this.relatedMall
        if (res.d.data.partner == null) {
          res.d.data.partner = { name: null,overview:null, code: null, introduction: null, coverImageUrl: null };
        }
        // 将返回的数据赋值给 categoryModel
        this.categoryModel = res.d.data;
        console.log(this.categoryModel);
      }
    },
    async addCategory() {
      this.categoryModel = {
        id: 0,
        weight: 0,
        show: true,
        relatedMall: false,
        partner: { name: null, code: null,overview:null, introduction: null, coverImageUrl: null }
      };
      this.showEditForm = true;
    },
    async loadCategoryList() {
      let level_res = await CategoryList({});
      this.exchangeCategorys = level_res.d?.data;

      let mall_res = await MemberLevels({});
      this.mallList = mall_res.d?.data;
    },
    submitForm() {
      this.$refs["categoryRef"].validate(valid => {
        if (valid) {
          console.log(this.categoryModel);
          if (this.categoryModel.level == 2 && this.categoryModel.relatedMall) {
            var mall = this.mallList.find(option => option.id == this.categoryModel.relatedId);
            this.categoryModel.relatedName = mall?.label;
          }

          SaveCategory(this.categoryModel).then(async res => {
            if (res.m === 1 && res.d.data) {
              this.$message.success("保存成功");
              await this.loadCategoryList();
              this.showEditForm = false;
            } else {
              this.$message.error(res.e || res.d.msg);
            }
            this.defaultExpandedKeys=[this.categoryModel.parentId?this.categoryModel.parentId:this.categoryModel.id]
          });
        } else {
          return false;
        }
      });
    },
    delCategory() {
      this.$confirm(`确认删除该分类？`, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        DelCategory({
          Id: this.categoryModel.id
        }).then(async res => {
          if (res.m === 1 && res.d.data) {
            this.$message.success("删除成功");
            await this.loadCategoryList();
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
    await this.loadCategoryList();
  }
};
</script>

<style scoped>
.el-select,
.el-input {
  width: 60% !important;
}
</style>
