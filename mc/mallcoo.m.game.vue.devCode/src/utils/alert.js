import Vue from 'vue'
import mcAlert from '@/components/mc-alert/index.vue'
import mcToast from '@/components/mc-alert/toast.vue'
import mcConfirm from '@/components/mc-alert/confirm.vue'
import mcLoading from '@/components/mc-alert/loading.vue'
import img from './index.js'
import mixin from './mixin'
import { mcv } from '@/utils/index.js'
import mcCode from '@/components/mc-alert/qrcode.vue'


let id = 0
let loadingNode;

export function alert(text, btnText, disable) {
    btnText = btnText ? btnText : '知道了'
    return producePop({ component: Vue.extend(mcAlert), text, btnText, disable})
}

export function toast(text) {
    return producePop({ component: Vue.extend(mcToast), text})
}

export function showCode(text) {
    return producePop({ component: Vue.extend(mcCode), text})
}



function producePop ({ component, text, btnText, disable = false }) {
    let resolve, reject;
    let myPromise = new Promise((res, rej) => {
        resolve = res
        reject = rej
    })
    let alertId = id++
    let alert = Vue.extend(component)

    let alertParent = document.createElement('div')

    alertParent.id = 'alert' + alertId
    document.body.appendChild(alertParent)
    let alertNode = new alert({ 
        data() {
            return { text, btnText, disable }
        },
        methods: {
            resolve,
            reject
        }
    }).$mount('#alert' + alertId)
    alertNode.show = true

    return myPromise
}

export function loading(text = '加载中') {
    if(loadingNode && document.body.contains(document.querySelector('.loadingALL'))) return;
    let loadingId = id++
    let loading = Vue.extend(mcLoading)

    let loadingParent = document.createElement('div')

    loadingParent.id = 'loading' + loadingId
    document.getElementById('app').appendChild(loadingParent)
    // document.body.appendChild(loadingParent)
    loadingNode = new loading({ 
        data() {
            return { text }
        },
        methods: {
            closeLoading() {
                loadingNode = null 
            }
        }
    }).$mount('#loading' + loadingId)
    
    loadingNode.showLoading()

    return loadingNode
}

export function confirmFn ({ successText = '1', cancelText = '1', title = '', textContent = '', decText = '' }) {
    let resolve, reject;
    let myPromise = new Promise((res, rej) => {
        resolve = res
        reject = rej
    })

    let confirmId = id++
    let confirm = Vue.extend(mcConfirm)

    let alertParent = document.createElement('div')

    alertParent.id = 'confirm' + confirmId
    document.body.appendChild(alertParent)
    new confirm({ 
        data() {
            return { successText, cancelText, title, textContent, isClose: true, decText }
        },
        methods: {
            resolve,
            reject
        }
    }).$mount('#confirm' + confirmId)

    return myPromise
}

let myAlertPlugin = {
    install(vue) {
        vue.prototype.$alert = alert
        vue.prototype.$confirm = confirmFn
        // vue.prototype.$changepoint = changeFn
        vue.prototype.img = img
        vue.prototype.$toast = toast
        vue.prototype.$loading = loading
        vue.prototype.$showCode = showCode

        //添加动作埋点tr_id,tr_title
        var obj = {
            trackEvent({name, $self}) {
                return mcv.trackEvent({name, $self, st_rid: $self.$route.query.id, st_title: $self.shareData && $self.shareData.Name ? $self.shareData.Name : ''})
            },
            trackView({name, $self}) {
                return mcv.trackView({name, $self, st_rid: $self.$route.query.id, st_title: $self.shareData && $self.shareData.Name ? $self.shareData.Name : ''})
            }
        }

        vue.prototype.$mcv = obj

        vue.mixin(mixin)
    }
}

export default myAlertPlugin
