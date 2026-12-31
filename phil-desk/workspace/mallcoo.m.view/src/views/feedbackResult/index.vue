<template>
<div class="result" style="height:100vh;">
    <div class="title">
        <img src="https://i1.mallcoo.cn/sp_mall/8d1al674-e4c6-4cbf-bc52-914b69f23c6f.png" />
        <span class="span">谢谢您的反馈，我们会用心优化我们的服务！<span style="color:red;">❤</span></span>
    </div>
    <div class="content">
        <div  class="reply">
            <div class="content-title">
                <img src="https://i1.mallcoo.cn/sp_mall/891clfe4-d8da-4e75-aeb0-9b4d3343b35d.png" />
                <span>反馈回复</span>
            </div>
            <div class="sub-title">{{info.feedBackTime}}</div>
            <div class="detail">
                <span>{{info.handleResultDesc}}</span>
                <div class="img-list">
                    <template v-for="(item,index) in info.feedBackAttachments" :key="index">
                        <img :src="item" @click="onPreviewImage(index,'feedBackAttachments')"/>
                    </template>
                </div>
            </div>
            <div class="xian"></div>
        </div>

        <div class="content-title" style="margin-top:2.6vw">
            <img src="https://i1.mallcoo.cn/sp_mall/821elab1-eb48-4572-a9b1-d05f82637f19.png" />
            <span>提交反馈</span>
        </div>
        <div class="sub-title">{{info.createTime}}</div>
        <div class="submit-res">
            <div class="question">
                <div class="label">问题描述：</div>
                <div class="val">
                    {{info.description}}
                    <div class="img-list">
                        <template v-for="(item,index) in info.attachment" :key="index">
                            <img :src="item" @click="onPreviewImage(index,'attachment')"/>
                        </template>
                    </div>
                </div>
            </div>
            <div class="question">
                <div class="label">问题类型：</div>
                <div class="val">
                    {{info.complaintType}}
                </div>
            </div>
            <div class="question">
                <div class="label">问题单号：</div>
                <div class="val">
                    {{info.workOrderNo}}
                    <span class="fuzhi" @click="copy">复制</span>
                </div>
            </div>
        </div>
    </div>
</div>
<div class="preview-img"></div>
</template>

<script lang="ts" setup>
import {onMounted, ref} from 'vue'
import 'vant/es/image-preview/style'

import {getDetailByNo} from '@/api/feedbackResult'
import type { Ref } from 'vue'
import type {InfoType} from './index'
import { useRoute } from 'vue-router'
import { showToast,showImagePreview } from 'vant';
const info:Ref<InfoType> = ref({
    actualFeedBackTime:'',
    attachment:[],
    complaintType:'',
    createTime:'',
    description:'',
    feedBackAttachments:[],
    feedBackTime:'',
    handleResultDesc:'',
    workOrderNo:''
})

const route = useRoute()

const copy = ()=>{
  try {
    const input = document.createElement('input')
    input.value = info.value.workOrderNo
    document.body.appendChild(input)
    input.select()
    document.execCommand('copy')
    document.body.removeChild(input)
    // 提示复制成功
    showToast('复制成功');
  } catch (error) {
    showToast('复制失败，请手动复制');
  }
}
const getInfo = async ()=>{
     const id = route.query.workOrderNo
    const {m,d}= await getDetailByNo({workOrderNo:id})
    if (m === 1 && d && d.bizCode == 1) {
        info.value = d.data
    }
}
const onPreviewImage = <K extends keyof InfoType>(idx:number,key: K)=>{
    showImagePreview ({
        images: info.value[key] as string[],
        startPosition: idx,
        teleport: 'body',

    })
}
onMounted(()=>{
    getInfo()
})
</script>

<style lang="scss" scoped>
@import './index.scss';
</style>
