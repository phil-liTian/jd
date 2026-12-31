<template>
    <div class="box" :id="idKey">
        <title-sm :title="title" />
        <div class="content">
            <slot name="header"></slot>
            <div class="content-box">
                <div class="left">
                    <div class="icon">
                        <jt-icon :name="'icon-' + icon" color="#0CA88D" size="large"></jt-icon>
                    </div>

                    <div class="text">
                        <span>{{ texts[0] }}</span>
                        <slot name="tag"></slot>
                    </div>

                </div>
                <div v-if="texts[1]" class="right">
                    {{ texts[1] }}
                </div>
            </div>

        </div>
    </div>
</template>
<script setup>
import titleSm from './title-sm.vue'
defineOptions({
    name: 'baseCom'
})

defineProps({
    icon: {
        type: String,
        default: ''
    },
    title: {
        type: String,
        default: ''
    },
    texts: {
        type: Array,
        default: () => []
    },
    idKey:{
        type: String,
        default: '' 
    }
})
</script>
<style lang="less" scoped>
.box {
    margin-top: 32px;

    .content {
        margin-top: 16px;
        padding: 32px;
        background: #FFFFFF;
        border-radius: 16px;

        .content-box {
            display: flex;
            justify-content: space-between;
            align-items: center;
            .left {
                display: flex;
                align-items: center;
                .icon{
                    flex-shrink: 0;
                }
                .text {
                        margin-left: 16px;
                    span {
                        font-size: 26px;
                        color: #191919;
                        font-weight: 400;
                        margin-right: 6px;
                        flex-shrink: 0;
                    }
                }

            }

            .right {
                font-size: 26px;
                color: #FF8101;
                font-weight: 500;
            }
        }


    }
}
</style>