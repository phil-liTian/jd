<template>
  <div class="page-main">
    <pageHead name="高级配置" :link="-1"></pageHead>
    <div class="detail-main">
      <el-form :model="formData" label-width="260px" :rules="rules" ref="formData" size="large">
        <el-form-item label="项目标题" prop="projectName">
          <el-input v-model="formData.projectName" placeholder="" clearable style="width: 380px" maxlength="8" @change="formatName"></el-input>
          <span style="margin-left: 8px">限8个字以内</span>
          <p class="tips">可配置项目标题，默认“领券中心”</p>
        </el-form-item>
        <!-- <el-form-item label="领券中心活动链接" prop="link">
          <el-input v-model="formData.link" placeholder="" clearable style="width: 380px" readonly></el-input>
          <el-button
            type="primary"
            style="margin-left: 8px"
            plain
            v-clipboard:copy="formData.link"
            v-clipboard:success="copyHandle"
            v-clipboard:error="copyErrHandle"
            >复制链接</el-button
          >
        </el-form-item> -->
        <el-form-item label="标签管理" prop="tagList">
          <div class="form_item_inner tags">
            <span v-for="(tag, i) in tags" :key="i" @dblclick="tagBtnTypeHandle(tag, i, 1)">
              <el-tag closable @close.stop="handleCloseTag(tag, i, 1)" :type="formData.tagList[i].name == tag.name ? 'info' : ''">
                {{ tag.name }}
              </el-tag>
            </span>
          </div>
          <div class="form_item_inner tags">
            <span v-for="(tag, i) in newtags" :key="i" @dblclick="tagBtnTypeHandle(tag, i, 2)">
              <el-tag closable @close.stop="handleCloseTag(tag, i, 2)">
                {{ tag }}
              </el-tag>
            </span>
          </div>
          <template v-if="tagBtnType == 1">
            <el-input v-model="formData.tagValue" placeholder="请输入您想创建的标签" clearable style="width: 200px" maxlength="4"></el-input>
            <el-button type="primary" style="margin-left: 8px" plain @click="addTag()">添加标签</el-button>
          </template>
          <template v-if="tagBtnType == 2">
            <el-input v-model="tagEdit.name" placeholder="请输入您想创建的标签" clearable style="width: 200px" maxlength="4"></el-input>
            <el-button type="primary" style="margin-left: 8px" plain @click="editTag()">修改标签</el-button>
            <el-button type="text" @click="cancleTag()">取消</el-button>
          </template>
          <p class="tips">可双击标签进行编辑，4个字以内</p>
        </el-form-item>

        <el-form-item label="防刷验证" prop="openHighVerify">
          <el-switch v-model="formData.openHighVerify" class="mb-2" />
          <span style="color: #C0C4CC;">&ensp;开启后用户领券时需要防刷验证，验证通过后方可领取。建议仅针对高价值的券开启，以免影响用户体验</span>
        </el-form-item>
        <!-- <el-form-item v-if="checkPermission('ThirdCoupon')" label="第三方券投放" prop="thirdputInCoupon">
          <el-switch v-model="formData.thirdputInCoupon" class="mb-2" />
          <span style="color: #C0C4CC;">&ensp;当前仅支持支付宝商家券，需开通支付宝商家平台，详情请先咨询平台服务商</span>
        </el-form-item> -->

        <el-form-item label="首页海报" prop="indexPosterImg">
          <el-upload action="#" :show-file-list="false" class="avatar-uploader" :http-request="handleWeixinRelayPhotoSuccess">
            <img v-if="formData.indexPosterImg" :src="formData._indexPosterImg" class="avatar" alt width="100%" />
            <i v-else class="el-icon-plus avatar-uploader-icon" style="width: 686px;height: 182px;line-height: 182px"></i>
            <div slot="tip">
              <el-button type="primary" plain size="mini" @click="deleteIndexImg()">删除</el-button>
              <p class="tips">尺寸为750px X 200px，大小在4MB以内的图片，仅支持jpg/png/jpeg格式</p>
            </div>
          </el-upload>
        </el-form-item>
        <el-form-item label="分享信息">
          <div style="height: 11px"></div>
          <p class="tips">(请在以下版块进行配置)</p>
        </el-form-item>
        <el-form-item label="图片" prop="sharePosterImg">
          <el-upload action="#" :show-file-list="false" class="avatar-uploader" :http-request="handlesharePosterImgSuccess">
            <img v-if="formData.sharePosterImg" :src="formData._sharePosterImg" class="avatar" alt width="100%" />
            <i v-else class="el-icon-plus avatar-uploader-icon" style="width: 250px;height: 200px;line-height: 200px"></i>
            <div slot="tip">
              <el-button type="primary" plain size="mini" @click="deleteShareImg()">删除</el-button>
              <p class="tips">尺寸为500px X 400px，大小在4MB以内的图片，仅支持jpg/png/jpeg格式</p>
            </div>
          </el-upload>
        </el-form-item>
        <el-form-item label="转发标题" prop="shareTitle">
          <el-input v-model="formData.shareTitle" type="textarea" placeholder="请输入转发标题" clearable style="width: 380px" maxlength="120"></el-input>
        </el-form-item>
        <div style="height: 50px"></div>
        <el-form-item>
          <el-button type="primary" size="large" @click="submitHandle()" :loading="loading" v-if="checkPermission('AdvanceSetting')">保 存</el-button>
          <el-button type="primary" size="large" plain @click="resetForm" v-if="checkPermission('AdvanceSetting')">重 置</el-button>
        </el-form-item>
      </el-form>
    </div>
  </div>
