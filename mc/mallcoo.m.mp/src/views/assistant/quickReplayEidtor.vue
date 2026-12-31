<template>
  <div class="config pg_hd">
    <div class="inner">
      <CellGroup inset class="cell">
        <van-field v-model="popupObj.content" type="textarea" rows="5" label="" size="large" placeholder="请输入快捷回复内容" />
      </CellGroup>
      <CellGroup inset class="cell">
        <div class="cell_con">
          <div class="cell_tit">添加附件</div>
          <div class="cell_sub" @click="handleAdd" v-if="popupObj.value == ''">+添加图片/视频/文件</div>
          <div v-else>
            <van-uploader v-model="popupObj.value" :readonly="true"></van-uploader>
            <!-- <video v-else-if="popupObj.curtype === 'video'" id="videoPreview" controls></video>
            <div class="cell_file" v-else>
              <div class="cell_fill">{{ popupObj.fileObj.name }}</div>
              <Button type="info" icon="delete" size="small" @click="handleDeleteFile" round>删除</Button>
              <!-- <div class="">删除</div> -->
            <!-- </div> -->
          </div>
        </div>
      </CellGroup>
    </div>
    <div class="bottom-btns dis-flex ">
      <div :class="['bottom-btn', btnDisabled ? 'bottom-btn--disabled' : '']" @click="handleApply">
        确定
      </div>
    </div>
    <Popup v-model="popupObj.show" position="bottom" round>
      <div class="popup">
        <div class="popup_tit">附加条件</div>
        <div class="popup_list">
          <div class="popup_item" v-for="item in popupObj.btnsArr" :key="item.name">
            <Uploader :show-upload="false" :after-read="hanldeaUpload" @click-upload="handleclickUpload(item.type)" :accept="item.accept">
              <VanImage width="50" hight="50" radius="10" :src="item.img" class="popup_item_img"></VanImage>
            </Uploader>
            <div class="popup_item_sub">{{ item.name }}</div>
          </div>
        </div>
      </div>
    </Popup>
    <div class="loading-container" v-if="isLoading">
      <Loading size="32px" color="#0094ff" vertical>上传中...</Loading>
    </div>
  </div>
