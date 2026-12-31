<template>
    <div class="catering" :id="idKey">
        <title-sm :title="title" />
        <template v-if="info.length>0">
            <div :class="['content']">
                <div class="item" v-for="item in shopInfo" :key="item.id" @click="toDetailPage(item)">
                    <img class="left" :src="formatImgUrl(item.logo)|| smallDefaultImg">
                    <div class="right">
                        <div class="title">{{ item.name ||item.secondaryName }}</div>
                        <div class="sub-title">{{ typeMap[item.shopType] }} </div>
                        <div class="tags">
                            <jt-tag
                                v-if="item.hasPromotion"
                                :style="{
                                    backgroundImage:
                                        'linear-gradient(106deg, #FF7357 5%, #FA2C19 100%)',
                                    color: '#fff'
                                }"
                                >优惠</jt-tag>
                                <jt-tag
                                v-if="item.hasGroupon"
                                :style="{
                                    backgroundImage:
                                        'linear-gradient(106deg, #FF7357 5%, #FA2C19 100%)',
                                    color: '#fff'
                                }"
                                >团购</jt-tag>
                                <jt-tag
                                v-if="item.hasActivity"
                                :style="{
                                    backgroundImage:
                                        'linear-gradient(106deg, #FF7357 5%, #FA2C19 100%)',
                                    color: '#fff'
                                }"
                                >活动</jt-tag>
                            <div class="tag">团购</div>
                        </div>
                    </div>
                </div>
            </div>
        </template>
        <div v-else class="no-data">
            有{{ title }}服务
        </div>
        <div class="btn" v-if="info.length>3">
            <jt-btn type="bordered" color="#1C58A2" isround style="width: 100%;" @click="lookAll">
                <div >查看全部</div>
            </jt-btn>
        </div>
    </div>
</template>
<script setup>
import titleSm from './title-sm.vue'
import { formatImgUrl } from '@/utils/imgUtils.js'
import {ServiceFacilities} from '../data.config'
import { useGo } from '@/hooks/web/usePage';
const { go } = useGo();
const smallDefaultImg = 'https://i1.mallcoo.cn/sp_mall/8708f5c2-a599-4d8e-a37d-d1dedea4dc9d.png'
defineOptions({
    name: 'c-atering'
})
const {idKey,info} = defineProps({
    info:{
        type:Array,
        default:()=>{}
    },
    title:{
        type:String,
        default:'餐饮'
    },
    idKey:{
        type:String,
        default:ServiceFacilities.CATERING //餐饮 默认
    }
})
const typeMap = {
	1:'普通',
	2:'餐饮',
	3:'影院',
	4:'KTV',
	5:'冰场' 
}
const shopInfo = computed(()=>{
    return info.length>3?info.slice(0,3):info
})
const emits = defineEmits(['goMerchant'])
const toDetailPage = (item) => {
	const params = {
		logo:item.logo,
		photo:item.proto,
		businessHours:item.businessHours,
		phone:item.phone,
		name:item.name,
		desc:item.desc,
	}
    localStorage.setItem('merchantDetail',JSON.stringify(params))
	go({ name: 'merchantDetail',query:params });
};

const lookAll = ()=>{
    if(idKey === ServiceFacilities.CATERING){
        //餐饮
        emits('goMerchant','catering')
    }else{
        // 便利店
        emits('goMerchant','supermarket')
    }
    
}
</script>

<style lang="less" scoped>
.catering {
    margin-top: 32px;
}

.content {
    margin-top: 8px;
    display: flex;
    flex-direction: column;
    gap: 8px;
    overflow: hidden;
    .item {
        padding: 32px;
        background: #FFFFFF;
        border-radius: 16px;
        display: flex;

        .left {
            width: 144px;
            height: 144px;
            flex-shrink: 0;
        }

        .right {
            margin-left: 12px;
            flex: 1;
            display: flex;
            flex-direction: column;
            justify-content: space-around;

            .title {
                font-size: 32px;
                color: #191919;
                font-weight: 500;
            }

            .sub-title {
                font-size: 24px;
                color: #6B6B6B;
                font-weight: 400;
                // margin: 8px 0;
            }

            .tags {
                display: flex;
                gap: 6px;

                .tag {
                    background: #FFEBD6;
                    border: 1px solid rgba(255, 129, 1, 0.12);
                    padding: 4.5px 6px;
                    border-radius: 10px;
                    font-size: 22px;
                    color: #FF8101;
                    letter-spacing: 0;
                    line-height: 22px;
                    font-weight: 500;
                }

                .tag-active {
                    background-image: linear-gradient(106deg, #FF7357 5%, #FA2C19 100%);
                    color: #FFFFFF;
                }
            }
        }
    }
}
.no-data{
        margin-top: 16px;
        padding: 32px;
        background: #FFFFFF;
        border-radius: 16px;
        font-size: 26px;
        color: #191919;
        font-weight: 400;
        margin-right: 6px;
        flex-shrink: 0;
}
.btn{
    margin-top: 24px;
}
</style>