using Mc.Custom.Enum.CustomMiniProgramModule;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.CustomMiniProgramModule
{
    /// <summary>
    /// 定制小程序模块
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CustomMiniProgramModuleSetting<TItemModel> : LBaseMPEntity
    //where TItemModel : CustomMiniProgramModuleItemModel
    {
        /// <summary>
        /// 模块名称
        /// </summary>
        [BsonRepresentation(BsonType.String)]
        public CustomMiniProgramModuleNameEnum Name { get; private set; }

        /// <summary>
        /// 模块描述
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// 模块所在页面
        /// </summary>
        public string Page { get; set; }
        /// <summary>
        /// 关联项目ID
        /// </summary>
        public long ItemID { get; set; }
        /// <summary>
        /// 模块数据
        /// </summary>
        public TItemModel ModuleData { get; set; }
        /// <summary>
        /// 启用状态
        /// </summary>
        public bool IsEnable { get; set; }
        public CustomMiniProgramModuleSetting()
        {
            ModuleData = System.Activator.CreateInstance<TItemModel>();
            CustomMiniProgramModuleNameEnum _name;
            if (false == System.Enum.TryParse(ModuleData.GetType().Name, out _name))
            {
                _name = CustomMiniProgramModuleNameEnum.CustomMiniProgramModuleItemModel;
            }
            Name = _name;
        }
    }

    /// <summary>
    /// 定制小程序模块数据
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CustomMiniProgramModuleItemModel
    {

    }

    /// <summary>
    /// 跳转微信客服组件
    /// </summary>
    public class GoToWechatCustomerServiceModule : CustomMiniProgramModuleItemModel
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }
        /// <summary>
        /// 按钮图片
        /// </summary>
        public string BtnImage { get; set; }
        /// <summary>
        /// 按钮样式
        /// </summary>
        public string BtnStyle { get; set; }
        /// <summary>
        /// 弹窗底图
        /// </summary>
        public string ModalBGImage { get; set; }
        /// <summary>
        /// 弹窗样式
        /// </summary>
        public string ModalStyle { get; set; }
        /// <summary>
        /// 弹窗内容图片
        /// </summary>
        public string ModalContentImage { get; set; }
        /// <summary>
        /// 弹窗内容
        /// </summary>
        public string ModalContent { get; set; }
        /// <summary>
        /// 确认按钮图片
        /// </summary>
        public string ModalConfirmBtnImage { get; set; }
        /// <summary>
        /// 确认按钮样式
        /// </summary>
        public string ModalConfirmBtnStyle { get; set; }
    }
}
