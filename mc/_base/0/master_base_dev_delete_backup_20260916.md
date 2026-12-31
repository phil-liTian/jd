# master_base_dev 远程分支删除备份

**日期**：2026-09-16
**操作**：删除远程 `master_base_dev` 分支前的 commit hash 备份
**仓库数**：60（另 crm.base 无远程 dev，跳过）

> 恢复命令：进入对应仓库执行 `git push origin <HASH>:refs/heads/master_base_dev`

| 仓库 | 删除前 commit hash | 远程仓库 |
|------|--------------------|----------|
| BI.IMS2 | `fb82bcf07d9d21bba6389c76f21c26717b3392c2` | ssh://git@git.mallcoo.cn:33890/H5/BI.IMS2.git |
| analysis.a.mp | `83c4cb5fce309db738b500e818aa42804df7626f` | http://git.mallcoo.cn/cdp/analysis-a-mp.git |
| bi.a.mp | `b87657138a8bdcf8118b3a787c0c6262b1b31fe5` | ssh://git@git.mallcoo.cn:33890/cdp/bi-a-mp.git |
| bim.a.mp | `69a56f95c66e2b2cee04f513b35a988384f52e45` | ssh://git@git.mallcoo.cn:33890/cdp/manage-a-mp.git |
| catcoupon.a.mp | `b15ef5b7f3ae4cf4523f9e1cc9ee381717b5e228` | ssh://git@git.mallcoo.cn:33890/NET/catcoupon.git |
| commpage.a.mp | `2f510c9626264b0d81b08da2477403e40e436444` | ssh://git@git.mallcoo.cn:33890/H5/mp.common.page.git |
| console.a.mp | `5c390f20775897b2b7d7e7f66b29eb5a89992405` | http://git.mallcoo.cn/cdp/mp.microapp.git |
| content.a.mp | `5753cdab8a88f3157dae07d0b219d4b236ea1d63` | ssh://git@git.mallcoo.cn:33890/NET/mp.content.git |
| cougethub.a.mp | `408d589db3f4431b8488e38dc2431d792936125d` | http://git.mallcoo.cn/H5/mp.cougethub.git |
| coupon.a.mp | `6b4c2712678cb3753d311f040f904379bded38f9` | ssh://git@git.mallcoo.cn:33890/NET/cardvoucher.git |
| couponcodeexport.a.mp | `f0470d68e6e0f832867cee0270a92fcaff9e3414` | ssh://git@git.mallcoo.cn:33890/H5/mp.couponcode.export.git |
| crm3.a.mp | `c46bc2f15ba787bb9fe782dc3b74d4c887690c24` | http://git.mallcoo.cn/H5/mc.mpuser.crm.git |
| crmrisk3.a.mp | `714feb83043a318e5d1ee4a48f6b29a31fd228fc` | ssh://git@git.mallcoo.cn:33890/H5/mp.crmrisk.git |
| custom.mpm | `adac727e90f7ca50c6b9f16ab7e1d93f0d39b5fe` | ssh://git@git.mallcoo.cn:33890/H5/mp.custom.git |
| customtools.a.mp | `d1eae117252627fcc970e607130219b7f06f01b8` | ssh://git@git.mallcoo.cn:33890/custom/mp.custom.tools.git |
| dashboard.a.mp | `555c5f1dda5584c3f98c27863aec8d90ce281673` | ssh://git@git.mallcoo.cn:33890/cdp/dashboard-a-mp.git |
| email.a.mp | `d8f36264db3186f87b67819b59e4c35c5add35dc` | ssh://git@git.mallcoo.cn:33890/H5/mp.email.git |
| fun.a.mp | `2ce3be173905a7ed20a0520042a1af675717a3e8` | http://git.mallcoo.cn/H5/mp.fun.git |
| general.a.mp | `d33aca4fe4969fdcf301e2b6be836d2b72b5f624` | http://git.mallcoo.cn/H5/mp.general.git |
| gift.a.mp | `84e8a48097abd9c95dd48880cd2b328180e41fad` | ssh://git@git.mallcoo.cn:33890/H5/mp.gift.git |
| home.a.mp | `76bb5bb8f45582bf4c67327015592f37a107d2f8` | http://git.mallcoo.cn/H5/mc.mp.git |
| hui.a.mp | `eb444d44208bd3b20c99375abc295d94dbc9e33f` | ssh://git@git.mallcoo.cn:33890/NET/mp.hui.git |
| incentive.a.mp | `0455ba6c19f9ceca8adcec4b20390886fe9e8288` | ssh://git@git.mallcoo.cn:33890/NET/mp.incentive.git |
| invite.a.mp | `9dd622573feccc58b3f8d11aa3758cbe62e03104` | ssh://git@git.mallcoo.cn:33890/NET/invite.git |
| invoicecenter.a.mp | `596753be2c309d657574e1a7bfc668b476e28c1f` | ssh://git@git.mallcoo.cn:33890/Mall/Mallcoo.InvoiceCenter.git |
| liteapp.a.mp | `e821a9a805d0d164d43aa5ce0b1de79e7c3bf9af` | ssh://git@git.mallcoo.cn:33890/NET/mp.liteapp.git |
| liteapp2.mpm | `45b51705062526973269e3946b864aeb73207510` | ssh://git@git.mallcoo.cn:33890/H5/mp.liteapp.git |
| mallcoopay.a.mp | `e5a471980be47bca8854aa33b9ad206246fd7668` | ssh://git@git.mallcoo.cn:33890/H5/mp.mallcoopay.git |
| map.a.mp | `885cb4eaa1369e0dfff51d14a86652fc464da106` | ssh://git@git.mallcoo.cn:33890/NET/map.git |
| marketing.a.mp | `81e22990a839364e65474a7c559b0054bef69f13` | http://git.mallcoo.cn/H5/mp.marketing.git |
| mdocs.a.mp | `7969d75d1489c79508ba1196c1a4391f1506ab17` | http://git.mallcoo.cn/H5/mp.doc.git |
| medal.a.mp | `07a38fa9d985b2f13b444b0df92ebeea6a4b7bde` | ssh://git@git.mallcoo.cn:33890/H5/mp.medal.git |
| memberight.a.mp | `2d2271332e5eecb55470dbb8d8d92ab4a454564e` | http://git.mallcoo.cn/H5/mp.member.git |
| mp.a.mp | `827642dcb0a9b5c91721f41b309bbdd161dca26c` | ssh://git@git.mallcoo.cn:33890/NET/mp.mall.git |
| mp.base | `1feb01103b30db9496d29a109e707d4dd9000006` | http://git.mallcoo.cn/cdp/mp.base.git |
| mp.midend.coupon | `d100f58ec74b7b1b88c86da6bd9675bd8d58a920` | ssh://git@git.mallcoo.cn:33890/H5/mp.midend.coupon.git |
| mp.pay | `50e9d8fe6b3ee728f75873bcffef2be5cfc4fd8c` | ssh://git@git.mallcoo.cn:33890/NET/mp.pay.git |
| msg-cdp.mpm | `c56ba7d4c518c07ed3ebc210123ed510286161b9` | http://git.mallcoo.cn/H5/mp.msg.git |
| msg2.a.mp | `c56ba7d4c518c07ed3ebc210123ed510286161b9` | http://git.mallcoo.cn/H5/mp.msg.git |
| opapp.a.mp | `54b92a94eb653bfc388ad4b0de11eefdf2f13780` | ssh://git@git.mallcoo.cn:33890/ServiceProvider/mp.opapp.git |
| open2.a.mp | `67c5b949f8e8b721ad776205814f358b9cee616c` | http://git.mallcoo.cn/H5/mp.open.git |
| paas-custom.a.mp | `442a9745eb7372a33c81225ff8dcf7c5283c6a1b` | ssh://git@git.mallcoo.cn:33890/custom/mc-paas-custom.git |
| park.a.mp | `7b8622780d433940c5cbef82c915699e48350ee7` | ssh://git@git.mallcoo.cn:33890/NET/mp.park.git |
| passport.a.mp | `6d4eb4fe79e9e44912dbfa28a006f1435e023bee` | ssh://git@git.mallcoo.cn:33890/H5/mc.mpuser.passport.git |
| pms.a.mp | `65b2a86b031925b6e1cb35990ca99f54d3f57200` | ssh://git@git.mallcoo.cn:33890/H5/mc.pms.git |
| pms2.a.mp | `fe9a11ed17b8181bf28258c1a6e906b4ebdf4ea1` | ssh://git@git.mallcoo.cn:33890/H5/mp.pms.v.git |
| pmsn-cdp.a.mp | `61fa9110e1fc8f72e486deffb1aa7fdf37c2b157` | ssh://git@git.mallcoo.cn:33890/cdp/pmsn-a-mp.git |
| pmsn.a.mp | `75e1fc864f50f79f9826dfa03cd2fcb0df5880b1` | ssh://git@git.mallcoo.cn:33890/H5/mc.mpuser.pmsn.git |
| pubapp.a.mp | `71e16e8c42cdde7417f3f99d30da6957f9c4215c` | ssh://git@git.mallcoo.cn:33890/H5/vue-pubapp.git |
| publicpage.a.mp | `069f1be64b2903a3ca03e62247a9d1720ed719f5` | ssh://git@git.mallcoo.cn:33890/H5/mp.public.page.git |
| serviceconfig.a.mp | `d2282b0d91071e7ceccbfcf4edcdee1c90517142` | http://git.mallcoo.cn/H5/mp.service.config.git |
| skynet.a.mp | `eaaa84891569b8544ab3be4e6c7cc7769d331708` | ssh://git@git.mallcoo.cn:33890/cdp/skynet-a-mp.git |
| smscenter.a.mp | `9e52998b64d8d789ebf329c6d391e6ece21476c8` | ssh://git@git.mallcoo.cn:33890/custom/mc-sms-center.git |
| transfer.a.mp | `e5009c8dd33861415f68dd1c50f05618eb26569d` | ssh://git@git.mallcoo.cn:33890/NET/mp.transfer.git |
| tuan.a.mp | `d5c3520102fe167fe7a8ec14fcba49ce19495b63` | ssh://git@git.mallcoo.cn:33890/NET/mp.tuan.git |
| user.a.mp | `0154da30986a8140910a60c247b0afd738297246` | ssh://git@git.mallcoo.cn:33890/NET/mp.user.git |
| userriskcontrol.a.mp | `f9918f0a61b0dd86404b67742fef210a456d643a` | ssh://git@git.mallcoo.cn:33890/H5/mp.userriskcontrol.git |
| vip.a.mp | `62359b418fe7dda781b838fdc7dad86187b11d29` | ssh://git@git.mallcoo.cn:33890/NET/mp.vip.git |
| vpay.a.mp | `d38e7babbdaca064308192c1963414b42048b3ed` | http://git.mallcoo.cn/H5/mp.pay.git |
| wecom.a.mp | `ce2be1795ca1d4e07de0f6276e8c1f59e62ad6dd` | ssh://git@git.mallcoo.cn:33890/H5/mp.wecom.git |

> 注意：`msg-cdp.mpm` 与 `msg2.a.mp` 指向同一远程仓库（H5/mp.msg），hash 相同，实为同一分支。
