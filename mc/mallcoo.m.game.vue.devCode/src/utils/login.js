import axios from './axios'
import router from '@/router/index'
import jsCookie from 'js-cookie'
let state = false
export default async function login(obj) {
    if(state) return
    if(!(obj.m == 320 || obj.m == 311 || obj.m == 100)) return
    my.showLoading({
        content: '登录中'
    })
    state = true
    let mid = router.currentRoute.query.mallId 
    let data = await axios({
        url: '/api/user/Alipay/GetAppID',
        methods: 'get',
        data: {
            MallId: mid,
            AppType: '4'
        }
    })
    
    let codeObj = await getCode(data)
    return new Promise(async (res, rej) => {
        let tokenObj = await getToken(codeObj, data.d.AppID)
        state = false
        if(tokenObj.d && tokenObj.m == 1 && tokenObj.d.Token){
            try {
                jsCookie.set('_token', `${tokenObj.d.Token},${tokenObj.d.ProjectType}`)
                jsCookie.set('mobile', tokenObj.d.Mobile)
                jsCookie.set('_uid', tokenObj.d.UID)
                my.hideLoading()
                window.location.reload()   
            } catch (error) {
                alert(JSON.stringify(error+'1'))
            }
        }else {
            let search = window.location.search + '&isShare=share'
            var currentUrl = process.env.VUE_APP_HOST + 'a/lipstickmachine/' + localStorage.getItem('mallId') + '/webview/index' + search //当前页面地址
            my.hideLoading()
            my.navigateTo({
                url: `/v/index/identity?redirectUrl=${encodeURIComponent(currentUrl)}`
            })
        }
    })

}


function getCode(data) {
    return new Promise((resolve, reject) => {
        ap.getAuthCode ({
            appId :  data.d.AppID,
            scopes : ['auth_base'],
        }, function (res){
            // ap.alert( JSON . stringify ( res ));
            resolve(res)
            // getToken(res, data.d.AppID)
        });
    })
}

//获取token
async function getToken(res, appid) {
    let mid = router.currentRoute.query.mallId
    // ap.alert( JSON . stringify ( res ));
    return new Promise(async (resolve, rej) => {
        let data = await axios({
            url: '/api/user/Alipay/Login',
            methods: 'get',
            data: {
                MallId: mid,
                AppID: appid,
                AuthCode: res.authCode
            }
        })
        // ap.alert(JSON.stringify(data));
        resolve(data)
    })
}


