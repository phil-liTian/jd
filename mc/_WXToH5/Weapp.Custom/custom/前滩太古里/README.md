## 睿信签到
### 测试版【single】【wxd53cdcb4adbb4b6e】

1.位置

"root": "views/oauth"

2.写法

 "plugins": {
      "mapPlugin": {
        "version": "2.0.1",
        "provider": "wxd53cdcb4adbb4b6e",
        "export": "pluginOauth.js"
      }
 }

### 睿信签到正式【single】【wx71d08f0aebfa8138】

1.位置

    "root": "views/oauth"

2.写法

 "plugins": {
      "mapPlugin": {
        "version": "2.0.6",
        "provider": "wx71d08f0aebfa8138",
        "export": "pluginOauth.js"
      }
 }



## 商圈插件 在分包views/general
 "plugins": {
      "businessCirclePlugin": {
        "version": "2.4.1",
        "provider": "wxfab2bf944bfc4da6"
      }
},

## 第三方游戏插件
## 1.分包gmservice
 "plugins": {
      "GMSPlugin": {
        "version": "0.0.27",
        "provider": "wx13f90a25cee8fa71"
      }
    }

## 2.分包arservice/pages/imcar
  "plugins": {
      "ARPlugin": {
        "version": "1.8.39",
        "provider": "wxca94655a0d95423d"
      }
    }
## 3.分包arservice/pages/imcai
 "plugins": {
      "AIPlugin": {
        "version": "0.1.15",
        "provider": "wx9963b0496380baca"
      }
    }

## 4.分包arservice/pages/imctm
  "plugins": {
      "TMPlugin": {
        "version": "0.2.16",
        "provider": "wxae5e0505e98cf600"
      }
    }

## 智能客服  暂主包
 "plugins": {
    "chatbot": {
      "version": "1.2.44",
      "provider": "wx8c631f7e9f2465e1"
    },
    "WechatSI": {
      "version": "0.3.5",
      "provider": "wx069ba97219f66d99"
    }
  }
