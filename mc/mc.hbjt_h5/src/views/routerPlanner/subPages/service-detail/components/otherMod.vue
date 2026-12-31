<template>
    <div class="other-box" v-if="service.length>0" :id="ServiceFacilities.ORDER">
        <title-sm title="其他" />
        <div class="content">
            <div class="title">可用服务</div>
            <div class="list">
                <template v-for="(i,idx) in service" :key="idx">
                    <div class="item">
                        <jt-icon :name="'icon-'+i.icon" color="#049C82" size="large"></jt-icon>
                        <span class="text">{{ i.title }}</span>
                        <jt-tag v-if="i.num" color="white" border borderColor="#D8D8D8" background="transparent">{{i.num}}个</jt-tag>
                    </div>
                </template>
            </div>
        </div>
    </div>
</template>

<script setup>
import titleSm from './title-sm.vue'
import {computed} from 'vue'
import {ServiceFacilities} from '../data.config'
defineOptions({
    name: 'otherMod'
})

const props = defineProps({
    info:{
        type:Object,
        default:()=>{}
    }
})
const service = computed(()=>{
    const arr = [
        {
            title:props.info.hasOtc>0?'非处方药':'',
            icon:'feichufangyao'
        },
        {
            title:props.info.hasAddWater>0?'加水':'',
            icon:'jiashui'
        },
        {
            title:props.info.hasVendingMachine>0?'自助售货机':'',
            icon:'zizhushouhuoji',
            num:props.info.vendingMachineQuantity
        },
        {
            title:props.info.hasBoiledWater>0?'开水':'',
            icon:'kaishui'
        },
        {
            title:props.info.hasYongjunStation>0?'拥军驿站':'',
            icon:'yongjunyizhan'
        },
        {
            title:props.info.hasFreeBarrier>0?'无障碍设施':'',
            icon:'wuzhangaisheshi'
        },
        {
            title:props.info.hasRvCamp>0?'房车营地':'',
            icon:'fangcheyingdi',
        },
        {
            title:props.info.hasMotherBathroom>0?'母婴室':'',
            icon:'muyingshi'
        }
    ].filter(i=>i.title)
    return arr
})
defineExpose({
    orderData:service
})
</script>

<style lang="less" scoped>
.other-box {
    margin-top: 27px;

    .content {
        background: #FFFFFF;
        border-radius: 16px;
        padding: 32px;
        margin-top: 8px;
        .title {
            font-size: 32px;
            color: #191919;
            font-weight: 600;
            margin-bottom: 24px;
        }
        .list{
            display: flex;
            flex-wrap: wrap;
            .item{
                width: 50%;
                margin-bottom: 24px;
            .text{
                font-size: 28px;
                color: #191919;
                font-weight: 400;
                margin-left: 16px;
                margin-right: 12px;
            }
            }
        }

    }
}
</style>