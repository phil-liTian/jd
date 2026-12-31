namespace Mc.MPUserIdentity.ContractModel.OAuth
{
    /// <summary>
    /// 用户实体[接口传输使用]
    /// </summary>
    public class UserModel
    {
        /// <summary>
        /// OpenId
        /// </summary>
        public string OpenId { get; set; }

        /// <summary>
        /// 昵称，显示名称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        ///头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        ///城市
        /// </summary>
        public string City { get; set; }
    }
}
