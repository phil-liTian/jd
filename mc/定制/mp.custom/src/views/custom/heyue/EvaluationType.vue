<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="searchList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="分类名称">
                  <el-input
                    v-model="searchData.name"
                    autocomplete="off"
                    placeholder="请输入分类名称"
                    style="width: 80%"
                  ></el-input>
                </el-form-item>
              </el-col>
               <el-col :span="8">
                <el-form-item label="说明">
                  <el-input
                    v-model="searchData.explain"
                    autocomplete="off"
                    placeholder="请输入分类说明"
                    style="width: 80%"
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="edit()" type="primary">新增</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="id" width="100" label="ID"></el-table-column>

          <el-table-column prop="typeName" label="分类名称"></el-table-column>
          <el-table-column prop="weights" label="权重"></el-table-column>
          <el-table-column prop="explain" label="说明"></el-table-column>

          <el-table-column prop="applyTimeStr" width="280" label="最后修改人/修改时间">
            <template slot-scope="{ row }">
              <span> 【{{ row.updator }}】{{ row.updateTime }} </span>
            </template>
          </el-table-column>
          <el-table-column prop="applyTimeStr" label="操作">
            <template slot-scope="{ row }">
              <el-button @click="edit(row)" type="text" size="small">编辑</el-button>
              <el-button @click="del(row.id)" type="text" size="small">删除</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
      <el-dialog title="编辑分类" :visible.sync="showEdit" width="30%">
        <el-form label-position="right" label-width="130px" :model="formData">
          <el-form-item label="分类名称">
            <el-input
              v-model="formData.typeName"
              autocomplete="off"
              placeholder="请输入分类名称"
              style="width: 80%"
            ></el-input>
          </el-form-item>

          <el-form-item label="权重" prop="weights">
            <el-input-number
              style="width: 80%"
              :controls="false"
              placeholder="请输入权重"
              v-model="formData.weights"
              :min="0"
            ></el-input-number>
          </el-form-item>
          <el-form-item label="说明" prop="explain">
            <el-input
              type="textarea"
              style="width: 80%"
              :controls="false"
              placeholder="请输入说明"
              v-model="formData.explain"
              :min="0"
            ></el-input>
          </el-form-item>
        </el-form>

        <div slot="footer" class="dialog-footer">
          <el-button @click="showEdit = false">取 消</el-button>
          <el-button type="primary" @click="save">确 定</el-button>
        </div>
      </el-dialog>
    </div>
  </div>
</template>
<script>
import customTable from "@/components/customTableV2";

import { mapGetters } from "vuex";
import { evaluationTypeList, saveEvaluationType, delEvaluationType } from "@/api/heyue-api";

export default {
  components: {
    customTable
  },
  data() {
    return {
      formData: {
        explain: null,
        id: null,
        typeName: null,
        weights: null
      },
      searchData: {
        name: null,
        explain:null
      },
      showEdit: false
    };
  },
  computed: {
    ...mapGetters(["mallid"])
  },
  methods: {
    searchList: evaluationTypeList,
    edit(row) {
      if (row) {
        this.formData = row;
      } else {
        this.formData = {
          explain: null,
          id: null,
          typeName: null,
          weights: null
        };
      }
      this.showEdit = true;
    },
    del(id) {
      this.$confirm("是否删除标签?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          delEvaluationType({ id: id }).then(res => {
            if (res.d.data) {
              this.$refs.customTab.getList();
              this.$message({
                type: "success",
                message: "删除成功!"
              });
            } else {
              this.$message.error(res.e);
            }
          });
        })
        .catch(() => {
          this.$message({
            type: "info",
            message: "已取消删除"
          });
        });
    },
    save() {
      saveEvaluationType(this.formData).then(res => {
        if (res.d.data) {
          this.showEdit = false;
          this.$refs.customTab.getList();
          this.$message({
            message: "保存成功",
            type: "success"
          });
        }
      });
    }
  }
};
</script>
