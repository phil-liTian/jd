<template>
  <div class="markdown-page">
    <Breadcrumb />
    <v-md-editor
      :key="mdkey"
      v-model="mdvalue"
      :disabled-menus="[]"
      :include-level="[1, 2, 3, 4]"
      left-toolbar="undo redo clear | h bold italic strikethrough quote | ul ol table hr | link image code "
      @change="valchange"
      @upload-image="handleUploadImage"
      :height="mdheight"
    ></v-md-editor>
    <div class="footbtns">
      <el-button @click="back">返回</el-button>
      <el-button @click="save('draft')">保存草稿</el-button>
      <el-button type="primary" @click="save('online')">发布</el-button>
    </div>
  </div>
</template>

<script lang="ts">
import { defineComponent, reactive, ref, toRefs, onMounted } from 'vue'
import { useStore } from 'vuex'
import { useRoute, useRouter } from 'vue-router'
import { ElMessageBox, ElMessage } from 'element-plus'
import axios from 'axios'
import m_config from '@/utils/config'
import Breadcrumb from '@/components/Breadcrumb.vue'
import { Getdocdetail, Putdoclist } from '@/api/docapi'

export default defineComponent({
  name: 'editor',
  data() {
    return {}
  },
  components: { Breadcrumb },
  setup() {
    const route = useRoute()
    const router = useRouter()
    const store = useStore()
    let state = reactive({
      mdvalue: '',
      mdheight: '',
      mdkey: 0,
    })
    const init = () => {}
    const handleUploadImage = (event: any, insertImage: Function, files: any) => {
      // 拿到 files 之后上传到文件服务器，然后向编辑框中插入对应的内容
      let formData = new FormData()
      formData.append('file', files[0])
      formData.append('folder', 'sp_mall')
      formData.append('UpLoadFileType', '1')
      axios
        .post(m_config.uploadUrl, formData, {
          headers: {
            'Content-Type': 'multipart/form-data',
            SSOCookie: document.cookie,
          },
        })
        .then(async (response: any) => {
          if (response && response.data) {
            const imgurl = 'https://i1.mallcoo.cn/sp_mall/' + response.data.fileGuid + '.' + response.data.fileType
            // const imginfo: any = await getImageSize(imgurl)
            insertImage({
              url: imgurl,
              desc: response.data.fileName,
              // width: imginfo.width ? imginfo.width / 2 : 'auto',
              // height: 'auto',
            })
          }
        })
        .catch(function (error) {
          console.log(error)
        })
    }
    const valchange = (text: any, html: any) => {}
    const getImageSize = (imgSrc: any) => {
      return new Promise((resolve, reject) => {
        const newImg = new Image()
        newImg.onload = () => {
          resolve({ width: newImg.width, height: newImg.height })
        }
        newImg.onerror = (err) => {
          reject(err)
        }
        newImg.src = imgSrc
      })
    }

    const back = () => {
      if (window.history.length > 1) {
        window.history.back()
      } else {
        router.push({ path: '/a/mdocs/Oper/doclist', query: { docType: route.query.docType } })
      }
    }
    const save = (docstate: string) => {
      const param = {
        content: state.mdvalue,
        state: docstate,
      }
      if (docstate === 'online') {
        ElMessageBox.confirm('请确认文章是否发布上线', '提示', {
          confirmButtonText: '确定',
          showCancelButton: false,
          type: 'warning',
        }).then(() => {
          Putdoclist(Number(route.query.docID), param).then((v: any) => {
            ElMessage({
              message: '发布成功',
              type: 'success',
            })

            router.push({ path: '/a/mdocs/Oper/doclist', query: { docType: route.query.docType, docID: v._id } })
          })
        })
      } else {
        Putdoclist(Number(route.query.docID), param).then((v: any) => {
          ElMessage({
            message: '保存草稿成功',
            type: 'success',
          })
          router.push({ path: '/a/mdocs/Oper/doclist', query: { docType: route.query.docType, docID: v._id } })
        })
      }
    }

    // 获取高度
    let getMaxHeight = () => {
      let height = document.documentElement.clientHeight
      state.mdheight = height - 210 + 'px'
    }
    onMounted(async () => {
      init()
      getMaxHeight()
      Getdocdetail(Number(route.query.docID)).then((res: any) => {
        state.mdvalue = res.content
        store.commit('setdocinfos', res)
      })
    })

    window.addEventListener('resize', () => {
      getMaxHeight()
    })

    return {
      ...toRefs(state),
      handleUploadImage,
      valchange,
      save,
      back,
    }
  },
})
</script>

<style lang="scss" scoped>
.markdown-page {
  margin: 10px;
  height: calc(100% - 10px);
  background: #fff;
  box-shadow: 0px 2px 32px 0px #0000000f;
  position: relative;
  .v-md-editor {
    box-shadow: none;
  }
  .footbtns {
    width: 100%;
    height: 56px;
    box-shadow: 16px -2px 20px 0px rgba(0, 0, 0, 0.06);
    position: absolute;
    bottom: 0;
    z-index: 2;
    padding-left: 20px;
    display: flex;
    align-items: center;
    text-align: left;
  }
}
</style>