</template>

<script>
import { getTagsrList, getAdvanceGet, saveAdvance } from '@/api/index'
import { formatImgUrl, uploadSuccess } from '@/utils'
import config from '@/utils/config'
export default {
  name: 'senior-rule',
  data() {
    return {
      formData: {
        projectName: '领券中心',
        link: '',
        tagList: [],
        tagValue: '',
        tagEditValue: '',
        deleteTagList: [],
        indexPosterImg: '',
        _indexPosterImg: '',
        sharePosterImg: '',
        _sharePosterImg: '',
        shareTitle: '',
        openHighVerify: false,
        id: 0,
        thirdputInCoupon: false,
      },
      rules: {
        projectName: [
          {
            validator: (rule, value, callback) => {
              const pattern = new RegExp("[`~!@#$^&*()=|{}':;',\\[\\].<>《》/?~！@#￥……&*（）——|{}【】‘；：”“'。，、？]")
              if (value && pattern.test(value)) {
                callback(new Error('请输入正确的标题'))
              }
              callback()
            },
          },
        ],
      },
      tags: [],
      newtags: [],
      tagBtnType: 1,
      tagEdit: {
        id: '',
        name: '',
        type: '',
        index: '',
      },
      loading: false,
    }
  },
  created() {
    this.setLink()
    this.getTags()
    this.getMessage()
  },
  methods: {
    formatName(value) {
      this.formData.projectName = value.replace(/^\s+|\s+$/g, '')
    },
    setLink() {
      this.formData.link = `${config.link}/v/coupon/couponCenter/home?mid=${this.$route.query.mallID}`
    },
    copyHandle(val) {
      this.$message({
        type: 'success',
        message: '复制成功',
        duration: 1000,
      })
    },
    copyErrHandle(val) {
      this.$message.error('复制失败')
    },
    getTags() {
      getTagsrList({
        mallId: this.$route.query.mallID,
      })
        .then(res => {
          if (res.bizCode == 1) {
            this.tags = [...res.data]
            this.formData.tagList = JSON.parse(JSON.stringify(res.data))
          } else {
            this.$message.error(res.msg)
          }
        })
        .catch(err => {})
    },
    tagBtnTypeHandle(tag, i, t) {
      this.tagBtnType = 2
      if (t == 1) {
        this.tagEdit.name = tag.name
        this.tagEdit.id = tag.id
        this.tagEdit.type = t
        this.tagEdit.index = i
      } else {
        this.tagEdit.name = tag
        this.tagEdit.id = ''
        this.tagEdit.type = t
        this.tagEdit.index = i
      }
    },
    editTag() {
      if (!this.tagEdit.name) return
      if (this.tagEdit.type == 1) {
        this.tags[this.tagEdit.index].name = this.tagEdit.name
      } else {
        this.newtags[this.tagEdit.index] = this.tagEdit.name
      }
      this.cancleTag()
    },
    addTag() {
      if (!this.formData.tagValue) return
      this.newtags.push(this.formData.tagValue)
      this.formData.tagValue = ''
    },
    cancleTag() {
      this.tagBtnType = 1
      this.tagEdit.name = ''
      this.tagEdit.id = ''
      this.tagEdit.type = ''
      this.tagEdit.index = ''
    },
    handleCloseTag(tag, i, t) {
      if (t == 1) {
        this.tags.splice(i, 1)
        this.formData.tagList.splice(i, 1)
        this.formData.deleteTagList.push(tag)
      } else {
        this.newtags.splice(i, 1)
      }
    },
    async handleWeixinRelayPhotoSuccess(obj) {
      try {
        let res = await uploadSuccess(obj, { width: 750, height: 200 })
        let prev = formatImgUrl(res.path, 686, 182)
        this.formData._indexPosterImg = `${prev}`
        this.formData.indexPosterImg = `${res.path}`
      } catch (err) {
        this.$message({ message: err, type: 'warning' })
      }
      return false
    },
    deleteIndexImg() {
      this.formData._indexPosterImg = ''
      this.formData.indexPosterImg = ''
    },
    deleteShareImg() {
      this.formData._sharePosterImg = ''
      this.formData.sharePosterImg = ''
    },
    async handlesharePosterImgSuccess(obj) {
      try {
        let res = await uploadSuccess(obj, { width: 500, height: 400 })
        let prev = formatImgUrl(res.path, 250, 200)
        this.formData._sharePosterImg = `${prev}`
        this.formData.sharePosterImg = `${res.path}`
      } catch (err) {
        this.$message({ message: err, type: 'warning' })
      }
      return false
    },
    submitHandle() {
      let _updateTagList = this.tags.filter(f => {
        let o = this.formData.tagList.find(f1 => f1.id == f.id)
        if (!o) return false
        return f.name != o.name
      })
      let _data = {
        addTagList: this.newtags.map(m => {
          return {
            id: 0,
            name: m,
            selected: false,
          }
        }),
        deleteTagList: this.formData.deleteTagList.map(m => {
          return {
            id: m.id,
            name: m.name,
            selected: false,
          }
        }),
        updateTagList: _updateTagList.map(m => {
          return {
            id: m.id,
            name: m.name,
            selected: false,
          }
        }),
        id: this.formData.id,
        indexPosterImg: this.formData.indexPosterImg,
        mallId: this.$route.query.mallID,
        projectName: this.formData.projectName,
        sharePosterImg: this.formData.sharePosterImg,
        shareTitle: this.formData.shareTitle,
        openHighVerify: this.formData.openHighVerify,
        thirdputInCoupon: this.formData.thirdputInCoupon,
      }
      this.loading = true
      saveAdvance(_data)
        .then(res => {
          this.loading = false
          if (res.bizCode == 1) {
            this.$message({
              type: 'success',
              message: '保存成功！',
            })
            setTimeout(() => {
              this.$router.push(`/a/cougethub/list?mallID=${this.$route.query.mallID}`)
            }, 500)
          } else {
            this.$message.error(res.msg)
          }
        })
        .catch(err => {
          this.loading = false
        })
    },
    resetForm() {
      if (this.formData.id === 0) {
        Object.assign(this.$data, this.$options.data())
        this.setLink()
        this.getTags()
      } else {
        Object.assign(this.$data, this.$options.data())
        this.setLink()
        this.getTags()
        this.getMessage()
      }
    },
    getMessage() {
      getAdvanceGet({ mallId: this.$route.query.mallID })
        .then(res => {
          if (res.bizCode == 1) {
            if (res.data) {
              Object.assign(this.formData, res.data)
              if (res.data.indexPosterImg) {
                this.formData._indexPosterImg = formatImgUrl(res.data.indexPosterImg, 375, 274)
              }
              if (res.data.sharePosterImg) {
                this.formData._sharePosterImg = formatImgUrl(res.data.sharePosterImg, 250, 200)
              }
            }
          } else {
            this.$message.error(res.msg)
          }
        })
        .catch(err => {})
    },
  },
}
</script>

<style lang="scss" scoped>
.form_item_inner {
  max-width: 800px;
  line-height: normal;
  .inner_head {
    line-height: 40px;
    padding: 0 20px;
    background: #f5f5f5;
    color: #999;
  }
  .inner_body {
    padding: 10px 0;
  }
}
.tips {
  color: #c0c4cc;
  font-size: 12px;
  line-height: 20px;
}
.tags {
  margin-top: 10px;
  span {
    margin-right: 10px;
    margin-bottom: 10px;
    cursor: pointer;
    user-select: none;
  }
}
::v-deep .avatar-uploader {
  position: relative;
  display: block;
}
::v-deep .avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
::v-deep .avatar-uploader .el-upload:hover {
  border-color: #409eff;
}
::v-deep .avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  text-align: center;
}
::v-deep .avatar {
  display: block;
}
</style>
