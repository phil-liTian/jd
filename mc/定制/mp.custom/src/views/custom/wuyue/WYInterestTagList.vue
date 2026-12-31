<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="WYInterestTagList">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="5">
                <el-form-item label="标题" prop="Title">
                  <el-input type="Title" v-model="searchData.Title" autocomplete="off"></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="5">
                <el-form-item label="副标题" prop="Title">
                  <el-input
                    type="SubTitle"
                    v-model="searchData.SubTitle"
                    autocomplete="off"
                  ></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="add()" type="primary">新增</el-button>
          <el-button plain size="small" @click="ShowGatherConfig()" type="primary"
            >开始相遇配置</el-button
          >
          <el-button plain size="small" @click="gotoBanner()" type="primary"
            >Banner图配置</el-button
          >
          <el-button plain size="small" @click="gotoInterestTag()" type="primary"
            >用户兴趣标签</el-button
          >
        </template>
        <template #TableContent>
          <el-table-column prop="ID" label="ID"></el-table-column>
          <el-table-column prop="Title" label="标题"></el-table-column>
          <el-table-column prop="SubTitle" label="副标题"></el-table-column>
          <el-table-column prop="ImgPath" label="图片">
            <template slot-scope="{ row }">
              <img :src="formatImgUrl(row.ImgPath, 82, 108)" />
            </template>
          </el-table-column>
          <el-table-column sortable prop="Weight" label="权重"></el-table-column>
          <el-table-column prop="CreateTime" width="280" label="创建时间">
            <template slot-scope="{ row }">
              <span>{{ row.CreateTime }}&nbsp;{{ row.Creator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="UpdateTime" width="280" label="最后修改">
            <template slot-scope="{ row }">
              <span>{{ row.UpdateTime }}&nbsp;{{ row.Updator }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="add(row)">编辑</el-button>
              <el-button type="text" size="small" @click="del(row)">删除</el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>
    </div>

    <el-dialog :title="'新增'" :visible.sync="addVisible" width="800px">
      <el-form :model="addModel" :rules="rules" ref="addModel" label-width="100px" class="addModel">
        <el-form-item label="标题">
          <el-input v-model="addModel.Title"></el-input>
        </el-form-item>
        <el-form-item label="副标题">
          <el-input v-model="addModel.SubTitle"></el-input>
        </el-form-item>
        <el-form-item label="图片">
          <customUpload
            :height="108"
            :width="82"
            :ShowSty="{ width: 82, height: 108 }"
            fKey="ImgPath"
            v-model="addModel"
          ></customUpload>
        </el-form-item>
        <el-form-item label="权重">
          <el-input-number v-model="addModel.Weight" controls-position="right"></el-input-number>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="btnsave">确 认</el-button>
      </div>
    </el-dialog>
    <el-dialog :title="'开始相遇'" :visible.sync="ShowGatherConfigVisible" width="800px">
      <el-form
        :model="GatherConfig"
        :rules="rules"
        ref="GatherConfig"
        label-width="100px"
        class="GatherConfig"
      >
        <el-form-item label="顶部内容">
          <el-input
            type="textarea"
            :rows="6"
            placeholder="请输入内容"
            v-model="GatherConfig.Content"
          >
          </el-input>
          <!-- <quill-editor class="wd-600" :height="220" v-model="GatherConfig.Content"></quill-editor> -->
        </el-form-item>
        <el-form-item label="图片">
          <customUpload
            :height="480"
            :width="480"
            :ShowSty="{ width: 240, height: 240 }"
            fKey="QRCode"
            v-model="GatherConfig"
          ></customUpload>
        </el-form-item>
        <el-form-item label="底部提示">
          <el-input v-model="GatherConfig.Tip"></el-input>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="btnsaveGatherConfig">确 认</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import customTable from "@/components/customTable";
import customUpload from "@/components/customUpload";
// import QuillEditor from "@/components/QuillEditor";

import { formatImgUrl } from "@/utils";
import {
  WYInterestTagList,
  SaveWYInterestTag,
  DelWYInterestTag,
  SaveGatherConfig,
  getGatherConfigByMall
} from "@/api/wuyeu-api";
import { mapGetters } from "vuex";
export default {
  components: {
    customUpload,
    // QuillEditor,
    customTable
  },
  data() {
    return {
      rules: {},
      addModel: {
        ID: 0,
        Title: null,
        SubTitle: null,
        ImgPath: null,
        Weight: 0
      },
      GatherConfig: {},
      addVisible: false,
      ShowGatherConfigVisible: false,
      searchData: {
        Title: null,
        SubTitle: null,
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        }
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    WYInterestTagList: WYInterestTagList,
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    btnsave() {
      SaveWYInterestTag(this.addModel).then(res => {
        if (res.d) {
          this.$refs.customTab.getList();
          this.$message.success("保存成功");
          this.addVisible = false;
          this.addModel = {
            ID: 0,
            Title: null,
            SubTitle: null,
            ImgPath: null,
            Weight: 0
          };
        }
      });
    },
    add(row) {
      if (row) {
        this.addModel = row;
      }
      this.addVisible = true;
    },
    del(row) {
      let then = this;
      then
        .$confirm("是否删除该兴趣标签?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
        .then(() => {
          DelWYInterestTag({ ID: row.ID }).then(res => {
            if (res.d) {
              then.$message({
                type: "success",
                message: "删除成功!"
              });
              this.$refs.customTab.getList();
            }
          });
        })
        .catch(() => {});
    },
    ShowGatherConfig() {
      this.ShowGatherConfigVisible = true;
      getGatherConfigByMall({}).then(res => {
        this.GatherConfig = res.d;
        if (!this.GatherConfig.Content) {
          this.GatherConfig.Content =
            "建邺吾悦让我们彼此相遇\n共同的兴趣成为我们沟通的桥梁\n缘分就在这一刻悄然产生\n扫一扫，让我们遇到更美好的“他/她”";
        }
      });
    },
    btnsaveGatherConfig() {
      let that = this;
      SaveGatherConfig(that.GatherConfig).then(res => {
        if (res.d) {
          that.$message.success("保存成功");
          this.ShowGatherConfigVisible = false;
        }
      });
    },
    gotoBanner() {
      window.open("BannerConfig?mallID=" + this.mallId);
    },
    gotoInterestTag() {
      window.open("InterestTag?mallID=" + this.mallId);
    }
  }
};
</script>
<style scoped>
.top20 {
  margin-top: 20px;
}
.max {
  width: 100%;
}
.center {
  text-align: center;
}
.addModel,
.GatherConfig {
  width: 60%;
}
.Imslink {
  float: left;
  position: absolute;
  margin-left: 7px;
}
</style>