</template>
<script>
import { addAndEditorKFQuickReplyAPI, getKFQuickReplyDataByIDAPI } from "@/api/assistant"
import { UpFile } from "@/api/upload"
import { goBack } from "@/utils/route"
import { isNullOrEmpty } from "@/utils/baseUtils"
import { formatImgUrl, uploadBase64 } from "@/utils/img"
import { Cell, CellGroup, Field, Popup, Image as VanImage, Uploader, Toast, Button, Loading } from "vant"
export default {
  data() {
    return {
      popupObj: {
        show: false,
        curtype: "",
        value: "",
        btnsArr: [
          {
            name: "图片",
            type: "1",
            maxsize: 10 * 1024,
            accept: "image/jpeg, image/png, image/jpg,image/gif",
            img: "https://i1.mallcoo.cn/sp_mall/73obv73c-019c-42cf-bf39-01f0162e344d.png",
          },
          {
            name: "文件",
            maxsize: 20 * 1024,
            type: "3",
            accept: ".word,.ppt,.excel,.zip",
            img: "https://i1.mallcoo.cn/sp_mall/7eo2v3ea-4b40-4cfe-bd37-18cf6beec48a.png",
          },
          {
            name: "视频",
            type: "2",
            maxsize: 10 * 1024,
            accept: "video/mp4",
            img: "https://i1.mallcoo.cn/sp_mall/7co1vdbd-1938-4d36-aa93-770daf87c061.png",
          },
        ],
        1: "",
        2: "",
        3: "",
        content: "",
      },
      isLoading: false,
      id: "",
      kfId: "",
      btnDisabled: true,
    }
  },
  components: { Cell, CellGroup, Field, Popup, VanImage, Uploader, Toast, Button, Loading },
  created() {
    this.id = this.$route.query.id //修改时候传入的id
    this.kfId = this.$route.query.kfId
    // this.init()
    if (!isNullOrEmpty(this.id) && +this.id > 0) {
      this.getItemData()
    }
  },
  watch: {
    popupObj: {
      handler(newVal, oldVal) {
        if (isNullOrEmpty(newVal.content)) {
          this.btnDisabled = true
        } else {
          this.btnDisabled = false
        }
      },
      deep: true,
    },
  },

  mounted() {},
  methods: {
    //获取某条数据
    async getItemData() {
      const res = await getKFQuickReplyDataByIDAPI({ kfId: +this.kfId, mallId: +this.$route.query.mallId, kfQRId: +this.id })
      if (res?.d?.bizCode) {
        const result = res.d.data
        const resultdata = res.d.data.attachments
        if (resultdata?.length) {
          this.popupObj.value = [{ url: resultdata.fileUrl }]
          this.popupObj.curtype = resultdata.type
          this.popupObj[this.popupObj.curtype] = resultdata.fileUrl
        }
        this.popupObj.content = result.content
      } else {
        Toast(res?.d.msg || "获取失败")
        goBack()
      }
    },
    //文件删除
    // handleDeleteFile() {
    //   this.popupObj.file = { name: "" }
    //   this.popupObj.value = ""
    //   this.popupObj[this.popupObj.curtype] = ""
    // },
    //保存
    async handleApply() {
      if (this.btnDisabled) {
        return
      }
      const res = await addAndEditorKFQuickReplyAPI({
        id: this.id,
        kfId: this.kfId,
        mallId: this.$route.query.mallId,
        attachments: isNullOrEmpty(this.popupObj[this.popupObj.curtype])
          ? []
          : [{ fileUrl: this.popupObj[this.popupObj.curtype], type: this.popupObj.curtype }],
        content: this.popupObj.content,
      })
      if (res?.d?.bizCode === 1) {
        Toast.success("操作成功")
        goBack()
      } else {
        Toast.success(res?.msg || "操作失败")
      }
    },
    //新增上传
    handleAdd() {
      this.popupObj.show = true
    },
    async hanldeaUpload(file) {
      console.log(file)
      this.popupObj.show = false
      this.isLoading = true
      if (this.popupObj.curtype === "1") {
        let postdata = { data: file.content }
        let result = await uploadBase64(postdata)
        this.isLoading = false
        this.popupObj.value = [{ url: result.fullPath }]
        this.popupObj[this.popupObj.curtype] = result.fullPath
      } else {
        // let postdata = { data: file.content }
        const param = new FormData()
        param.append("file", file.file)
        let result = await UpFile(param)
        console.log(result)
        this.isLoading = false
        // this.popupObj.fileObj = { name: file.file.name }
        this.popupObj.value = [{ url: result.d }]
        this.popupObj[this.popupObj.curtype] = result.d
      }
    },
    handleclickUpload(type) {
      this.popupObj.curtype = type
    },
  },
}
</script>
<style lang="scss" scoped>
@import "~@/assets/advertisement/css/variables";
.inner {
  position: relative;
  z-index: 1;
  margin-top: -40px;
  .cell {
    background: #fff;
    box-shadow: 0px 0px 20px 0px rgba(204, 204, 204, 0.3);
    // border-radius: 16px;
    margin-bottom: 12px;

    &:last-child {
      margin-bottom: 0;
    }
    &_con {
      padding: 12px;
    }
    &_tit {
      font-size: 16px;
      color: #999;
      margin-bottom: 15px;
    }
    &_sub {
      border: 2px dashed rgba(221, 221, 221, 1);
      border-radius: 2px;
      width: 324px;
      height: 40px;
      color: #999;
      text-align: center;
      line-height: 40px;
      border-radius: 20px;
      margin: 0 auto;
    }
    &_file {
      display: flex;
      align-items: center;
      justify-content: space-between;
    }
  }
}
.popup {
  padding: 16px 32px;
  &_tit {
    font-size: 16px;
    color: #444;
    font-weight: 500;
    text-align: center;
  }
  &_list {
    display: flex;
    align-items: center;
    justify-content: space-evenly;
    margin: 16px;
  }
  &_item {
    display: flex;
    flex-direction: column;
    align-items: center;
    // &_img {
    //   width: 50px;
    //   height: 50px;
    //   border-radius: 10px;
    //   display: flex;
    //   align-items: center;
    //   justify-content: center;
    // }
    &_sub {
      font-size: 12px;
      color: #999;
      margin-top: 12px;
    }
  }
}
.loading-container {
  position: fixed;
  top: 0;
  right: 0;
  bottom: 0;
  left: 0;
  display: flex;
  align-items: center;
  justify-content: center;
  background-color: rgba(0, 0, 0, 0.4);
  z-index: 9999; /* 确保加载层在最上面 */
}
</style>
