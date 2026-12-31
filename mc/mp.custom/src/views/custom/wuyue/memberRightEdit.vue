<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <el-form :model="entity" :rules="rules" ref="entity" label-width="120px" class="form">
        <el-form-item label="权益名称" prop="RightTitle">
          <el-input v-model="entity.RightTitle" placeholder="请输入权益名称"></el-input>
        </el-form-item>
        <el-form-item label="外链权益" prop="IsLink">
          <el-switch v-model="entity.IsLink"> </el-switch>
        </el-form-item>
        <el-form-item v-show="entity.IsLink" label="外链地址" prop="LinkUrl">
          <el-input v-model="entity.LinkUrl" placeholder="请输入外链地址"></el-input>
        </el-form-item>

        <el-form-item label="权重" prop="Weight">
          <el-input-number v-model="entity.Weight" :min="1" label="请输入权重"></el-input-number>
        </el-form-item>
        <el-form-item label="灰图" prop="GreyDiagram">
          <custom-upload
            :height="80"
            :width="80"
            :ShowSty="{
              width: 80,
              height: 80
            }"
            fKey="GreyDiagram"
            v-model="entity"
          ></custom-upload>
        </el-form-item>
        <el-form-item label="升级图标" prop="UpDiagram">
          <custom-upload
            :height="80"
            :width="80"
            :ShowSty="{
              width: 80,
              height: 80
            }"
            fKey="UpDiagram"
            v-model="entity"
          ></custom-upload>
        </el-form-item>
        <el-form-item label="等级" prop="MallCards">
          <el-select
            @change="CardChange"
            :style="{ width: '100%' }"
            v-model="selectCardList"
            multiple
            placeholder="请选择"
          >
            <el-option v-for="item in CardList" :key="item.ID" :label="item.Title" :value="item.ID">
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item v-show="entity.MallCards.length > 0" prop="Name">
          <el-row :gutter="20" v-for="(item, index) in entity.MallCards" :key="index">
            <el-col :span="3">{{ item.CardTitle }}</el-col>
            <el-col :span="8"><img :src="formatImgUrl(item.CardImg, 220, 100)" /></el-col>
            <el-col :span="12">
              <custom-upload
                :height="80"
                :width="80"
                :ShowSty="{
                  width: 80,
                  height: 80
                }"
                fKey="MemberRightIcon"
                v-model="entity.MallCards[index]"
              ></custom-upload>
            </el-col>
          </el-row>
        </el-form-item>
        <el-form-item label="说明" prop="Explain">
          <quill-editor :height="220" v-model="entity.Explain"></quill-editor>
        </el-form-item>
        <el-form-item>
          <el-button @click="Save" type="primary">提交</el-button>
          <el-button @click="CancleForm()">取消</el-button>
        </el-form-item>
      </el-form>
    </div>
  </div>
</template>

<script>
import { SaveMemberRight, MemberRightsDetail } from "@/api/wuyeu-api";
import { AuthBasegetCardsByMallid } from "@/api/custom";
import { mapGetters } from "vuex";
import customUpload from "@/components/customUpload";
import { formatImgUrl } from "@/utils";
import QuillEditor from "@/components/QuillEditor";

export default {
  components: {
    customUpload,
    QuillEditor
  },
  data() {
    var validateLinkUrl = (rule, value, callback) => {
      if (this.entity.IsLink && !value) {
        callback(new Error("请输入外链地址"));
      }
      callback();
    };
    return {
      CardList: [],
      selectCardList: [],
      rules: {
        RightTitle: [{ required: true, message: "请输入权益名称", trigger: "blur" }],
        GreyDiagram: [{ required: true, message: "请选择灰图", trigger: "blur" }],
        UpDiagram: [{ required: true, message: "请选择灰图", trigger: "blur" }],
        CardChange: [{ required: true, message: "请选择等级", trigger: "blur" }],
        Explain: [{ required: true, message: "请输入说明", trigger: "blur" }],
        LinkUrl: [{ validator: validateLinkUrl, trigger: "blur" }]
      },
      entity: {
        RightTitle: null,
        GreyDiagram: null,
        UpDiagram:null,
        MallCards: [],
        IsLink: false,
        LinkUrl: null,
        Explain: null,
        Weight: 0
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    AuthBasegetCardsByMallid({}).then(res => {
      this.CardList = res.d;
    });
    if (this.$route.query.ID) {
      MemberRightsDetail({ ID: this.$route.query.ID }).then(res => {
        this.entity = res.d;
        this.entity.MallCards.forEach(x => {
          x.CardImg = this.CardList.filter(k => k.ID == x.CardId)[0].Photo;
          this.selectCardList.push(x.CardId);
        });
      });
    }
  },
  methods: {
    CardChange() {
      this.selectCardList.forEach(x => {
        if (this.entity.MallCards.filter(k => k.CardId == x).length == 0) {
          let card = this.CardList.filter(k => k.ID == x)[0];
          this.entity.MallCards.push({
            CardId: card.ID,
            CardTitle: card.Title,
            CardImg: card.Photo,
            MemberRightIcon: null
          });
        }
      });
      this.entity.MallCards = this.entity.MallCards.filter(
        x => this.selectCardList.indexOf(x.CardId) >= 0
      );
    },
    formatImgUrl: formatImgUrl,
    CancleForm() {
      this.$router.go(-1);
    },
    Save() {
      let then = this;
      this.$refs.entity.validate(valid => {
        if (valid) {
          SaveMemberRight(this.entity).then(res => {
            this.$message.success({
              message: "保存成功！",
              onClose: () => {
                setTimeout(() => {
                  then.$router.go(-1);
                }, 500);
              }
            });
          });
        } else {
          console.log("error submit!!");
          return false;
        }
      });
    }
  }
};
</script>
<style scoped>
.form {
  margin-left: 60px;
  margin-top: 20px;
  width: 880px;
}
.line {
  position: relative;
}
</style>