/**
 * 旧版 Page/PageEdit 登录页(pageType=3, WxMiniLogin)所需的图文模板列表。
 *
 * 说明：
 *  - #AppTempleteList 由 page/rowedit.js initData() 读取并 JSON.parse 存入 RowInstance.appTempleteList，
 *    getAppTempleteByID(pageItem.TemplateID) 依 ID 查模板；查不到会返回 null，
 *    随后 editPageItem() 访问 tmpl.RowListType 抛
 *    "Cannot read properties of null (reading 'RowListType')"。
 *  - 登录页新建行组件默认 TemplateID=107（temp7 单图模板），故此处至少需提供 ID=107 的真实模板。
 *  - 数据严格照搬自新版真实数据 mock/page-v2-edit-init.ts 的 appTempleteListJson 中 ID=107 条目，
 *    未手工编造结构。
 */
export const mockAppTempleteList = [
    {
        "ID": 107,
        "MallID": 0,
        "MallIDList": [],
        "TemplateID": "AppTemplete_Index_Banner",
        "TmplClass": "temp7",
        "Name": "单图模板",
        "Photo": "sp_mall/54/ue/xb/ed-3580-48d2-aa98-67eeb35eeb8f.png",
        "HtmlCode": "",
        "RowConfig": {
            "TemplateID": 0,
            "TmplClass": null,
            "Attributes": [
                {
                    "Name": "margin-top",
                    "Value": "1px"
                },
                {
                    "Name": "background-color",
                    "Value": ""
                }
            ],
            "TempHeight": 0,
            "Blocks": [
                {
                    "Variables": [
                        {
                            "VarType": 4,
                            "Attributes": [],
                            "ImgConstraint": {
                                "WhType": 2,
                                "Width": 750,
                                "Height": 0,
                                "SugWidth": 750,
                                "SugHeight": 300,
                                "DisplayWidth": 750,
                                "DisplayHeight": 400,
                                "Size": 4,
                                "Remark": null
                            }
                        },
                        {
                            "VarType": 5,
                            "Attributes": [],
                            "ImgConstraint": null
                        },
                        {
                            "VarType": 1,
                            "Attributes": [],
                            "ImgConstraint": null
                        }
                    ],
                    "BlockType": 1,
                    "Contents": null,
                    "Animation": null
                }
            ],
            "PublishState": 0,
            "TempleteActivityID": 0,
            "IsTextFloat": false,
            "AlignType": 0,
            "PageAsse": 0,
            "PageAsseID": 0,
            "PlatForm": 0,
            "PageType": 0,
            "BgPhoto": null,
            "BgColor": null,
            "FontColor": null,
            "MarginTop": 0,
            "MarginLeft": 0,
            "MarginRight": 0,
            "ID": 0,
            "MallID": 0,
            "Status": 1,
            "CreateTime": "2017-06-06 11:58:16",
            "CreatorID": 0,
            "Creator": null,
            "UpdateTime": "2017-06-06 11:58:16",
            "UpdatorID": 0,
            "Updator": null
        },
        "TypeList": [
            2,
            21
        ],
        "RowListType": 0,
        "Rank": 210,
        "Status": 1,
        "Desc": null,
        "CreateTime": "2017-06-05 20:11:54",
        "CreatorID": 0,
        "Creator": null,
        "UpdateTime": "2017-06-05 20:11:54",
        "UpdatorID": 0,
        "Updator": null
    }
];